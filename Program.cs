using Algorithms;

namespace BasicAlgorithms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] items = { 5, 10, 20, 1, 3, 4 , 7 , 100, 1000, 6, 8, 9, 2};

            items = (int[])SortAlgorithms<int>.BubbleSort(items);

            Console.WriteLine();
        }
    }
}
