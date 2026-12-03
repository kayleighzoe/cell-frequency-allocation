namespace FreqPlan;

public static class HeatBathRound
{
    public static int[] Run(InterferenceGraph g, int[] plan, int k, Random rng, double tHi, double tLo, int sweeps)
    {
        int n = plan.Length;
        double cost = Scoring.Cost(g, plan);
        var best = (int[])plan.Clone();
        double bestCost = cost;
        double ratio = Math.Pow(tLo / tHi, 1.0 / Math.Max(1, sweeps - 1));
        double t = tHi;
        var weights = new double[k];

        for (int s = 0; s < sweeps; s++)
        {
            for (int step = 0; step < n; step++)
            {
                int i = rng.Next(n);
                var loc = LocalSearch.LocalCosts(g, plan, i, k);
                double min = loc.Min();
                double total = 0;
                for (int f = 0; f < k; f++)
                {
                    double x = (loc[f] - min) / t;
                    weights[f] = x < 700 ? Math.Exp(-x) : 0.0;
                    total += weights[f];
                }

                double target = rng.NextDouble() * total;
                int next = k - 1;
                double acc = 0;
                for (int f = 0; f < k; f++)
                {
                    acc += weights[f];
                    if (target <= acc) { next = f; break; }
                }

                cost += loc[next] - loc[plan[i]];
                plan[i] = next;
            }
            if (cost < bestCost - 1e-9) { bestCost = cost; Array.Copy(plan, best, n); }
            t *= ratio;
        }
        return best;
    }
}