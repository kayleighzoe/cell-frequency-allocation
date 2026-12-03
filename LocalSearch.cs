namespace FreqPlan;

public static class LocalSearch
{
    public static double[] LocalCosts(InterferenceGraph g, int[] plan, int cell, int k)
    {
        var loc = new double[k];
        foreach (var (other, w) in g.Neighbours[cell]) loc[plan[other]] += w;
        return loc;
    }

    public static double Descend(InterferenceGraph g, int[] plan, int k)
    {
        bool improved = true;
        while (improved)
        {
            improved = false;
            for (int i = 0; i < plan.Length; i++)
            {
                var loc = LocalCosts(g, plan, i, k);
                int best = plan[i];
                for (int f = 0; f < k; f++)
                    if (loc[f] < loc[best] - 1e-12) best = f;
                if (best != plan[i]) { plan[i] = best; improved = true; }
            }
        }
        return Scoring.Cost(g, plan);
    }
}