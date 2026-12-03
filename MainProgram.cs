namespace SortingAlgos
{
    internal class MainProgram
    {
        static void Main(string[] args)
        {
            int[] numbers = {1,3,9,2,8,11,4,7};
            char[] letters = { 'z', 'b','c','d','l','o','a'};
            string[] words = { "hello","anger","help","double" };
            BubbleSort.Sort(numbers);
            BubbleSort.Sort(letters);
            BubbleSort.Sort(words);
            printArray(numbers);
            printArray(letters);
            printArray(words);

            int[] numbers2 = { 1, 3, 9, 2, 8, 11, 4, 7 };
            MergeSort.Sorter(numbers2);
            printArray(numbers2);
        }

        static void printArray<T>(T[] arr)
        {
            Console.WriteLine(string.Join(", ", arr));
        }
    }
}
