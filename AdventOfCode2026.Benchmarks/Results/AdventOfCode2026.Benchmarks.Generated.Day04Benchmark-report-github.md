```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 7 7700X 4.50GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31,1 GB Total, 17,58 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
| Method    | Categories | Input   | Mean     | Error    | StdDev   | StdErr   | Min      | Q1       | Median   | Q3       | Max      | Op/s     | Allocated |
|---------- |----------- |-------- |---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|---------:|----------:|
| Noe_Part1 | Part 1     | Noe.txt | 58.05 μs | 0.074 μs | 0.058 μs | 0.017 μs | 57.93 μs | 58.02 μs | 58.05 μs | 58.09 μs | 58.13 μs | 17,226.4 |         - |
|           |            |         |          |          |          |          |          |          |          |          |          |          |           |
| Noe_Part2 | Part 2     | Noe.txt | 49.58 μs | 0.103 μs | 0.086 μs | 0.024 μs | 49.45 μs | 49.50 μs | 49.57 μs | 49.64 μs | 49.72 μs | 20,170.9 |         - |
