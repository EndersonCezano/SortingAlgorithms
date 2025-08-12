using SortingAlgorithms.Interfaces;

namespace SortingAlgorithms
{
    public class BubbleSort : ISort
    {
        public int[] Execute(int[] values)
        {
            for (int i = 0; i < values.Length - 1; i++)
            {
                for (int j = 0; j < values.Length - i - 1; j++)
                {
                    if (values[j] > values[j + 1])
                    {
                        // elements changing
                        int temp = values[j];
                        values[j] = values[j + 1];
                        values[j + 1] = temp;
                    }
                }
            }
            return values;
        }
    }
}
