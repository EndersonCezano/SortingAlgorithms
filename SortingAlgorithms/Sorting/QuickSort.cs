using SortingAlgorithms.Interfaces;

namespace SortingAlgorithms.Sorting
{

    //Se você estiver usando o método Sort() de uma lista em C#, ele utiliza o algoritmo QuickSort otimizado para tipos primitivos e Timsort para objetos complexos, garantindo alta eficiência.

    //Esses algoritmos podem ser escolhidos com base no tamanho do conjunto de dados e na necessidade de desempenho.
    public class QuickSort : ISort
    {
        public int[] Execute(int[] values)
        {           
            return RecursiveSort(values, 0, values.Length-1);
        }

        private int[] RecursiveSort(int[] array, int left, int right)
        {
            if (left < right)
            {
                int pivotIndex = Partition(array, left, right);
                RecursiveSort(array, left, pivotIndex - 1);
                RecursiveSort(array, pivotIndex + 1, right);
            }
            return array;
        }

        private static int Partition(int[] array, int left, int right)
        {
            int pivot = array[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (array[j] <= pivot)
                {
                    i++;
                    // Troca os elementos
                    int temp = array[i];
                    array[i] = array[j];
                    array[j] = temp;
                }
            }
            // Troca o pivô
            int tempPivot = array[i + 1];
            array[i + 1] = array[right];
            array[right] = tempPivot;

            return i + 1;
        }
    }
}
