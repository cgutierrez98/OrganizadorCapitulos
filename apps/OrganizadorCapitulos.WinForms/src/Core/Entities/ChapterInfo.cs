using System.Text.RegularExpressions;

namespace OrganizadorCapitulos.Core.Entities
{
    public partial class ChapterInfo
    {
        private static readonly HashSet<string> WindowsReservedNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };

        [GeneratedRegex(@"\s+")]
        private static partial Regex MultiWhitespaceRegex();

        public int Season { get; set; }
        public int Chapter { get; set; }
        public string Title { get; set; } = string.Empty;
        public string EpisodeTitle { get; set; } = string.Empty;

        public void IncrementChapter() => Chapter++;

        /// <summary>
        /// Sanitiza un segmento de nombre de archivo eliminando caracteres inválidos,
        /// colapsando espacios, quitando puntos finales y evitando nombres reservados de Windows.
        /// </summary>
        public static string SanitizeFileNamePart(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            char[] invalidChars = Path.GetInvalidFileNameChars();
            var buffer = new char[input.Length];
            int count = 0;

            foreach (char c in input)
            {
                if (Array.IndexOf(invalidChars, c) < 0)
                {
                    buffer[count++] = c;
                }
            }

            string cleaned = new(buffer, 0, count);
            cleaned = MultiWhitespaceRegex().Replace(cleaned, " ").Trim().TrimEnd('.');

            if (string.IsNullOrEmpty(cleaned))
            {
                return string.Empty;
            }

            if (WindowsReservedNames.Contains(cleaned))
            {
                cleaned += "_";
            }

            return cleaned;
        }

        public string GenerateFileName(string extension)
        {
            string cleanTitle = SanitizeFileNamePart(Title);
            string cleanEpisodeTitle = SanitizeFileNamePart(EpisodeTitle);

            string normalizedExt = string.IsNullOrWhiteSpace(extension)
                ? string.Empty
                : (extension.StartsWith('.') ? extension : "." + extension);

            if (!string.IsNullOrWhiteSpace(cleanEpisodeTitle))
            {
                return $"{cleanTitle} - S{Season:D2}E{Chapter:D2} - {cleanEpisodeTitle}{normalizedExt}";
            }

            return $"{cleanTitle} - S{Season:D2}E{Chapter:D2}{normalizedExt}";
        }

        public bool IsValid()
        {
            char[] invalidChars = Path.GetInvalidFileNameChars();
            return Season > 0 &&
                   Chapter > 0 &&
                   !string.IsNullOrWhiteSpace(Title) &&
                   Title.IndexOfAny(invalidChars) < 0 &&
                   (string.IsNullOrWhiteSpace(EpisodeTitle) || EpisodeTitle.IndexOfAny(invalidChars) < 0);
        }
    }
}
