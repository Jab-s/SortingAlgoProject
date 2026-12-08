using System;
using System.Collections.Generic;
using System.Text;

namespace SortingAlgos
{
    internal class MergeSort
    {
        public static void Sort<T>(T[] array) where T: IComparable<T>
        {
            // Call this to begin sorting, pass a comparer so it fixes an issue with extending the IComparer<T> interface with the merge method and calling it inside the sort (took me like an hour to fix)
            // this basically lets us use the IComparable<T> interface for this method alone which avoids CS0314 error 
            Sort(array, Comparer<T>.Default);
        }

        public static void Sort<T>(T[] array, IComparer<T> comparer)
        {
            // using this auxillary array is easier than creating the two subarrys in the merge method
            T[] buffer = new T[array.Length];
            Sorter(array, buffer, 0, array.Length - 1, comparer);
        }
        public static void Sorter<T>(T[] arr, T[] buffer,  int left, int right, IComparer<T> comparer)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;

                Sorter(arr, buffer, left, mid, comparer);
                Sorter(arr, buffer, mid + 1, right, comparer);

                Merge(arr, buffer, left, mid, right, comparer);
            }
        }

        private static void Merge<T>(T[] arr, T[] buffer, int l, int m, int r, IComparer<T> comparer)
        {

            Array.Copy(arr, l, buffer, l, r - l + 1);
            int i, j;

            i = l;
            j = m + 1;

            int k = l;
            while (i <= m && j <= r)
            {
                if (comparer.Compare(buffer[i], buffer[j]) <= 0)
                {
                    arr[k++] = buffer[i++];
                }
                else
                {
                    arr[k++] = buffer[j++];
                }
            }

            // copy over any remaining elements of left half
            while (i <= m)
            {
                arr[k++] = buffer[i++];
            }
        }
    }
}
