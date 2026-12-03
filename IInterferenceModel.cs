namespace FreqPlan;

public interface IInterferenceModel
{
    double Radius { get; }

    double Weight(double distance);
}

public interface IInterferenceModelFactory
{
    IInterferenceModel Create(IReadOnlyList<Cell> cells, IDistanceMetric metric);
}