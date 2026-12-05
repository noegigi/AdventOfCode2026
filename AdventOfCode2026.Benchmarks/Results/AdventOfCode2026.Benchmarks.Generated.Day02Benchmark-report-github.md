```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
AMD Ryzen 9 9900X 4.40GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 61,65 GB Total, 41,8 GB Available
.NET SDK 11.0.100-rc.3.26522.148
  [Host]     : .NET 11.0.0 (11.0.0-rc.3.26522.148, 11.0.26.52348), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0-rc.3.26522.148, 11.0.26.52348), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean       | Error    | StdDev   | StdErr  | Min        | Q1         | Median     | Q3         | Max        | Op/s        | Allocated |
|------------ |----------- |---------- |-----------:|---------:|---------:|--------:|-----------:|-----------:|-----------:|-----------:|-----------:|------------:|----------:|
| Noe_Part1   | Part 1     | Amber.txt |   359.7 ns |  6.63 ns |  6.20 ns | 1.60 ns |   351.4 ns |   354.5 ns |   358.9 ns |   364.1 ns |   372.5 ns | 2,780,175.6 |         - |
| Amber_Part1 | Part 1     | Amber.txt | 1,999.2 ns | 15.61 ns | 13.84 ns | 3.70 ns | 1,984.1 ns | 1,988.8 ns | 1,994.8 ns | 2,009.8 ns | 2,026.5 ns |   500,197.7 |         - |
|             |            |           |            |          |          |         |            |            |            |            |            |             |           |
| Noe_Part1   | Part 1     | Noe.txt   |   374.4 ns |  6.94 ns |  7.13 ns | 1.73 ns |   367.8 ns |   370.2 ns |   372.3 ns |   374.2 ns |   390.4 ns | 2,671,137.6 |         - |
| Amber_Part1 | Part 1     | Noe.txt   | 2,101.0 ns | 39.87 ns | 37.29 ns | 9.63 ns | 2,073.4 ns | 2,076.1 ns | 2,083.4 ns | 2,104.6 ns | 2,179.3 ns |   475,973.3 |         - |
|             |            |           |            |          |          |         |            |            |            |            |            |             |           |
| Amber_Part2 | Part 2     | Amber.txt |   484.8 ns |  8.74 ns |  8.17 ns | 2.11 ns |   471.8 ns |   478.1 ns |   487.7 ns |   491.6 ns |   496.1 ns | 2,062,914.7 |         - |
| Noe_Part2   | Part 2     | Amber.txt | 1,514.7 ns | 23.45 ns | 21.94 ns | 5.66 ns | 1,486.5 ns | 1,498.9 ns | 1,508.3 ns | 1,528.3 ns | 1,562.5 ns |   660,194.1 |         - |
|             |            |           |            |          |          |         |            |            |            |            |            |             |           |
| Amber_Part2 | Part 2     | Noe.txt   |   469.4 ns |  7.44 ns |  6.60 ns | 1.76 ns |   458.2 ns |   464.3 ns |   469.1 ns |   475.2 ns |   479.4 ns | 2,130,424.8 |         - |
| Noe_Part2   | Part 2     | Noe.txt   | 1,468.1 ns | 28.22 ns | 26.40 ns | 6.82 ns | 1,442.9 ns | 1,448.1 ns | 1,455.1 ns | 1,485.3 ns | 1,513.3 ns |   681,166.1 |         - |
