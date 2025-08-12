using SortingAlgorithms.Interfaces;

namespace SortingAlgorithms.Sorting
{
    public class SelectionSort : ISort
    {
        public int[] Execute(int[] values)
        {
            for (int i = 0; i < values.Length - 1; i++)
            {
                var min = i;
                for (int j = i + 1; j < values.Length; j++)
                {
                    if (values[j] < values[min])
                        min = j;
                }
                if (min != i)
                {
                    var temp = values[min];
                    values[min] = values[i];
                    values[i] = temp;
                }
            }
            return values;
        }
    }
}
