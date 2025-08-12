using BenchmarkDotNet.Attributes;
using SortingAlgorithms.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortingAlgorithms
{
    public class BenchmarkControl
    {
        int[] values = { 81, 7, 92, 15, 47, 86, 71, 99, 38, 78, 65, 85, 100, 25, 89, 79, 80, 13, 59, 94, 5, 14, 16, 19, 95, 39, 23, 96, 43, 55, 64, 20, 46, 6, 49, 8, 97, 54, 3, 75, 24, 58, 48, 22, 11, 21, 73, 63, 51, 27, 29, 61, 31, 18, 91, 52, 1, 67, 74, 45, 4, 70, 34, 84, 90, 33, 88, 72, 77, 2, 37, 56, 66, 12, 41, 98, 28, 93, 82, 60, 40, 35, 36, 76, 53, 57, 68, 32, 30, 10, 9, 17, 42, 26, 62, 50, 87, 83, 69, 44 };

        private ISort _instance;

        [ParamsSource(nameof(Implementations))]
        public Type ImplementationType { get; set; }

        public static IEnumerable<Type> Implementations =>
            typeof(ISort).Assembly.GetTypes()
                .Where(t => typeof(ISort).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        [GlobalSetup]
        public void Setup()
        {
            _instance = (ISort)Activator.CreateInstance(ImplementationType);
        }

        [Benchmark]
        public void Execute() => _instance.Execute(values);
    }
}
