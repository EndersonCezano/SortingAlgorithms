using BenchmarkDotNet.Running;
using SortingAlgorithms;
using SortingAlgorithms.Interfaces;
using SortingAlgorithms.Sorting;

internal class Program
{
    private static void Main(string[] args)
    {
        BenchmarkRunner.Run<BenchmarkControl>();
        Console.ReadLine();
    }


}


