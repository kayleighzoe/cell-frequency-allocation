using FreqPlan;
using NUnit.Framework;

[TestFixture]
public class AllocationTests
{
    // ---------- shared setup ----------

    static List<Cell> TaskCells() => new()
    {
        new("A", 536660, 183800), new("B", 537032, 184006), new("C", 537109, 183884),
        new("D", 537110, 184695), new("E", 537206, 184685), new("F", 537248, 185016),
        new("G", 537250, 185020), new("H", 537267, 184783), new("I", 537269, 183451),
        new("J", 537270, 184140), new("K", 537356, 184927), new("L", 537380, 184727),
        new("M", 537458, 184495), new("N", 537604, 184134), new("O", 537720, 184057),
        new("P", 537905, 184591), new("Q", 537910, 184441), new("R", 537953, 184295),
        new("S", 538050, 184245),
    };

    static InterferenceGraph Build(List<Cell> cells, double radius) =>
        new(cells, new EuclideanDistance(), new PowerLawInterference(radius));

    static IOptimiser Annealing() => new AnnealingOptimiser(new GreedyOptimiser(), new AnnealingSettings());

    // ---------- interference model ----------

    [Test]
    public void Given_a_radius_of_500_When_cells_are_at_or_beyond_it_Then_weight_is_zero()
    {
        // Arrange
        var model = new PowerLawInterference(500, 3);

        // Act
        double atRadius = model.Weight(500);
        double beyondRadius = model.Weight(900);

        // Assert
        Assert.That(atRadius, Is.EqualTo(0));
        Assert.That(beyondRadius, Is.EqualTo(0));
    }

    [Test]
    public void Given_two_pairs_of_cells_When_one_pair_is_closer_Then_it_has_the_larger_weight()
    {
        // Arrange
        var model = new PowerLawInterference(500, 3);

        // Act
        double close = model.Weight(50);
        double far = model.Weight(300);

        // Assert
        Assert.That(close, Is.GreaterThan(far));
    }

    // ---------- input ----------

    [Test]
    public void Given_a_csv_with_a_repeated_cell_id_When_loaded_Then_it_is_rejected()
    {
        // Arrange
        string path = Path.GetTempFileName();
        File.WriteAllText(path, "cell_id,easting,northing\nA,1,2\nA,3,4\n");
        var source = new CsvCellSource(path);

        // Act + Assert (the call and the exception check are one step)
        Assert.Throws<InvalidDataException>(() => source.Load());
    }

    // ---------- optimisers ----------

    [Test]
    public void Given_two_cells_10m_apart_When_optimised_Then_they_get_different_frequencies()
    {
        // Arrange
        var graph = Build(new List<Cell> { new("X", 0, 0), new("Y", 0, 10) }, 100);

        // Act
        var plan = Annealing().Optimise(graph, 6);

        // Assert
        Assert.That(plan[0], Is.Not.EqualTo(plan[1]));
    }

    [Test]
    public void Given_60_random_cells_When_annealed_Then_cost_is_no_worse_than_greedy()
    {
        // Arrange
        var rng = new Random(5);
        var cells = Enumerable.Range(0, 60)
            .Select(i => new Cell($"c{i}", rng.NextDouble() * 1500, rng.NextDouble() * 1500)).ToList();
        var graph = Build(cells, 400);

        // Act
        double greedyCost = Scoring.Cost(graph, new GreedyOptimiser().Optimise(graph, 6));
        double annealedCost = Scoring.Cost(graph, Annealing().Optimise(graph, 6));

        // Assert
        Assert.That(annealedCost, Is.LessThanOrEqualTo(greedyCost + 1e-9));
    }

    [Test]
    public void Given_the_19_task_cells_When_annealed_Then_the_proven_optimum_is_reached()
    {
        // Arrange
        var cells = TaskCells();
        double radius = 3.5 * SpacingAnalysis.MedianNearestNeighbour(cells, new EuclideanDistance());
        var graph = Build(cells, radius);

        // Act
        var plan = Annealing().Optimise(graph, 6);

        // Assert
        Assert.That(graph.Edges.Count, Is.EqualTo(51));
        Assert.That(Scoring.Cost(graph, plan), Is.EqualTo(1.6114).Within(0.001));
        Assert.That(Scoring.Conflicts(graph, plan), Is.EqualTo(1));
    }

    [TestCase(0)]
    [TestCase(1)]
    public void Given_any_IOptimiser_When_run_on_the_task_data_Then_it_honours_the_contract(int which)
    {
        // Arrange (Liskov: every implementation must be substitutable)
        var cells = TaskCells();
        var graph = Build(cells, 487.3);
        IOptimiser optimiser = which == 0 ? new GreedyOptimiser() : Annealing();

        // Act
        var plan = optimiser.Optimise(graph, 6);

        // Assert
        Assert.That(plan.Length, Is.EqualTo(cells.Count));
        Assert.That(plan.All(f => f >= 0 && f <= 5), Is.True);
    }

    // ---------- dependency inversion ----------

    class FakeSource : ICellSource
    {
        public IReadOnlyList<Cell> Load() => new List<Cell> { new("X", 0, 0), new("Y", 0, 10) };
    }

    class FakeOptimiser : IOptimiser
    {
        public int[] Optimise(InterferenceGraph graph, int frequencyCount) => new[] { 0, 1 };
    }

    class SpyReport : IPlanReport
    {
        public int[]? Received;
        public void Write(InterferenceGraph graph, int[] plan, IReadOnlyList<int> frequencies) => Received = plan;
    }

    [Test]
    public void Given_fake_collaborators_When_the_service_runs_Then_it_needs_no_files_and_passes_the_plan_on()
    {
        // Arrange
        var spy = new SpyReport();
        var service = new AllocationService(new FakeSource(), new EuclideanDistance(),
            new PowerLawModelFactory(100), new FakeOptimiser(), spy);

        // Act
        service.Run(new[] { 110, 111 });

        // Assert
        Assert.That(spy.Received, Is.EqualTo(new[] { 0, 1 }));
    }
}