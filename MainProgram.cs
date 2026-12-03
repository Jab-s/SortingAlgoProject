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

            int[] numbers2 = { 55, 48, 65, 77, 23, 25, 99, 70, 21, 10 };
            char[] letters2 = { 'a','c','b','p','x','z','e','b','v' };
            string[] words2 = { "group","edge","cycle","apricot","no","yes" };
            MergeSort.Sorter(numbers2);
            MergeSort.Sorter(letters2);
            MergeSort.Sorter(words2);
            printArray(numbers2);
            printArray(letters2);
            printArray(words2);
        }

        static void printArray<T>(T[] arr)
        {
            Console.WriteLine(string.Join(", ", arr));
        }
    }
}
