using System.Globalization;
using FreqPlan;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

try
{
    var o = CommandLine.Parse(args);

    IOptimiser optimiser = new AnnealingOptimiser(new GreedyOptimiser(), new AnnealingSettings(o.Seed, o.Restarts));
    var reports = new List<IPlanReport> { new ConsoleReport() };
    if (o.SvgPath != null) reports.Add(new SvgReport(o.SvgPath));

    var service = new AllocationService(
        new CsvCellSource(o.File),
        new EuclideanDistance(),
        new PowerLawModelFactory(o.Radius, o.Gamma),
        optimiser,
        new CompositeReport(reports));

    service.Run(o.Frequencies);
    return 0;
}
catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException or FormatException)
{
    Console.Error.WriteLine($"error: {ex.Message}");
    return 2;
}