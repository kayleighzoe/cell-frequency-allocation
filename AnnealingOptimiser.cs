namespace FreqPlan;

public class AnnealingOptimiser : IOptimiser
{
    private readonly IOptimiser _initial;
    private readonly AnnealingSettings _settings;

    public AnnealingOptimiser(IOptimiser initial, AnnealingSettings settings)
    {
        _initial = initial;
        _settings = settings;
    }

    public int[] Optimise(InterferenceGraph g, int k)
    {
        int n = g.Cells.Count;
        if (n == 0) return Array.Empty<int>();

        var rng = new Random(_settings.Seed);
        double scale = g.Edges.Count == 0 ? 1.0 : Statistics.Median(g.Edges.Select(e => e.Weight));
        double tHi = scale, tLo = scale / 50.0;

        var seedPlan = _initial.Optimise(g, k);
        LocalSearch.Descend(g, seedPlan, k);
        var best = (int[])seedPlan.Clone();
        double bestCost = Scoring.Cost(g, best);

        for (int r = 0; r < _settings.Restarts && bestCost > 1e-12; r++)
        {
            int[] curBest = r == 0 ? (int[])seedPlan.Clone() : RandomPlan(n, k, rng);
            double curBestCost = Scoring.Cost(g, curBest);
            double reheat = 1.0;
            int stale = 0;

            while (stale < _settings.Patience)
            {
                var cand = HeatBathRound.Run(g, (int[])curBest.Clone(), k, rng, tHi * reheat, tLo, _settings.Sweeps);
                double candCost = LocalSearch.Descend(g, cand, k);

                if (candCost < curBestCost - 1e-9)
                {
                    curBest = cand; curBestCost = candCost;
                    reheat = 0.25; stale = 0;
                }
                else
                {
                    reheat = Math.Min(1.0, reheat * 2.0);
                    stale++;
                }

                if (curBestCost < bestCost - 1e-9) { best = (int[])curBest.Clone(); bestCost = curBestCost; }
                if (bestCost <= 1e-12) break;
            }
        }
        return best;
    }

    private static int[] RandomPlan(int n, int k, Random rng) =>
        Enumerable.Range(0, n).Select(_ => rng.Next(k)).ToArray();
}