using System.Collections;

namespace Lab10.Library
{
    public class SortByName : IComparer
    {
        public int Compare(object x, object y)
        {
            Goods g1 = (Goods)x;
            Goods g2 = (Goods)y;
            return string.Compare(g1.Name, g2.Name);
        }
    }
}