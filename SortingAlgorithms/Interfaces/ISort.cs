using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortingAlgorithms.Interfaces
{
    public interface ISort
    {
        [Benchmark]
        int[] Execute(int[] values);
    }
}
