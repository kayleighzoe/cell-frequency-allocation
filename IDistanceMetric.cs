namespace FreqPlan;

public interface IDistanceMetric
{
    double Between(Cell a, Cell b);
}