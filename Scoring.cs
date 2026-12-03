namespace FreqPlan;

public static class Scoring
{
    public static double Cost(InterferenceGraph g, int[] plan)
    {
        double total = 0;
        foreach (var e in g.Edges)
            if (plan[e.A] == plan[e.B]) total += e.Weight;
        return total;
    }

    public static int Conflicts(InterferenceGraph g, int[] plan) =>
        g.Edges.Count(e => plan[e.A] == plan[e.B]);

    public static double? MinCoChannelDistance(InterferenceGraph g, int[] plan)
    {
        double? best = null;
        for (int i = 0; i < plan.Length; i++)
            for (int j = i + 1; j < plan.Length; j++)
                if (plan[i] == plan[j])
                {
                    double d = g.Distance(i, j);
                    if (best == null || d < best) best = d;
                }
        return best;
    }
}