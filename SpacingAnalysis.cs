namespace FreqPlan;

public static class SpacingAnalysis
{
    public static double MedianNearestNeighbour(IReadOnlyList<Cell> cells, IDistanceMetric metric)
    {
        if (cells.Count < 2) throw new ArgumentException("Need at least two cells.");
        var nearest = new List<double>();
        for (int i = 0; i < cells.Count; i++)
        {
            double best = double.MaxValue;
            for (int j = 0; j < cells.Count; j++)
                if (j != i) best = Math.Min(best, metric.Between(cells[i], cells[j]));
            nearest.Add(best);
        }
        return Statistics.Median(nearest);
    }
}