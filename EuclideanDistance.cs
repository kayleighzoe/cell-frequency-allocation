namespace FreqPlan;

public class EuclideanDistance : IDistanceMetric
{
    public double Between(Cell a, Cell b)
    {
        double dx = a.E - b.E, dy = a.N - b.N;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}