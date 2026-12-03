namespace FreqPlan;

public record Edge(int A, int B, double Distance, double Weight);

public class InterferenceGraph
{
    private readonly IDistanceMetric _metric;

    public IReadOnlyList<Cell> Cells { get; }
    public double Radius { get; }
    public List<Edge> Edges { get; } = new();
    public List<(int Other, double W)>[] Neighbours { get; }

    public InterferenceGraph(IReadOnlyList<Cell> cells, IDistanceMetric metric, IInterferenceModel model)
    {
        _metric = metric;
        Cells = cells;
        Radius = model.Radius;
        Neighbours = new List<(int Other, double W)>[cells.Count];
        for (int i = 0; i < cells.Count; i++) Neighbours[i] = new();

        for (int i = 0; i < cells.Count; i++)
            for (int j = i + 1; j < cells.Count; j++)
            {
                double d = metric.Between(cells[i], cells[j]);
                if (d >= model.Radius) continue;
                double w = model.Weight(d);
                Edges.Add(new Edge(i, j, d, w));
                Neighbours[i].Add((j, w));
                Neighbours[j].Add((i, w));
            }
    }

    public double Distance(int i, int j) => _metric.Between(Cells[i], Cells[j]);
}