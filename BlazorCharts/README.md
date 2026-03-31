# BlazorCharts 📊

**A lightweight, zero-JavaScript Blazor Razor Class Library for all major chart types.**

Pure C# + SVG. No Chart.js, no Plotly, no interop.

---

## ✨ Features

| Feature | Detail |
|---|---|
| **Chart Types** | Line, Bar, Stacked Bar, Horizontal Bar, Area, Stacked Area, Pie, Donut, Scatter, Bubble, Radar, **Mixed** |
| **No JavaScript** | 100% C# + SVG — no JS interop required |
| **Lightweight** | Single CSS file + zero runtime dependencies |
| **CSS Animations** | Smooth draw-in animations out of the box |
| **Dark Mode** | `prefers-color-scheme` aware via CSS variables |
| **Responsive** | Scales on small screens via SVG viewBox |
| **Tooltips** | Native SVG `<title>` tooltips (no JS needed) |
| **Accessible** | ARIA labels, semantic SVG |

---

## 📦 Installation

### 1. Reference the RCL in your project

```xml
<!-- In your Blazor app .csproj -->
<ProjectReference Include="..\BlazorCharts\BlazorCharts.csproj" />
```

### 2. Add the CSS

In your `App.razor` or `_Layout.cshtml` / `index.html`:

```html
<link rel="stylesheet" href="_content/BlazorCharts/BlazorCharts.css" />
```

### 3. Add `_Imports.razor` entry (optional)

```razor
@using BlazorCharts.Components
@using BlazorCharts.Models
```

---

## 🚀 Quick Start

```razor
<Chart Data="@MyData" Type="ChartType.Line" />

@code {
    ChartData MyData = new()
    {
        Labels = new() { "Jan", "Feb", "Mar", "Apr" },
        Options = new() { Title = "Sales 2024", Width = 500, Height = 320 },
        Series = new()
        {
            new() { Label = "Revenue", Data = new() { 42, 55, 38, 70 } },
            new() { Label = "Expenses", Data = new() { 30, 28, 35, 40 } }
        }
    };
}
```

---

## 📊 All Chart Types

### Line Chart
```razor
<Chart Data="@data" Type="ChartType.Line" />
```

### Bar Chart (grouped)
```razor
<Chart Data="@data" Type="ChartType.Bar" />
```

### Stacked Bar
```razor
<Chart Data="@data" Type="ChartType.StackedBar" />
```

### Horizontal Bar
```razor
<Chart Data="@data" Type="ChartType.HorizontalBar" />
```

### Area Chart
```razor
<Chart Data="@data" Type="ChartType.Area" />
```

### Stacked Area
```razor
<Chart Data="@data" Type="ChartType.StackedArea" />
```

### Pie Chart
```razor
<Chart Data="@data" Type="ChartType.Pie" />
```

### Donut Chart
```razor
<Chart Data="@data" Type="ChartType.Donut" />
<!-- Control inner radius: Options.InnerRadiusPct = 55 (default 50) -->
```

### Scatter Plot
```razor
<Chart Data="@data" Type="ChartType.Scatter" />
```

### Bubble Chart
```razor
// Set BubbleSizes on your ChartSeries
new ChartSeries {
    Label = "Markets",
    Data = new() { 30, 55, 80 },
    BubbleSizes = new double[] { 15, 40, 80 }
}
<Chart Data="@data" Type="ChartType.Bubble" />
```

### Radar Chart
```razor
// Labels = axis names (minimum 3)
<Chart Data="@data" Type="ChartType.Radar" />
```

### Mixed Chart (Bar + Line + Area combined)
```razor
// Set Type per Series for mixed rendering
Series = new()
{
    new() { Label = "Revenue",  Type = ChartType.Bar,  Data = ... },
    new() { Label = "Target",   Type = ChartType.Line, Data = ... },
    new() { Label = "Forecast", Type = ChartType.Area, Data = ... }
}
<Chart Data="@data" Type="ChartType.Mixed" />
```

---

## ⚙️ ChartOptions Reference

```csharp
new ChartOptions
{
    Title          = "My Chart",      // Optional title
    Width          = 600,             // SVG width (px)
    Height         = 400,             // SVG height (px)
    ShowLegend     = true,            // Show/hide legend
    ShowGrid       = true,            // Show/hide grid lines
    ShowTooltips   = true,            // SVG native tooltips on hover
    ShowDataLabels = false,           // Value labels inside bars
    Animate        = true,            // CSS draw-in animations
    XAxisLabel     = "Month",         // Optional X-axis title
    YAxisLabel     = "$K",            // Optional Y-axis title
    YAxisMin       = null,            // Override Y min
    YAxisMax       = null,            // Override Y max
    InnerRadiusPct = 50,              // Donut hole size (%)
}
```

---

## 🎨 Theming

Override CSS variables anywhere in your app:

```css
:root {
    --bc-bg:   #ffffff;   /* chart background       */
    --bc-text: #374151;   /* primary text            */
    --bc-muted:#9ca3af;   /* axis / legend text      */
    --bc-grid: #e5e7eb;   /* grid line color         */
    --bc-axis: #d1d5db;   /* axis line color         */
}
```

Automatic dark mode is built in via `@media (prefers-color-scheme: dark)`.

### Custom series colours
```csharp
new ChartSeries { Label = "Revenue", Color = "#6366f1", Data = ... }
```

---

## 📁 Project Structure

```
BlazorCharts/
├── BlazorCharts.csproj
├── _Imports.razor
├── Models/
│   └── ChartModels.cs          # ChartData, ChartSeries, ChartOptions, ChartType
├── Services/
│   └── ChartMath.cs            # Pure C# math helpers (no deps)
├── Components/
│   ├── Chart.razor             # Main component + shared layout
│   ├── Chart.Cartesian.razor   # Line/Bar/Area/Scatter/Bubble/Mixed
│   └── Chart.Radial.razor      # Pie/Donut/Radar + Legend
└── wwwroot/
    └── BlazorCharts.css        # All styles
```

---

## 🔧 Compatibility

- .NET 8+ (Blazor Server, WASM, Hybrid)
- No JavaScript runtime dependency
- Works in SSR (Static Server Rendering) mode

---

## 📄 License

MIT
