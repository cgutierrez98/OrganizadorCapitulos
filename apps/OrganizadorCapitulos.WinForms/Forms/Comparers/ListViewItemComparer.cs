using System.Collections;
using System.Globalization;

namespace OrganizadorCapitulos.WinForms.UI.Comparers
{
    public class ListViewItemComparer : IComparer
    {
        private readonly int _column;
        private readonly SortOrder _sortOrder;

        public ListViewItemComparer(int column, SortOrder sortOrder)
        {
            _column = column;
            _sortOrder = sortOrder;
        }

        public int Compare(object? x, object? y)
        {
            if (x is not ListViewItem itemX || y is not ListViewItem itemY)
            {
                return 0;
            }

            if (_column < 0 || _column >= itemX.SubItems.Count || _column >= itemY.SubItems.Count)
            {
                return 0;
            }

            string textX = itemX.SubItems[_column].Text ?? string.Empty;
            string textY = itemY.SubItems[_column].Text ?? string.Empty;

            int returnVal = CompareNatural(textX, textY);
            return _sortOrder == SortOrder.Descending ? -returnVal : returnVal;
        }

        public static int CompareNatural(string a, string b)
        {
            int ia = 0;
            int ib = 0;

            while (ia < a.Length && ib < b.Length)
            {
                bool digitA = char.IsDigit(a[ia]);
                bool digitB = char.IsDigit(b[ib]);

                if (digitA && digitB)
                {
                    int startA = ia;
                    while (ia < a.Length && char.IsDigit(a[ia])) ia++;
                    int startB = ib;
                    while (ib < b.Length && char.IsDigit(b[ib])) ib++;

                    ReadOnlySpan<char> numA = a.AsSpan(startA, ia - startA).TrimStart('0');
                    ReadOnlySpan<char> numB = b.AsSpan(startB, ib - startB).TrimStart('0');

                    int cmp = numA.Length.CompareTo(numB.Length);
                    if (cmp == 0)
                    {
                        cmp = numA.CompareTo(numB, StringComparison.Ordinal);
                    }
                    if (cmp != 0)
                    {
                        return cmp;
                    }

                    // If numeric values are equal (e.g. "02" vs "2"), shorter raw token first
                    int rawLenCmp = (ia - startA).CompareTo(ib - startB);
                    if (rawLenCmp != 0)
                    {
                        return rawLenCmp;
                    }
                }
                else
                {
                    int startA = ia;
                    while (ia < a.Length && !char.IsDigit(a[ia])) ia++;
                    int startB = ib;
                    while (ib < b.Length && !char.IsDigit(b[ib])) ib++;

                    int cmp = string.Compare(
                        a, startA,
                        b, startB,
                        Math.Min(ia - startA, ib - startB),
                        CultureInfo.CurrentCulture,
                        CompareOptions.IgnoreCase);

                    if (cmp != 0)
                    {
                        return cmp;
                    }

                    int lenCmp = (ia - startA).CompareTo(ib - startB);
                    if (lenCmp != 0)
                    {
                        return lenCmp;
                    }
                }
            }

            return (a.Length - ia).CompareTo(b.Length - ib);
        }
    }
}
