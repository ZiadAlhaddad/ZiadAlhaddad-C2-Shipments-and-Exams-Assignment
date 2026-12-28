# ZiadAlhaddad-C2-Shipments-and-Exams-Assignment
Assignment repo for assignment/1-21 ([C2] Shipments and Exams Assignment)
# Task 19: Shipment List Benchmark

## BenchmarkDotNet results

| Method | LineCount | Mean | Error | StdDev | Ratio | RatioSD | Gen0 | Gen1 | Gen2 | Allocated | Alloc Ratio |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| StringConcat | 10 | 518.1 ns | 10.35 ns | 16.11 ns | 1.00 | 0.04 | 2.1801 | - | - | 6.68 KB | 1.00 |
| Builder | 10 | 411.6 ns | 7.62 ns | 6.37 ns | 0.80 | 0.03 | 1.1220 | - | - | 3.44 KB | 0.51 |
| BuilderWithCapacity | 10 | 208.8 ns | 4.23 ns | 9.81 ns | 0.40 | 0.02 | 0.7954 | - | - | 2.44 KB | 0.36 |
| StringConcat | 100 | 44,649.4 ns | 863.53 ns | 1,369.65 ns | 1.00 | 0.04 | 193.7866 | - | - | 594.14 KB | 1.00 |
| Builder | 100 | 2,526.6 ns | 30.59 ns | 28.61 ns | 0.06 | 0.00 | 8.7433 | - | - | 26.88 KB | 0.05 |
| BuilderWithCapacity | 100 | 2,040.7 ns | 37.10 ns | 45.56 ns | 0.05 | 0.00 | 7.6599 | - | - | 23.53 KB | 0.04 |
| StringConcat | 1000 | 7,289,232.7 ns | 145,773.08 ns | 173,532.50 ns | 1.00 | 0.03 | 18,367.1875 | 9,367.1875 | 9,367.1875 | 58,678.85 KB | 1.000 |
| Builder | 1000 | 111,665.7 ns | 2,037.21 ns | 1,701.17 ns | 0.02 | 0.00 | 73.9746 | 36.9873 | 36.9873 | 241.11 KB | 0.004 |
| BuilderWithCapacity | 1000 | 108,288.8 ns | 2,043.58 ns | 1,911.57 ns | 0.01 | 0.00 | 73.9746 | 73.9746 | 73.9746 | 234.49 KB | 0.004 |

## Rankings

### 10 lines

| Rank | Way | Time | Memory | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | BuilderWithCapacity | 208.8 ns | 2.44 KB | 0.7954 | 0 | 0 |
| 2 | Builder | 411.6 ns | 3.44 KB | 1.1220 | 0 | 0 |
| 3 | StringConcat | 518.1 ns | 6.68 KB | 2.1801 | 0 | 0 |

### 100 lines

| Rank | Way | Time | Memory | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | BuilderWithCapacity | 2,040.7 ns | 23.53 KB | 7.6599 | 0 | 0 |
| 2 | Builder | 2,526.6 ns | 26.88 KB | 8.7433 | 0 | 0 |
| 3 | StringConcat | 44,649.4 ns | 594.14 KB | 193.7866 | 0 | 0 |

### 1000 lines

| Rank | Way | Time | Memory | Gen0 | Gen1 | Gen2 |
|---:|---|---:|---:|---:|---:|---:|
| 1 | BuilderWithCapacity | 108,288.8 ns | 234.49 KB | 73.9746 | 73.9746 | 73.9746 |
| 2 | Builder | 111,665.7 ns | 241.11 KB | 73.9746 | 36.9873 | 36.9873 |
| 3 | StringConcat | 7,289,232.7 ns | 58,678.85 KB | 18,367.1875 | 9,367.1875 | 9,367.1875 |

## Winners

For least GC, I compared the combined Gen0, Gen1, and Gen2 counts.

| Lines | Fastest | Least memory | Least GC |
|---:|---|---|---|
| 10 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
| 100 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
| 1000 | BuilderWithCapacity | BuilderWithCapacity | Builder |

## Answers

1. With 1000 lines, `BuilderWithCapacity` is fastest. It is about 67.31 times faster than `StringConcat` on this run.
2. `StringConcat` uses the most memory and creates the most GC work. Strings are immutable, so repeated concatenation creates many temporary strings and repeatedly copies earlier text.
3. `Builder` grows its buffer as needed. `BuilderWithCapacity` reserves the expected size at the start, which reduces resizing. At 1000 lines, the capacity version measured 108,288.8 ns and 234.49 KB, compared with 111,665.7 ns and 241.11 KB for Builder.
4. I would use `Builder` in task 09 because the final number of shipments is not known when the list starts being built, so its full capacity is not known in advance.