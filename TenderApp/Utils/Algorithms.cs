using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenderApp.Utils
{
    public static class Algorithms
    {
        public static List<T> QuickSort<T>(List<T> list, Func<T, IComparable> keySelector)
        {
            if (list.Count <= 1) return list;
            var pivot = list[list.Count / 2];
            var less = list.Where(x => keySelector(x).CompareTo(keySelector(pivot)) < 0).ToList();
            var equal = list.Where(x => keySelector(x).CompareTo(keySelector(pivot)) == 0).ToList();
            var greater = list.Where(x => keySelector(x).CompareTo(keySelector(pivot)) > 0).ToList();
            return QuickSort(less, keySelector).Concat(equal).Concat(QuickSort(greater, keySelector)).ToList();
        }

        public static int BinarySearch<T>(List<T> list, Func<T, string> keySelector, string key)
        {
            int left = 0, right = list.Count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int cmp = string.Compare(keySelector(list[mid]), key, true);
                if (cmp == 0) return mid;
                if (cmp < 0) left = mid + 1; else right = mid - 1;
            }
            return -1;
        }
    }
}
