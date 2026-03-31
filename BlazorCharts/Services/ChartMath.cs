namespace BlazorCharts.Services;

internal static class ChartMath
{
    // ── Axis helpers ──────────────────────────────────────────────────────────

    public static (double min, double max, double step) NiceScale(double dataMin, double dataMax, int ticks = 5)
    {
        if (dataMin == dataMax) { dataMin -= 1; dataMax += 1; }
        double range = dataMax - dataMin;
        double rawStep = range / ticks;
        double magnitude = Math.Pow(10, Math.Floor(Math.Log10(rawStep)));
        double[] nice = { 1, 2, 2.5, 5, 10 };
        double step = nice.Select(n => n * magnitude).First(n => n >= rawStep);
        double min = Math.Floor(dataMin / step) * step;
        double max = Math.Ceiling(dataMax / step) * step;
        return (min, max, step);
    }

    // ── Coordinate mappers ────────────────────────────────────────────────────

    public static double MapX(double value, double dataMin, double dataMax, double plotLeft, double plotRight)
    {
        if (dataMax == dataMin) return (plotLeft + plotRight) / 2;
        return plotLeft + (value - dataMin) / (dataMax - dataMin) * (plotRight - plotLeft);
    }

    public static double MapY(double value, double dataMin, double dataMax, double plotTop, double plotBottom)
    {
        if (dataMax == dataMin) return (plotTop + plotBottom) / 2;
        return plotBottom - (value - dataMin) / (dataMax - dataMin) * (plotBottom - plotTop);
    }

    // ── Polyline / area helpers ───────────────────────────────────────────────

    public static string BuildPolyline(IEnumerable<(double x, double y)> pts) =>
        string.Join(" ", pts.Select(p => $"{p.x:F2},{p.y:F2}"));

    public static string BuildAreaPath(IEnumerable<(double x, double y)> pts, double baseline)
    {
        var list = pts.ToList();
        if (list.Count == 0) return string.Empty;
        var sb = new System.Text.StringBuilder();
        sb.Append($"M {list[0].x:F2} {baseline:F2} ");
        foreach (var (x, y) in list) sb.Append($"L {x:F2} {y:F2} ");
        sb.Append($"L {list[^1].x:F2} {baseline:F2} Z");
        return sb.ToString();
    }

    // ── Polar helpers ─────────────────────────────────────────────────────────

    public static (double x, double y) PolarToXY(double cx, double cy, double r, double angleDeg)
    {
        double rad = (angleDeg - 90) * Math.PI / 180;
        return (cx + r * Math.Cos(rad), cy + r * Math.Sin(rad));
    }

    public static string BuildSlicePath(double cx, double cy, double r, double startDeg, double endDeg, double innerR = 0)
    {
        // clamp sweep
        double sweep = endDeg - startDeg;
        if (sweep >= 360) sweep = 359.9999;

        var (sx, sy) = PolarToXY(cx, cy, r, startDeg);
        var (ex, ey) = PolarToXY(cx, cy, r, startDeg + sweep);
        int largeArc = sweep > 180 ? 1 : 0;

        if (innerR <= 0)
        {
            return $"M {cx:F2} {cy:F2} L {sx:F2} {sy:F2} A {r:F2} {r:F2} 0 {largeArc} 1 {ex:F2} {ey:F2} Z";
        }
        else
        {
            var (isx, isy) = PolarToXY(cx, cy, innerR, startDeg);
            var (iex, iey) = PolarToXY(cx, cy, innerR, startDeg + sweep);
            return $"M {sx:F2} {sy:F2} A {r:F2} {r:F2} 0 {largeArc} 1 {ex:F2} {ey:F2} " +
                   $"L {iex:F2} {iey:F2} A {innerR:F2} {innerR:F2} 0 {largeArc} 0 {isx:F2} {isy:F2} Z";
        }
    }

    // ── Radar helpers ─────────────────────────────────────────────────────────

    public static List<(double x, double y)> RadarPoints(double cx, double cy, double r,
        IList<double> values, double min, double max, int n)
    {
        var pts = new List<(double, double)>();
        for (int i = 0; i < n; i++)
        {
            double ratio = max == min ? 0 : (values[i] - min) / (max - min);
            double angle = 360.0 / n * i;
            pts.Add(PolarToXY(cx, cy, r * ratio, angle));
        }
        return pts;
    }

    // ── Colour palette ────────────────────────────────────────────────────────

    private static readonly string[] Palette =
    {
        "#4f81e8","#e85454","#54c77a","#f5a623","#9b59b6",
        "#1abc9c","#e67e22","#3498db","#e91e63","#00bcd4"
    };

    public static string GetColor(int index, string? overrideColor = null) =>
        overrideColor ?? Palette[index % Palette.Length];

    public static string Transparent(string hex, double alpha)
    {
        if (hex.Length == 7 && hex[0] == '#')
        {
            int r = Convert.ToInt32(hex[1..3], 16);
            int g = Convert.ToInt32(hex[3..5], 16);
            int b = Convert.ToInt32(hex[5..7], 16);
            return $"rgba({r},{g},{b},{alpha:F2})";
        }
        return hex;
    }

    /// <summary>Lighten a hex colour by blending toward white (for hover states).</summary>
    public static string Lighten(string hex, double amount = 0.28)
    {
        if (hex.Length == 7 && hex[0] == '#')
        {
            int r = Convert.ToInt32(hex[1..3], 16);
            int g = Convert.ToInt32(hex[3..5], 16);
            int b = Convert.ToInt32(hex[5..7], 16);
            r = (int)(r + (255 - r) * amount);
            g = (int)(g + (255 - g) * amount);
            b = (int)(b + (255 - b) * amount);
            return $"#{r:X2}{g:X2}{b:X2}";
        }
        return hex;
    }
}
