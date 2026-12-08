using System;
using System.Collections.Generic;
using System.Text;

namespace SortingAlgos
{
    internal class QuickSort
    {
        public static void Sort(int[] arr)
        {
            Sorter(arr, 0, arr.Length - 1);
        }

        static void Sorter(int[] arr, int left, int right)
        {
            if (left < right)
            {
                //The main idea behind quick sort is that by selecting a piviot element
                //you can parition the remaining elements into two sub arrays where elements less than the pivot
                // go to the left and elements greater than the pivot go to the right
                // this is happens recursively to each subarray until the entire array is sorted.
                // average time complexity of O(nlogn) worst case O(n^2) if the pivot is poor
                int pivotIndex = Parition(arr, left, right);
                Sorter(arr, left, pivotIndex - 1);
                Sorter(arr, pivotIndex + 1, right);
            }

        }

        // This parition implementation uses the leftmost element as the pivot
        static int Parition(int[] arr, int left, int right)
        {
            int pivot = arr[left];
            int i = left + 1;
            int j = right;
            while (true)
            {
                while (i <= j && arr[i] <= pivot) i++;
                while (i <= j && arr[j] >= pivot) j--;
                if (i > j) break;
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }

            arr[left] = arr[j];
            arr[j] = pivot;
            return j;
        }
    }
}
