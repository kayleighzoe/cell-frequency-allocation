# Cell Frequency Allocation

A C# command-line tool that assigns six frequencies (110-115) to cell sites, keeping cells that share a frequency as far apart as possible.

## Requirements

.NET 9 SDK

## Run

```
dotnet run -- cells.csv --svg map.svg
```

This prints the frequency for each cell and writes a map to `map.svg`.

## Test

```
dotnet test FreqPlan.Tests
```

## Input

A CSV file with `cell_id`, `easting` and `northing` columns (coordinates in metres).

## Method

A greedy start, then local search and simulated annealing to reduce an interference cost based on distance.
