```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 7 7700X 4.50GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31,1 GB Total, 17,58 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean       | Error    | StdDev   | StdErr  | Min        | Q1         | Median     | Q3         | Max        | Op/s        | Allocated |
|------------ |----------- |---------- |-----------:|---------:|---------:|--------:|-----------:|-----------:|-----------:|-----------:|-----------:|------------:|----------:|
| Noe_Part1   | Part 1     | Amber.txt |   442.8 ns |  1.16 ns |  1.02 ns | 0.27 ns |   441.6 ns |   441.9 ns |   442.6 ns |   443.7 ns |   444.5 ns | 2,258,262.5 |         - |
| Amber_Part1 | Part 1     | Amber.txt | 1,955.1 ns |  0.99 ns |  0.88 ns | 0.23 ns | 1,953.8 ns | 1,954.7 ns | 1,955.1 ns | 1,955.3 ns | 1,956.6 ns |   511,488.5 |         - |
|             |            |           |            |          |          |         |            |            |            |            |            |             |           |
| Noe_Part1   | Part 1     | Noe.txt   |   464.5 ns |  3.79 ns |  2.96 ns | 0.85 ns |   462.5 ns |   462.9 ns |   463.3 ns |   464.6 ns |   473.0 ns | 2,152,829.1 |         - |
| Amber_Part1 | Part 1     | Noe.txt   | 2,042.8 ns |  2.26 ns |  2.11 ns | 0.55 ns | 2,040.2 ns | 2,041.5 ns | 2,042.2 ns | 2,043.9 ns | 2,047.4 ns |   489,516.2 |         - |
|             |            |           |            |          |          |         |            |            |            |            |            |             |           |
| Amber_Part2 | Part 2     | Amber.txt |   867.6 ns |  6.01 ns |  5.62 ns | 1.45 ns |   858.2 ns |   863.5 ns |   866.6 ns |   871.1 ns |   877.4 ns | 1,152,653.6 |         - |
| Noe_Part2   | Part 2     | Amber.txt | 1,621.8 ns |  4.17 ns |  3.26 ns | 0.94 ns | 1,618.0 ns | 1,619.3 ns | 1,620.6 ns | 1,624.3 ns | 1,628.5 ns |   616,612.2 |         - |
|             |            |           |            |          |          |         |            |            |            |            |            |             |           |
| Amber_Part2 | Part 2     | Noe.txt   |   913.0 ns |  1.64 ns |  1.45 ns | 0.39 ns |   910.9 ns |   911.7 ns |   913.2 ns |   913.6 ns |   915.5 ns | 1,095,298.3 |         - |
| Noe_Part2   | Part 2     | Noe.txt   | 1,679.0 ns | 33.35 ns | 49.92 ns | 9.11 ns | 1,589.0 ns | 1,655.2 ns | 1,672.5 ns | 1,703.4 ns | 1,784.2 ns |   595,606.0 |         - |
