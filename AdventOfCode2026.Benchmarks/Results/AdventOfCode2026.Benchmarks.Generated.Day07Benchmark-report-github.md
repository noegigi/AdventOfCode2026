```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10253)
AMD Ryzen 9 9900X 4.40GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 61,65 GB Total, 39,62 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean      | Error     | StdDev    | StdErr   | Min       | Q1        | Median    | Q3        | Max       | Op/s     | Allocated |
|------------ |----------- |---------- |----------:|----------:|----------:|---------:|----------:|----------:|----------:|----------:|----------:|---------:|----------:|
| Amber_Part1 | Part 1     | Amber.txt |  21.04 μs |  0.265 μs |  0.235 μs | 0.063 μs |  20.66 μs |  20.88 μs |  21.09 μs |  21.16 μs |  21.45 μs | 47,537.4 |         - |
|             |            |           |           |           |           |          |           |           |           |           |           |          |           |
| Amber_Part2 | Part 2     | Amber.txt | 803.98 μs | 13.774 μs | 12.884 μs | 3.327 μs | 788.34 μs | 793.91 μs | 802.86 μs | 806.54 μs | 835.20 μs |  1,243.8 |         - |
