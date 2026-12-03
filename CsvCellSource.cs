using System.Globalization;

namespace FreqPlan;

public class CsvCellSource : ICellSource
{
    private readonly string _path;

    public CsvCellSource(string path) => _path = path;

    public IReadOnlyList<Cell> Load()
    {
        var lines = File.ReadAllLines(_path).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
        if (lines.Count < 2) throw new InvalidDataException("File needs a header row and at least one cell.");

        var header = lines[0].Split(',').Select(h => h.Trim().ToLowerInvariant()).ToArray();
        int iId = FindColumn(header, "cell_id", "cell id", "id");
        int iE = FindColumn(header, "easting");
        int iN = FindColumn(header, "northing");

        var cells = new List<Cell>();
        var seen = new HashSet<string>();
        for (int row = 1; row < lines.Count; row++)
        {
            var parts = lines[row].Split(',');
            if (parts.Length != header.Length)
                throw new InvalidDataException($"Row {row}: expected {header.Length} fields but found {parts.Length}.");
            string id = parts[iId].Trim();
            if (!seen.Add(id)) throw new InvalidDataException($"Duplicate cell id '{id}'.");
            cells.Add(new Cell(id, ParseNumber(parts[iE], row), ParseNumber(parts[iN], row)));
        }
        return cells;
    }

    private static int FindColumn(string[] header, params string[] names)
    {
        foreach (var name in names)
        {
            int i = Array.IndexOf(header, name);
            if (i >= 0) return i;
        }
        throw new InvalidDataException($"Missing column '{names[0]}'.");
    }

    private static double ParseNumber(string text, int row)
    {
        if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
            throw new InvalidDataException($"Row {row}: '{text}' is not a number.");
        return v;
    }
}