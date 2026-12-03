namespace FreqPlan;

public class GreedyOptimiser : IOptimiser
{
    public int[] Optimise(InterferenceGraph graph, int frequencyCount)
    {
        int n = graph.Cells.Count, k = frequencyCount;
        var plan = Enumerable.Repeat(-1, n).ToArray();
        var pressure = new double[n];
        var degreeWeight = new double[n];
        for (int i = 0; i < n; i++) degreeWeight[i] = graph.Neighbours[i].Sum(x => x.W);
        var usage = new int[k];

        for (int step = 0; step < n; step++)
        {
            int pick = -1;
            for (int v = 0; v < n; v++)
            {
                if (plan[v] >= 0) continue;
                if (pick < 0 || pressure[v] > pressure[pick] ||
                    (pressure[v] == pressure[pick] && degreeWeight[v] > degreeWeight[pick]))
                    pick = v;
            }

            var added = new double[k];
            foreach (var (other, w) in graph.Neighbours[pick])
                if (plan[other] >= 0) added[plan[other]] += w;

            int best = 0;
            for (int f = 1; f < k; f++)
                if (added[f] < added[best] || (added[f] == added[best] && usage[f] < usage[best]))
                    best = f;

            plan[pick] = best;
            usage[best]++;
            foreach (var (other, w) in graph.Neighbours[pick]) pressure[other] += w;
        }
        return plan;
    }
}