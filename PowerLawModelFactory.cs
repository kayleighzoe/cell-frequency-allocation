namespace FreqPlan;

public class PowerLawModelFactory : IInterferenceModelFactory
{
    private const double RadiusFactor = 3.5;
    private readonly double? _radius;
    private readonly double _gamma;

    public PowerLawModelFactory(double? radius, double gamma = 3.0)
    {
        _radius = radius;
        _gamma = gamma;
    }

    public IInterferenceModel Create(IReadOnlyList<Cell> cells, IDistanceMetric metric)
    {
        double radius = _radius
            ?? (cells.Count < 2 ? 1.0 : RadiusFactor * SpacingAnalysis.MedianNearestNeighbour(cells, metric));
        return new PowerLawInterference(radius, _gamma);
    }
}