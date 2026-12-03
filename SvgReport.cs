using System.Globalization;
using System.Security;
using System.Text;

namespace FreqPlan;

public class SvgReport : IPlanReport
{
    private static readonly string[] Palette = { "#257de0", "#f47230", "#00b894", "#f2a600", "#ee7fac", "#008a17" };
    private readonly string _path;

    public SvgReport(string path) => _path = path;

    private static string F(double v) => v.ToString("F1", CultureInfo.InvariantCulture);

    public void Write(InterferenceGraph g, int[] plan, IReadOnlyList<int> frequencies)
    {
        const int W = 900, H = 960, pad = 70;
        var cells = g.Cells;
        double minE = cells.Min(c => c.E), maxE = cells.Max(c => c.E);
        double minN = cells.Min(c => c.N), maxN = cells.Max(c => c.N);
        double span = Math.Max(Math.Max(maxE - minE, maxN - minN), 1.0);
        double scale = (W - 2 * pad) / span;

        var px = cells.Select(c => pad + (c.E - minE) * scale).ToArray();
        var py = cells.Select(c => (H - 60) - pad - (c.N - minN) * scale).ToArray();

        for (int i = 0; i < px.Length; i++)
            for (int j = i + 1; j < px.Length; j++)
            {
                double dx = px[j] - px[i], dy = py[j] - py[i], d = Math.Sqrt(dx * dx + dy * dy);
                if (d >= 30) continue;
                if (d < 1e-9) { dx = 1; dy = 0; d = 1; }
                double push = (30 - d) / 2;
                px[i] -= dx / d * push; py[i] -= dy / d * push;
                px[j] += dx / d * push; py[j] += dy / d * push;
            }

        var sb = new StringBuilder();
        sb.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\">");
        sb.AppendLine($"<rect width=\"{W}\" height=\"{H}\" fill=\"white\"/>");

        foreach (var e in g.Edges)
        {
            bool same = plan[e.A] == plan[e.B];
            string style = same
                ? "stroke=\"#d62728\" stroke-width=\"3\" stroke-dasharray=\"6 4\""
                : "stroke=\"#9c9c9c\" stroke-width=\"1\" stroke-opacity=\"0.6\"";
            sb.AppendLine($"<line x1=\"{F(px[e.A])}\" y1=\"{F(py[e.A])}\" x2=\"{F(px[e.B])}\" y2=\"{F(py[e.B])}\" {style}/>");
        }

        for (int i = 0; i < cells.Count; i++)
        {
            int c = plan[i];
            string ink = (c == 0 || c == 2 || c == 5) ? "white" : "#191919";
            sb.AppendLine($"<circle cx=\"{F(px[i])}\" cy=\"{F(py[i])}\" r=\"16\" fill=\"{Palette[c % Palette.Length]}\" stroke=\"white\" stroke-width=\"2\"/>");
            sb.AppendLine($"<text x=\"{F(px[i])}\" y=\"{F(py[i] - 2)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"12\" font-weight=\"bold\" fill=\"{ink}\">{SecurityElement.Escape(cells[i].Id)}</text>");
            sb.AppendLine($"<text x=\"{F(px[i])}\" y=\"{F(py[i] + 10)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"9\" fill=\"{ink}\">{frequencies[c]}</text>");
        }

        for (int f = 0; f < frequencies.Count; f++)
        {
            int x = pad + f * 110;
            sb.AppendLine($"<circle cx=\"{x}\" cy=\"{H - 30}\" r=\"8\" fill=\"{Palette[f % Palette.Length]}\"/>");
            sb.AppendLine($"<text x=\"{x + 14}\" y=\"{H - 26}\" font-family=\"sans-serif\" font-size=\"12\" fill=\"#666\">{frequencies[f]}</text>");
        }
        sb.AppendLine("</svg>");
        File.WriteAllText(_path, sb.ToString());
    }
}