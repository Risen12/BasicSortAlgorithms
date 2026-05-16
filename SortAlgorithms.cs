namespace Algorithms
{
    public static class SortAlgorithms<T> where T : IComparable<T>
    {
        public static IList<T> BubbleSort(IList<T> items)
        {
            if (items.Count <= 1)
                return items;

            bool isSwapHappened;
            int countRemaning = items.Count;

            while (countRemaning > 0)
            {
                isSwapHappened = false;

                for (int i = 0; i < countRemaning - 1; i++)
                {
                    isSwapHappened = CompareItems(items, i, i + 1);
                }

                if (isSwapHappened == false)
                {
                    break;
                }

                countRemaning--;
            }


            return items;
        }

        public static IList<T> CocktailSort(IList<T> items)
        {
            bool isSwapHappened;
            int left = 0;
            int right = items.Count - 1;

            if (items.Count <= 1)
                return items;

            while (left < right)
            {
                isSwapHappened = false;

                for (int i = left; i < right; i++)
                {
                    if(CompareItems(items, i, i + 1) == true)
                    {
                        isSwapHappened = true;
                    }
                }

                if (isSwapHappened == false)
                {
                    break;
                }

                right--;

                for (int i = right; i > left; i--)
                {
                    if (CompareItems(items, i - 1, i) == true)
                    {
                        isSwapHappened = true;
                    }
                }

                if (isSwapHappened == false)
                {
                    break;
                }

                left++;
            }

            return items;
        }

        public static IList<T> InsertSort(IList<T> items)
        {
            for (int i = 1; i < items.Count; i++)
            {
                var temp = items[i];
                var j = i - 1;

                while (j >= 0 && temp.CompareTo(items[j]) == -1)
                {
                    Swap(items, j, j + 1);
                    j--;
                }
            }

            return items;
        }

        private static void Swap(IList<T> items, int firstIndex, int secondIndex)
        {
            T tempValue = items[firstIndex];
            items[firstIndex] = items[secondIndex];
            items[secondIndex] = tempValue;
        }

        private static bool CompareItems(IList<T> items, int firstItemIndex, int secondItemIndex)
        {
            if (items[firstItemIndex].CompareTo(items[secondItemIndex]) == 1)
            {
                Swap(items, firstItemIndex, secondItemIndex);
                return true;
            }

            return false;
        }
    }
}