```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 9900X 4.40GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 61,65 GB Total, 41,8 GB Available
.NET SDK 11.0.100-rc.3.26522.148
  [Host]     : .NET 11.0.0 (11.0.0-rc.3.26522.148, 11.0.26.52348), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0-rc.3.26522.148, 11.0.26.52348), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean        | Error     | StdDev    | StdErr   | Min         | Q1          | Median      | Q3          | Max         | Op/s     | Allocated |
|------------ |----------- |---------- |------------:|----------:|----------:|---------:|------------:|------------:|------------:|------------:|------------:|---------:|----------:|
| Amber_Part1 | Part 1     | Amber.txt |    612.7 μs |  10.05 μs |   7.85 μs |  2.27 μs |    601.1 μs |    608.6 μs |    612.8 μs |    616.1 μs |    625.9 μs | 1,632.16 |         - |
|             |            |           |             |           |           |          |             |             |             |             |             |          |           |
| Amber_Part2 | Part 2     | Amber.txt | 21,890.1 μs | 411.25 μs | 384.69 μs | 99.33 μs | 21,298.6 μs | 21,630.6 μs | 21,786.4 μs | 22,278.9 μs | 22,474.6 μs |    45.68 |         - |
