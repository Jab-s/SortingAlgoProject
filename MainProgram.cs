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
        }

        static void printArray<T>(T[] arr)
        {
            Console.WriteLine(string.Join(", ", arr));
        }
    }
}
