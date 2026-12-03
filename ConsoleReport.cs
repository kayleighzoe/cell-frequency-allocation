namespace FreqPlan;

public class ConsoleReport : IPlanReport
{
    public void Write(InterferenceGraph g, int[] plan, IReadOnlyList<int> frequencies)
    {
        Console.WriteLine("Cell ID".PadRight(10) + "Frequency".PadLeft(9));
        for (int i = 0; i < g.Cells.Count; i++)
            Console.WriteLine(g.Cells[i].Id.PadRight(10) + frequencies[plan[i]].ToString().PadLeft(9));

        double? minCo = Scoring.MinCoChannelDistance(g, plan);
        Console.WriteLine();
        Console.WriteLine($"cells={g.Cells.Count} frequencies={frequencies.Count} R={g.Radius:F0} m constraint pairs={g.Edges.Count}");
        Console.WriteLine($"cost={Scoring.Cost(g, plan):F4} conflicts={Scoring.Conflicts(g, plan)} " +
                          $"min co-channel distance={(minCo.HasValue ? minCo.Value.ToString("F0") + " m" : "n/a")}");
    }
}