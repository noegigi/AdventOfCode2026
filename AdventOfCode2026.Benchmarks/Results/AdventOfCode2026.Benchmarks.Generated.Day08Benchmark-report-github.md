```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10253)
AMD Ryzen 9 9900X 4.40GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 61,65 GB Total, 42,31 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean     | Error    | StdDev   | StdErr  | Min      | Q1       | Median   | Q3       | Max      | Op/s        | Gen0   | Allocated |
|------------ |----------- |---------- |---------:|---------:|---------:|--------:|---------:|---------:|---------:|---------:|---------:|------------:|-------:|----------:|
| Amber_Part1 | Part 1     | Amber.txt | 631.6 ns | 11.93 ns | 11.16 ns | 2.88 ns | 619.5 ns | 622.1 ns | 629.9 ns | 638.2 ns | 656.8 ns | 1,583,191.9 | 0.0029 |      56 B |
|             |            |           |          |          |          |         |          |          |          |          |          |             |        |           |
| Amber_Part2 | Part 2     | Amber.txt | 365.4 ns |  7.27 ns |  7.14 ns | 1.79 ns | 357.9 ns | 359.8 ns | 360.9 ns | 372.0 ns | 376.9 ns | 2,736,540.8 | 0.0033 |      56 B |
