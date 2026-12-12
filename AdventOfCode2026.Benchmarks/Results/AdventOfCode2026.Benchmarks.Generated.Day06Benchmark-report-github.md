```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 9900X 4.40GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 61,65 GB Total, 33,59 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean     | Error    | StdDev   | StdErr   | Min      | Q1       | Median   | Q3       | Max      | Op/s     | Allocated |
|------------ |----------- |---------- |---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|----------:|
| Amber_Part1 | Part 1     | Amber.txt | 18.27 μs | 0.200 μs | 0.177 μs | 0.047 μs | 17.90 μs | 18.24 μs | 18.28 μs | 18.43 μs | 18.49 μs | 54,720.4 |         - |
|             |            |           |          |          |          |          |          |          |          |          |          |          |           |
| Amber_Part2 | Part 2     | Amber.txt | 23.38 μs | 0.358 μs | 0.335 μs | 0.087 μs | 22.69 μs | 23.15 μs | 23.35 μs | 23.58 μs | 24.05 μs | 42,777.7 |         - |
