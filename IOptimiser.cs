namespace FreqPlan;

public interface IOptimiser
{
    int[] Optimise(InterferenceGraph graph, int frequencyCount);
}