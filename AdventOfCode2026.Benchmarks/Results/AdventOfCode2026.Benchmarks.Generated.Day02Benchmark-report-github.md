```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.9974)
AMD Ryzen 7 7700X 4.50GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31,1 GB Total, 16,59 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4 [AttachedDebugger]
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean       | Error   | StdDev  | StdErr  | Min        | Q1         | Median     | Q3         | Max        | Op/s        | Allocated |
|------------ |----------- |---------- |-----------:|--------:|--------:|--------:|-----------:|-----------:|-----------:|-----------:|-----------:|------------:|----------:|
| Noe_Part1   | Part 1     | Amber.txt |   449.4 ns | 0.80 ns | 0.67 ns | 0.19 ns |   448.1 ns |   449.0 ns |   449.4 ns |   449.9 ns |   450.4 ns | 2,224,989.5 |         - |
| Amber_Part1 | Part 1     | Amber.txt | 1,957.3 ns | 3.08 ns | 2.73 ns | 0.73 ns | 1,954.5 ns | 1,955.0 ns | 1,956.8 ns | 1,958.8 ns | 1,963.4 ns |   510,899.8 |         - |
|             |            |           |            |         |         |         |            |            |            |            |            |             |           |
| Noe_Part1   | Part 1     | Noe.txt   |   467.0 ns | 1.07 ns | 1.00 ns | 0.26 ns |   465.5 ns |   466.1 ns |   467.1 ns |   467.9 ns |   468.6 ns | 2,141,408.5 |         - |
| Amber_Part1 | Part 1     | Noe.txt   | 2,044.8 ns | 2.37 ns | 2.10 ns | 0.56 ns | 2,042.5 ns | 2,043.3 ns | 2,044.3 ns | 2,045.9 ns | 2,049.5 ns |   489,043.9 |         - |
|             |            |           |            |         |         |         |            |            |            |            |            |             |           |
| Amber_Part2 | Part 2     | Amber.txt |   860.4 ns | 1.74 ns | 1.63 ns | 0.42 ns |   857.8 ns |   859.3 ns |   860.1 ns |   861.9 ns |   862.9 ns | 1,162,238.3 |         - |
| Noe_Part2   | Part 2     | Amber.txt | 1,618.5 ns | 5.43 ns | 5.07 ns | 1.31 ns | 1,612.7 ns | 1,614.2 ns | 1,618.5 ns | 1,621.6 ns | 1,627.9 ns |   617,864.0 |         - |
|             |            |           |            |         |         |         |            |            |            |            |            |             |           |
| Amber_Part2 | Part 2     | Noe.txt   |   911.4 ns | 1.77 ns | 1.65 ns | 0.43 ns |   909.0 ns |   909.9 ns |   911.9 ns |   912.4 ns |   914.8 ns | 1,097,257.7 |         - |
| Noe_Part2   | Part 2     | Noe.txt   | 1,592.6 ns | 3.71 ns | 3.29 ns | 0.88 ns | 1,587.5 ns | 1,590.2 ns | 1,592.4 ns | 1,594.8 ns | 1,598.6 ns |   627,887.6 |         - |
