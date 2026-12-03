namespace FreqPlan;

public class AllocationService
{
    private readonly ICellSource _source;
    private readonly IDistanceMetric _metric;
    private readonly IInterferenceModelFactory _modelFactory;
    private readonly IOptimiser _optimiser;
    private readonly IPlanReport _report;

    public AllocationService(ICellSource source, IDistanceMetric metric, IInterferenceModelFactory modelFactory,
                             IOptimiser optimiser, IPlanReport report)
    {
        _source = source;
        _metric = metric;
        _modelFactory = modelFactory;
        _optimiser = optimiser;
        _report = report;
    }

    public int[] Run(IReadOnlyList<int> frequencies)
    {
        var cells = _source.Load();
        var model = _modelFactory.Create(cells, _metric);
        var graph = new InterferenceGraph(cells, _metric, model);
        var plan = _optimiser.Optimise(graph, frequencies.Count);
        _report.Write(graph, plan, frequencies);
        return plan;
    }
}