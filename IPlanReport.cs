namespace FreqPlan;

public interface IPlanReport
{
    void Write(InterferenceGraph graph, int[] plan, IReadOnlyList<int> frequencies);
}