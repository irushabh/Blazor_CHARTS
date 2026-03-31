namespace BlazorCharts.Models;

public enum ChartType
{
    Line,
    Bar,
    StackedBar,
    HorizontalBar,
    Area,
    StackedArea,
    Pie,
    Donut,
    Scatter,
    Bubble,
    Radar,
    Mixed
}

public class ChartSeries
{
    public string Label { get; set; } = string.Empty;
    public List<double> Data { get; set; } = new();
    public string? Color { get; set; }
    public ChartType Type { get; set; } = ChartType.Line; // used in Mixed charts
    public double[]? BubbleSizes { get; set; }           // used in Bubble charts
}

public class ChartOptions
{
    public string Title { get; set; } = string.Empty;
    public bool ShowLegend { get; set; } = true;
    public bool ShowGrid { get; set; } = true;
    public bool ShowTooltips { get; set; } = true;
    public bool ShowDataLabels { get; set; } = false;
    public bool Animate { get; set; } = true;
    public int Width { get; set; } = 600;
    public int Height { get; set; } = 400;
    public string? XAxisLabel { get; set; }
    public string? YAxisLabel { get; set; }
    public double? YAxisMin { get; set; }
    public double? YAxisMax { get; set; }
    public int InnerRadiusPct { get; set; } = 50; // for Donut
}

public class ChartData
{
    public List<string> Labels { get; set; } = new();
    public List<ChartSeries> Series { get; set; } = new();
    public ChartOptions Options { get; set; } = new();
}
