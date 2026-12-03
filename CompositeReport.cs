namespace FreqPlan;

public class CompositeReport : IPlanReport
{
    private readonly IEnumerable<IPlanReport> _reports;

    public CompositeReport(IEnumerable<IPlanReport> reports) => _reports = reports;

    public void Write(InterferenceGraph g, int[] plan, IReadOnlyList<int> frequencies)
    {
        foreach (var report in _reports) report.Write(g, plan, frequencies);
    }
}