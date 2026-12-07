using System.Text.RegularExpressions;
using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Services;

namespace OrganizadorCapitulos.Application.Services
{
    public partial class RegexFilenameParser : IFilenameParser
    {
        private static readonly HashSet<string> QualityTags = new(StringComparer.OrdinalIgnoreCase)
        {
            "2160p", "1080p", "720p", "480p", "4k", "uhd", "fhd", "hd", "sd",
            "hdr", "hdr10", "hdr10plus", "dv", "dovi", "dolby", "vision",
            "web-dl", "webdl", "webrip", "web", "hdtv", "hdtvrip", "pdtv", "dsr", "dvb",
            "bluray", "bdrip", "brrip", "blu-ray", "dvdrip", "dvdr", "dvd",
            "cam", "ts", "tc", "hdcam", "hdts",
            "x264", "x265", "hevc", "h264", "h265", "avc", "xvid", "divx", "vp9", "av1",
            "aac", "ac3", "dts", "dts-hd", "flac", "mp3", "eac3", "atmos", "truehd",
            "stereo", "dual", "multi", "surround",
            "spa", "eng", "spanish", "english", "latino", "castellano",
            "sub", "subs", "subbed", "engsub", "spasub",
            "mkv", "mp4", "avi", "wmv", "m4v",
            "amzn", "nf", "netflix", "dsnp", "atvp", "hmax", "hulu", "pcok", "max",
            "amazon", "disney", "hbo", "appletv",
            "repack", "proper", "real", "rerip", "internal", "limited", "unrated",
            "extended", "complete", "uncut", "dc", "imax"
        };

        [GeneratedRegex(@"S(\d{1,2})[\.\s_-]*E(\d{1,3})", RegexOptions.IgnoreCase)]
        private static partial Regex SxxExxRegex();

        [GeneratedRegex(@"(?<!\d)(\d{1,2})x(\d{1,3})(?!\d)", RegexOptions.IgnoreCase)]
        private static partial Regex NxNNRegex();

        [GeneratedRegex(@"(?:Temporada|Temp|T)[\.\s_-]*(\d{1,2})[\.\s_-]*(?:Capitulo|Cap|Episodio|Ep|E)[\.\s_-]*(\d{1,3})", RegexOptions.IgnoreCase)]
        private static partial Regex SpanishSeasonEpisodeRegex();

        [GeneratedRegex(@"(?:Capitulo|Cap|Episodio|Ep)[\.\s_-]*(\d{1,3})", RegexOptions.IgnoreCase)]
        private static partial Regex EpisodeOnlyRegex();

        [GeneratedRegex(@"\[[^\]]*\]|\([^\)]*\)")]
        private static partial Regex BracketedTagsRegex();

        [GeneratedRegex(@"^m?-?\d+p", RegexOptions.IgnoreCase)]
        private static partial Regex ResolutionTagRegex();

        [GeneratedRegex(@"^\d\.\d$")]
        private static partial Regex AudioChannelsRegex();

        [GeneratedRegex(@"\s+(?:19|20)\d{2}\s*$")]
        private static partial Regex TrailingYearRegex();

        public ChapterInfo? Parse(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
            {
                return null;
            }

            string name = Path.GetFileNameWithoutExtension(filename);
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            if (TryMatch(name, SxxExxRegex(), hasSeason: true, out ChapterInfo? info) ||
                TryMatch(name, NxNNRegex(), hasSeason: true, out info) ||
                TryMatch(name, SpanishSeasonEpisodeRegex(), hasSeason: true, out info) ||
                TryMatch(name, EpisodeOnlyRegex(), hasSeason: false, out info))
            {
                return info;
            }

            return null;
        }

        private static bool TryMatch(string name, Regex regex, bool hasSeason, out ChapterInfo? result)
        {
            Match match = regex.Match(name);
            if (!match.Success)
            {
                result = null;
                return false;
            }

            int season = hasSeason ? int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : 1;
            int chapter = int.Parse(match.Groups[hasSeason ? 2 : 1].Value, System.Globalization.CultureInfo.InvariantCulture);

            if (season <= 0) season = 1;
            if (chapter <= 0)
            {
                result = null;
                return false;
            }

            string rawTitle = name[..match.Index];
            string rawEpisodeTitle = name[(match.Index + match.Length)..];

            result = new ChapterInfo
            {
                Season = season,
                Chapter = chapter,
                Title = CleanSeriesTitle(rawTitle),
                EpisodeTitle = CleanEpisodeTitle(rawEpisodeTitle)
            };

            return true;
        }

        public static string CleanSeriesTitle(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string text = BracketedTagsRegex().Replace(raw, " ");
            text = text.Replace('.', ' ').Replace('_', ' ');

            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var cleanWords = new List<string>(words.Length);

            foreach (string word in words)
            {
                string trimmed = word.Trim('-', '_', '.');
                if (string.IsNullOrEmpty(trimmed) || IsQualityTag(trimmed))
                {
                    continue;
                }
                cleanWords.Add(trimmed);
            }

            string joined = string.Join(' ', cleanWords);
            joined = TrailingYearRegex().Replace(joined, string.Empty);
            return ChapterInfo.SanitizeFileNamePart(joined);
        }

        private static string CleanEpisodeTitle(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string text = BracketedTagsRegex().Replace(raw, " ");
            text = text.Replace('.', ' ').Replace('_', ' ');

            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var cleanWords = new List<string>(words.Length);

            foreach (string word in words)
            {
                string trimmed = word.Trim('-', '_', '.');
                if (string.IsNullOrEmpty(trimmed))
                {
                    continue;
                }

                if (IsQualityTag(trimmed))
                {
                    break;
                }

                cleanWords.Add(trimmed);
            }

            return ChapterInfo.SanitizeFileNamePart(string.Join(' ', cleanWords));
        }

        private static bool IsQualityTag(string token)
        {
            return QualityTags.Contains(token) ||
                   ResolutionTagRegex().IsMatch(token) ||
                   AudioChannelsRegex().IsMatch(token);
        }
    }
}
