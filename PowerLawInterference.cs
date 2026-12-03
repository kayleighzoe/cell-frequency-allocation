namespace FreqPlan;

public class PowerLawInterference : IInterferenceModel
{
    private readonly double _gamma;

    public double Radius { get; }

    public PowerLawInterference(double radius, double gamma = 3.0)
    {
        if (radius <= 0) throw new ArgumentException("Radius must be positive.");
        Radius = radius;
        _gamma = gamma;
    }

    public double Weight(double distance)
    {
        if (distance >= Radius) return 0;
        double floor = 0.02 * Radius;
        return Math.Pow(Radius / Math.Max(distance, floor), _gamma) - 1;
    }
}