using System;
using System.Collections.Generic;
using System.Text;

namespace SortingAlgos
{
    internal class BubbleSort
    {
        // IComparable<T> is an interface that defines a general comparison method that allows generic data types to be sorted
        public static void Sort<T>(T[] arr) where T : IComparable<T>
        {
            int n = arr.Length;
            bool swapped;

            // outer loop will control how many passes we make
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                // inner loop will compare adjacent items and swap the larger to the end
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j].CompareTo(arr[j + 1]) > 0)
                    {
                        // swapping
                        T temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }

                // if its already sorted it will exit here 
                if (!swapped)
                {
                    break;
                }
            }
        }
    }
}
