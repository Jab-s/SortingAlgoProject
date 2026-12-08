using System;
using System.Diagnostics;

namespace SortingAlgos
{
    internal class MainProgram
    {
        static void Main(string[] args)
        {
            // Create big data set // 
            // ~50000 elements is big enough to see the difference between O(n^2) and O(nlogn) algorithms
            int count = 50000;
            int[] numbers = new int[count];

            Random rand = new Random();
            for (int i = 0; i < count; i++)
            {
                numbers[i] = rand.Next(1, 1_000_000);
            }

            int[] numbersForBubble = new int[count];
            int[] numbersForMerge = new int[count];
            int[] numbersForQuick = new int[count];
            int[] numbersForSelect = new int[count];
            numbers.CopyTo(numbersForBubble, 0);
            numbers.CopyTo(numbersForMerge, 0);
            numbers.CopyTo(numbersForQuick, 0);
            numbers.CopyTo(numbersForSelect, 0);

            // Bubble sort test //
            var bubbleWatch = Stopwatch.StartNew();
            BubbleSort.Sort(numbersForBubble);
            bubbleWatch.Stop();
            Console.WriteLine($"Bubble sort Runtime: {bubbleWatch.ElapsedMilliseconds} ms");

            // Selection sort test //
            var selectWatch = Stopwatch.StartNew();
            SelectionSort.Sort(numbersForSelect);
            selectWatch.Stop();
            Console.WriteLine($"Selection sort Runtime: {selectWatch.ElapsedMilliseconds} ms");

            // Merge sort test //
            var mergeWatch = Stopwatch.StartNew();
            MergeSort.Sorter(numbersForMerge);
            mergeWatch.Stop();
            Console.WriteLine($"Merge sort Runtime: {mergeWatch.ElapsedMilliseconds} ms");

            // Quick sort test //
            var quickWatch = Stopwatch.StartNew();
            QuickSort.Sort(numbersForQuick);
            quickWatch.Stop();
            Console.WriteLine($"Quick sort Runtime: {quickWatch.ElapsedMilliseconds} ms");
        }

        static void printArray<T>(T[] arr)
        {
            Console.WriteLine(string.Join(", ", arr));
        }
    }
}
