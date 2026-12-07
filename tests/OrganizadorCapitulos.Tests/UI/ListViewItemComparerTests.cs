using System.Windows.Forms;
using OrganizadorCapitulos.WinForms.UI.Comparers;

namespace OrganizadorCapitulos.Tests.UI
{
    public class ListViewItemComparerTests
    {
        [Fact]
        public void Compare_UsesNaturalNumericOrdering()
        {
            var comparer = new ListViewItemComparer(0, SortOrder.Ascending);
            var item2 = new ListViewItem("Capitulo 2.mkv");
            var item10 = new ListViewItem("Capitulo 10.mkv");

            Assert.True(comparer.Compare(item2, item10) < 0);
        }

        [Fact]
        public void Compare_HandlesDescendingNullAndInvalidColumnSafely()
        {
            var descending = new ListViewItemComparer(0, SortOrder.Descending);
            var item2 = new ListViewItem("Capitulo 2.mkv");
            var item10 = new ListViewItem("Capitulo 10.mkv");

            Assert.True(descending.Compare(item2, item10) > 0);
            Assert.Equal(0, descending.Compare(null, item2));

            var outOfRange = new ListViewItemComparer(5, SortOrder.Ascending);
            Assert.Equal(0, outOfRange.Compare(item2, item10));
        }
    }
}
