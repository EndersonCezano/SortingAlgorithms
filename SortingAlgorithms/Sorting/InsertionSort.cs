using SortingAlgorithms.Interfaces;

namespace SortingAlgorithms.Sorting
{
    public class InsertionSort : ISort
    {
        public int[] Execute(int[] values)
        {
            for (var i = 1; i < values.Length; i++)
            {
                var current = values[i];
                var j = i;
                while ((j > 0) && (values[j - 1] > current))
                {
                    values[j] = values[j - 1];
                    j = j - 1;
                }
                values[j] = current;
            }
            return values;
        }
    }
}
