using System.Globalization;
using FreqPlan;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var cells = new CsvCellSource("cells.csv").Load();
Console.WriteLine($"Loaded {cells.Count} cells");

IDistanceMetric metric = new EuclideanDistance();
double nearest = double.MaxValue; string nearestPair = ""; int pairs = 0;
for (int i = 0; i < cells.Count; i++)
    for (int j = i + 1; j < cells.Count; j++)
    {
        pairs++;
        double d = metric.Between(cells[i], cells[j]);
        if (d < nearest) { nearest = d; nearestPair = $"{cells[i].Id}-{cells[j].Id}"; }
    }
Console.WriteLine($"{pairs} pairs; nearest {nearestPair} at {nearest:F2} m");
Console.WriteLine($"Median nearest neighbour {SpacingAnalysis.MedianNearestNeighbour(cells, metric):F2} m");

var model = new PowerLawModelFactory(null).Create(cells, metric);
var graph = new InterferenceGraph(cells, metric, model);
Console.WriteLine($"R = {model.Radius:F1} m; {graph.Edges.Count} constraint pairs");

var roundRobin = Enumerable.Range(0, cells.Count).Select(i => i % 6).ToArray();
Console.WriteLine($"Round-robin: cost {Scoring.Cost(graph, roundRobin):F2}, conflicts {Scoring.Conflicts(graph, roundRobin)}");

IOptimiser greedy = new GreedyOptimiser();
var greedyPlan = greedy.Optimise(graph, 6);
Console.WriteLine($"DSATUR: cost {Scoring.Cost(graph, greedyPlan):F2}, conflicts {Scoring.Conflicts(graph, greedyPlan)}");

var polished = (int[])greedyPlan.Clone();
Console.WriteLine($"DSATUR + descent: cost {LocalSearch.Descend(graph, polished, 6):F4}");

IOptimiser annealer = new AnnealingOptimiser(new GreedyOptimiser(), new AnnealingSettings());
var annealedPlan = annealer.Optimise(graph, 6);
Console.WriteLine($"Annealing: cost {Scoring.Cost(graph, annealedPlan):F4}");

var freqs = Enumerable.Range(110, 6).ToList();
new ConsoleReport().Write(graph, annealedPlan, freqs);
new SvgReport("map.svg").Write(graph, annealedPlan, freqs);