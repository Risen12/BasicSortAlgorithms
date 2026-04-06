namespace Algorithms
{
    public static class SortAlgorithms<T> where T : IComparable
    {
        public static IList<T> BubbleSort(IList<T> items)
        {
            if (items.Count <= 1)
                return items;

            bool isSwapHappened = false;
            int countRemaning = items.Count;

            while (countRemaning > 0)
            {
                isSwapHappened = false;

                for (int i = 0; i < countRemaning - 1; i++)
                {
                    T firstItem = items[i];
                    T secondItem = items[i + 1];

                    if (firstItem.CompareTo(secondItem) == 1)
                    {
                        Swap(items, i, i + 1);
                        isSwapHappened = true;
                    }
                }

                if (isSwapHappened == false)
                {
                    break;
                }

                countRemaning--;
            }


            return items;
        }

        private static void Swap(IList<T> items, int firstIndex, int secondIndex)
        {
            T tempValue = items[firstIndex];
            items[firstIndex] = items[secondIndex];
            items[secondIndex] = tempValue;
        }
    }
}
