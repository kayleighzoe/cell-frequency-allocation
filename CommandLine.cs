using System.Globalization;

namespace FreqPlan;

public record CommandLineOptions(string File, List<int> Frequencies, double? Radius, double Gamma,
                                 int Seed, int Restarts, string? SvgPath);

public static class CommandLine
{
    public static CommandLineOptions Parse(string[] args)
    {
        string? file = null, svg = null;
        var freqs = Enumerable.Range(110, 6).ToList();
        double? radius = null;
        double gamma = 3.0;
        int seed = 42, restarts = 16;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--freqs": freqs = ParseFreqs(Next(args, ref i)); break;
                case "--radius": radius = double.Parse(Next(args, ref i), CultureInfo.InvariantCulture); break;
                case "--gamma": gamma = double.Parse(Next(args, ref i), CultureInfo.InvariantCulture); break;
                case "--seed": seed = int.Parse(Next(args, ref i)); break;
                case "--restarts": restarts = int.Parse(Next(args, ref i)); break;
                case "--svg": svg = Next(args, ref i); break;
                default:
                    if (args[i].StartsWith("--")) throw new ArgumentException($"Unknown option {args[i]}");
                    file = args[i];
                    break;
            }
        }
        if (file == null)
            throw new ArgumentException("Usage: FreqPlan <cells.csv> [--freqs 110-115] [--radius M] [--gamma G] [--seed N] [--restarts N] [--svg out.svg]");
        return new CommandLineOptions(file, freqs, radius, gamma, seed, restarts, svg);
    }

    private static string Next(string[] args, ref int i)
    {
        if (i + 1 >= args.Length) throw new ArgumentException($"{args[i]} needs a value");
        return args[++i];
    }

    private static List<int> ParseFreqs(string spec)
    {
        var result = new List<int>();
        foreach (var part in spec.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var bits = part.Split('-');
            if (bits.Length == 2)
            {
                int a = int.Parse(bits[0]), b = int.Parse(bits[1]);
                if (b < a) throw new ArgumentException($"Bad range '{part}'");
                result.AddRange(Enumerable.Range(a, b - a + 1));
            }
            else result.Add(int.Parse(part));
        }
        if (result.Count == 0 || result.Distinct().Count() != result.Count)
            throw new ArgumentException("Frequencies must be a non-empty list without duplicates.");
        return result;
    }
}