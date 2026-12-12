```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10248)
AMD Ryzen 9 9900X 4.40GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 61,65 GB Total, 42,28 GB Available
.NET SDK 11.0.101
  [Host]     : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v4


```
| Method      | Categories | Input     | Mean         | Error       | StdDev      | StdErr      | Min          | Q1           | Median       | Q3           | Max          | Op/s        | Allocated |
|------------ |----------- |---------- |-------------:|------------:|------------:|------------:|-------------:|-------------:|-------------:|-------------:|-------------:|------------:|----------:|
| Amber_Part1 | Part 1     | Amber.txt |     506.6 ns |     4.62 ns |     4.32 ns |     1.12 ns |     499.0 ns |     502.8 ns |     507.8 ns |     508.6 ns |     513.6 ns | 1,973,836.7 |         - |
|             |            |           |              |             |             |             |              |              |              |              |              |             |           |
| Amber_Part2 | Part 2     | Amber.txt | 291,048.3 ns | 5,543.08 ns | 6,598.64 ns | 1,439.94 ns | 281,699.5 ns | 288,223.3 ns | 290,002.5 ns | 294,634.7 ns | 302,915.3 ns |     3,435.9 |         - |
