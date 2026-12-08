using System;
using System.Collections.Generic;
using System.Text;

namespace SortingAlgos
{
    internal class SelectionSort
    {
        public static void Sort(int[] arr)
        {
            Sorter(arr);
        }

        static void Sorter(int[] arr)
        {
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndx = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndx])
                    {
                        minIndx = j;
                    }
                }

                int temp = arr[minIndx];
                arr[minIndx] = arr[i];
                arr[i] = temp;
            }
        }
    }
}
