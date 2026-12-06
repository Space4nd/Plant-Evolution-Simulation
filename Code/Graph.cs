using System.Windows.Forms.DataVisualization.Charting;

namespace Plant_Evolution_Simulation.Code
{
    public enum Metrics
    {
        Altitude,                   // Latitude / Longitude axis only
        Climate,                    // 2 series: Temperature + Rainfall (rainfall on secondary Y axis)
        PlantCount,                 // total
        PlantHealth,
        PlantHeight,                // 2 series: Avg Height + Avg Lowest Leaves
        PlantWidth,
        RootDepth,
        Gene_SunlightAbsorption,
        Gene_TemperatureOptimal,
        Gene_TemperatureRange,
        Gene_WaterOptimal,
        Gene_WaterRange,
        Gene_MaxHealth,
        Gene_ReproductionStages,
        Gene_OffspringMaxAge,
        Gene_ReproductionAge
    }

    public enum GraphAxis { Latitude, Longitude, Time }

    public class Graph
    {
        private Chart chart;

        private Terrain Terrain;
        private double[] sums;     // running totals for one x value (1 or 2 series)

        public Metrics Metric;
        public GraphAxis Axis;
        public int Step;           // Lat/Lon: every Nth row/col. Time: every Nth day
        public int? LatFilter;      // only this row (ignored when Axis == Latitude)
        public int? LonFilter;      // only this col (ignored when Axis == Longitude)
        public bool LandOnly;

        /// Creates a graph window measuring one metric. Latitude/Longitude graphs are plotted immediately
        /// (create them after Terrain.Generate()). Time graphs register with the terrain and are fed from Terrain.Step().
        public Graph(Terrain terrain, Metrics metric, GraphAxis axis, int step = 1, int? latFilter = null, int? lonFilter = null, bool landOnly = false)
        {
            Terrain = terrain;
            Metric = metric;
            Axis = axis;
            Step = Math.Max(step, 1);
            LatFilter = latFilter;
            LonFilter = lonFilter;
            LandOnly = landOnly;

            Application.EnableVisualStyles();
            chart = new Chart { Dock = DockStyle.Fill };
            chart.ChartAreas.Add(new ChartArea("default"));

            Form form = new()
            {
                Width = 800,
                Height = 450,
                Text = $"{metric} vs {axis}"
            };
            form.Controls.Add(chart);
            form.FormClosed += (sender, e) => terrain.Graphs.Remove(this);
            form.Show();

            switch (metric)
            {
                case Metrics.Climate:
                    AddSeries("Temperature", SeriesChartType.Line, Color.Firebrick);
                    AddSeries("Rainfall", SeriesChartType.Line, Color.SteelBlue, true);
                    break;
                case Metrics.PlantHeight:
                    AddSeries("Avg Height", SeriesChartType.Line, Color.ForestGreen);
                    AddSeries("Avg Lowest Leaves", SeriesChartType.Line, Color.DarkOrange);
                    break;
                default:
                    AddSeries(metric.ToString(), SeriesChartType.Line, Color.Firebrick);
                    break;
            }
            sums = new double[chart.Series.Count];
            AddLegend();

            terrain.Graphs.Add(this);

            if (axis != GraphAxis.Time)
                PlotSpatial();
        }

        public void Update() // called by terrain.step
        {
            if (Axis != GraphAxis.Time || Terrain.TotalDays % Step != 0 || !Terrain.IsNoon)
                return;

            Tile tile = Terrain.Tile(LatFilter.Value, LonFilter.Value);
            if (LandOnly && tile.Altitude < 0)
                return;

            Array.Clear(sums, 0, sums.Length);
            int count = Accumulate(tile);
            if (count == 0) // only 0 if measuring plants and no plants to measure
                return;

            for (int j = 0; j < sums.Length; j++)
                AddPoint(j, Terrain.TotalDays, Metric == Metrics.PlantCount ? sums[j] : sums[j] / count);
            chart.Invalidate();
        }

        private void PlotSpatial() // One-time latitude / longitude axis plot
        {
            if (Axis == GraphAxis.Latitude)
            {
                for (int i = 0; i < Terrain.Height; i++)
                {
                    if (i % Step == 0)
                    {
                        Array.Clear(sums, 0, sums.Length);
                        Tile tile = Terrain.Tile(i, LonFilter.Value);
                        if (LandOnly && tile.Altitude < 0)
                            continue;

                        int count = Accumulate(tile);
                        if (count == 0) // only 0 if measuring plants and no plants to measure
                            continue;

                        for (int j = 0; j < sums.Length; j++)
                            AddPoint(j, tile.CoordDeg[0], Metric == Metrics.PlantCount ? sums[j] : sums[j] / count);
                    }
                }
            }
            else
            {
                for (int i = 0; i < Terrain.Width; i++)
                {
                    if (i % Step == 0)
                    {
                        Array.Clear(sums, 0, sums.Length);
                        Tile tile = Terrain.Tile(LatFilter.Value, i);
                        if (LandOnly && tile.Altitude < 0)
                            continue;

                        int count = Accumulate(tile);
                        if (count == 0) // only 0 if measuring plants and no plants to measure
                            continue;

                        for (int j = 0; j < sums.Length; j++)
                            AddPoint(j, tile.CoordDeg[1], Metric == Metrics.PlantCount ? sums[j] : sums[j] / count);
                    }
                }
            }
            chart.Invalidate();
        }

