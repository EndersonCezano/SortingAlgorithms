using SortingAlgorithms.Interfaces;

namespace SortingAlgorithms.Sorting
{
    public class ShellSort : ISort
    {
        public int[] Execute(int[] values)
        {
            int h = 1;
            int n = values.Length;
            while (h < n)
            {
                h = h * 3 + 1;
            }
            h = h / 3;
   
            while (h > 0)
            {
                for (int i = h; i < n; i++)
                {
                    var c = values[i];
                    var j = i;
                    while (j >= h && values[j - h] > c)
                    {
                        values[j] = values[j - h];
                        j = j - h;
                    }
                    values[j] = c;
                }
                h = h / 2;
            }
            return values;
        }
    }
}
