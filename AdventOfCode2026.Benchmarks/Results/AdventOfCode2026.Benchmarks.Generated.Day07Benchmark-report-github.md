```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 9900X 4.40GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 61,65 GB Total, 36,22 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean     | Error    | StdDev   | StdErr   | Min      | Q1       | Median   | Q3       | Max      | Op/s     | Allocated |
|------------ |----------- |---------- |---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|----------:|
| Amber_Part1 | Part 1     | Amber.txt | 21.32 μs | 0.276 μs | 0.259 μs | 0.067 μs | 20.92 μs | 21.10 μs | 21.40 μs | 21.50 μs | 21.74 μs | 46,908.4 |         - |
|             |            |           |          |          |          |          |          |          |          |          |          |          |           |
| Amber_Part2 | Part 2     | Amber.txt |       NA |       NA |       NA |       NA |       NA |       NA |       NA |       NA |       NA |       NA |        NA |

Benchmarks with issues:
  Day07Benchmark.Amber_Part2: DefaultJob [Input=Amber.txt]