        private int Accumulate(Tile tile)
        {
            int count = 0;
            switch (Metric)
            {
                case Metrics.Altitude:
                    sums[0] += tile.Altitude;
                    return 1;
                case Metrics.Climate:
                    bool live = Axis == GraphAxis.Time; // live values over time, stable yearly values otherwise
                    sums[0] += live ? tile.Temperature : tile.Biotemperature;
                    sums[1] += live ? tile.Precipitation : tile.PrecipitationAnnual;
                    return 1;
                case Metrics.PlantCount:
                    sums[0] += tile.Plants.Count;
                    return 1;
            } // Tile stats

            foreach (Plant plant in tile.Plants.Array())
            {
                count++;
                switch (Metric)
                {
                    case Metrics.PlantHealth: 
                        sums[0] += plant.Health; 
                        break;
                    case Metrics.PlantHeight:
                        sums[0] += plant.Height;
                        sums[1] += plant.LowestLeaves;
                        break;
                    case Metrics.PlantWidth: 
                        sums[0] += plant.Width; 
                        break;
                    case Metrics.RootDepth: 
                        sums[0] += plant.Depth; 
                        break;
                    case Metrics.Gene_SunlightAbsorption:
                        sums[0] += plant.Genes.SunlightAbsorptionEfficiency;
                        break;
                    case Metrics.Gene_TemperatureOptimal:
                        sums[0] += plant.Genes.TemperatureOptimal;
                        break;
                    case Metrics.Gene_TemperatureRange:
                        sums[0] += plant.Genes.TemperatureRange;
                        break;
                    case Metrics.Gene_WaterOptimal:
                        sums[0] += plant.Genes.WaterOptimal;
                        break;
                    case Metrics.Gene_WaterRange:
                        sums[0] += plant.Genes.WaterRange;
                        break;
                    case Metrics.Gene_MaxHealth:
                        sums[0] += plant.Genes.MaxHealth;
                        break;
                    case Metrics.Gene_ReproductionStages:
                        sums[0] += plant.Genes.ReproductionStages;
                        break;
                    case Metrics.Gene_OffspringMaxAge:
                        sums[0] += plant.Genes.OffspringMaxAge;
                        break;
                    case Metrics.Gene_ReproductionAge:
                        sums[0] += plant.Genes.ReproductionAge;
                        break;
                }
            }
            return count;
        }

        public void AddSeries(string name, SeriesChartType type, Color colour, bool secondaryAxis = false)
        {
            Series series = new(name)
            {
                ChartType = type,
                Color = colour,
                ChartArea = "default",
                MarkerStyle = MarkerStyle.Cross,
                YAxisType = secondaryAxis ? AxisType.Secondary : AxisType.Primary
            };
            chart.Series.Add(series);
        }

        public bool AddPoint(int index, double x, double y)
        {
            if (index < 0 || index >= chart.Series.Count)
                return false;

            chart.Series[index].Points.AddXY(x, y);

            return true;
        }

        public void AddTrend(int pos)
        {
            Series series = chart.Series[pos];
            int n = series.Points.Count;
            double[] xs = new double[n];
            double[] ys = new double[n];
            for (int i = 0; i < n; i++)
            {
                xs[i] = series.Points[i].XValue;
                ys[i] = series.Points[i].YValues[0];
            }

            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
            for (int i = 0; i < n; i++)
            {
                sumX += xs[i];
                sumY += ys[i];
                sumXY += xs[i] * ys[i];
                sumX2 += xs[i] * xs[i];
            }

            double denominator = n * sumX2 - sumX * sumX;
            double slope = denominator == 0 ? 0 : (n * sumXY - sumX * sumY) / denominator;
            double intercept = (sumY - slope * sumX) / n;

            AddSeries($"{series.Name}_TREND", SeriesChartType.Line, series.Color);
            int pos2 = chart.Series.Count - 1;
            chart.Series[pos2].BorderWidth = 2;
            chart.Series[pos2].MarkerStyle = MarkerStyle.None;
            for (int i = 0; i < n; i++)
            {
                double x = series.Points[i].XValue;
                AddPoint(pos2, x, intercept + slope * x);
            }
        }

        public void AddLegend()
        {
            Legend legend = new()
            {
                DockedToChartArea = "default",
                Name = "Legend"
            };

            chart.Legends.Add(legend);

            foreach (Series series in chart.Series)
            {
                series.Legend = "Legend";
            }
        }
    }
}