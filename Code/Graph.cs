using LibNoise.Modifier;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Plant_Evolution_Simulation.Code
{
    public enum GraphMetrics
    {
        Altitude,                   // Latitude / Longitude axis only
        Climate,                    // 2 series: Temperature + Rainfall (rainfall on secondary Y axis)
        Sunlight,
        PlantCount,                 // total
        PlantHealth,
        PlantHeight,                // 2 series: Avg Height + Avg Lowest Leaves
        PlantWidth,
        PlantDepth,
        PlantStoredEnergy,
        PlantSeeds,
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
        private Form Form;
        private Chart chart;
        public string Name;
        private Terrain Terrain;
        private double[] sums;     // running totals for one x value (1 or 2 series)
        bool Closing = false;

        public GraphMetrics Metric;
        public GraphAxis Axis;
        public int Step;           // Lat/Lon: every Nth row/col. Time: every Nth day
        public int? LatFilter;      // only this row (ignored when Axis == Latitude)
        public int? LonFilter;      // only this col (ignored when Axis == Longitude)

        /// Creates a graph window measuring one metric. Latitude/Longitude graphs are plotted immediately
        /// (create them after Terrain.Generate()). Time graphs register with the terrain and are fed from Terrain.Step().
        public Graph(Terrain terrain, GraphMetrics metric, GraphAxis axis, int step = 1, int? latFilter = null, int? lonFilter = null, bool plot = true)
        {
            Application.EnableVisualStyles();
            chart = new Chart { Dock = DockStyle.Fill };
            chart.ChartAreas.Add(new ChartArea("default"));

            Terrain = terrain;
            Metric = metric;
            Axis = axis;
            Step = Math.Max(step, 1);
            LatFilter = latFilter;
            LonFilter = lonFilter;
            Name = $"{Metric} vs {Axis} @ ({(LatFilter is null ? "n/a" : LatFilter)}, {(LonFilter is null ? "n/a" : LonFilter)})";

            switch (metric)
            {
                case GraphMetrics.Climate:
                    AddSeries("Temperature", SeriesChartType.Line, Color.Firebrick);
                    AddSeries("Rainfall", SeriesChartType.Line, Color.SteelBlue, true);
                    break;
                case GraphMetrics.PlantHeight:
                    AddSeries("Avg Height", SeriesChartType.Line, Color.ForestGreen);
                    AddSeries("Avg Lowest Leaves", SeriesChartType.Line, Color.DarkOrange);
                    break;
                default:
                    AddSeries(metric.ToString(), SeriesChartType.Line, Color.Firebrick);
                    break;
            }
            sums = new double[chart.Series.Count];
            AddLegend();

            if (axis != GraphAxis.Time && plot)
                PlotSpatial();
        }

        public void Update() // called by terrain.step
        {
            if (Axis != GraphAxis.Time || Terrain.TotalDays % Step != 0 || !Terrain.IsNoon)
                return;

            Tile tile = Terrain.Tile(LatFilter.Value, LonFilter.Value);

            Array.Clear(sums, 0, sums.Length);
            int count = Accumulate(tile);
            if (count == 0) // only 0 if measuring plants and no plants to measure
                return;

            for (int j = 0; j < sums.Length; j++)
                AddPoint(j, Terrain.TotalDays, Metric == GraphMetrics.PlantCount ? sums[j] : sums[j] / count);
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

                        int count = Accumulate(tile);
                        if (count == 0) // only 0 if measuring plants and no plants to measure
                            continue;

                        for (int j = 0; j < sums.Length; j++)
                            AddPoint(j, tile.CoordDeg[0], Metric == GraphMetrics.PlantCount ? sums[j] : sums[j] / count);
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

                        int count = Accumulate(tile);
                        if (count == 0) // only 0 if measuring plants and no plants to measure
                            continue;

                        for (int j = 0; j < sums.Length; j++)
                            AddPoint(j, tile.CoordDeg[1], Metric == GraphMetrics.PlantCount ? sums[j] : sums[j] / count);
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
                case GraphMetrics.Altitude:
                    sums[0] += tile.Altitude;
                    return 1;
                case GraphMetrics.Climate:
                    bool live = Axis == GraphAxis.Time; // live values over time, stable yearly values otherwise
                    sums[0] += live ? tile.Temperature : tile.Biotemperature;
                    sums[1] += live ? tile.Precipitation : tile.PrecipitationAnnual;
                    return 1;
                case GraphMetrics.Sunlight:
                    sums[0] += tile.Sunlight;
                    return 1;
                case GraphMetrics.PlantCount:
                    sums[0] += tile.Plants.Count;
                    return 1;
            } // Tile stats

            foreach (Plant plant in tile.Plants.Array())
            {
                count++;
                switch (Metric)
                {
                    case GraphMetrics.PlantHealth: 
                        sums[0] += plant.Health; 
                        break;
                    case GraphMetrics.PlantHeight:
                        sums[0] += plant.Height;
                        sums[1] += plant.LowestLeaves;
                        break;
                    case GraphMetrics.PlantWidth: 
                        sums[0] += plant.Width; 
                        break;
                    case GraphMetrics.PlantDepth: 
                        sums[0] += plant.Depth; 
                        break;
                    case GraphMetrics.PlantStoredEnergy:
                        sums[0] += plant.EnergyStored;
                        break;
                    case GraphMetrics.PlantSeeds:
                        sums[0] += plant.Seeds.Count;
                        break;
                    case GraphMetrics.Gene_SunlightAbsorption:
                        sums[0] += plant.Genes.SunlightAbsorptionEfficiency;
                        break;
                    case GraphMetrics.Gene_TemperatureOptimal:
                        sums[0] += plant.Genes.TemperatureOptimal;
                        break;
                    case GraphMetrics.Gene_TemperatureRange:
                        sums[0] += plant.Genes.TemperatureRange;
                        break;
                    case GraphMetrics.Gene_WaterOptimal:
                        sums[0] += plant.Genes.WaterOptimal;
                        break;
                    case GraphMetrics.Gene_WaterRange:
                        sums[0] += plant.Genes.WaterRange;
                        break;
                    case GraphMetrics.Gene_MaxHealth:
                        sums[0] += plant.Genes.MaxHealth;
                        break;
                    case GraphMetrics.Gene_ReproductionStages:
                        sums[0] += plant.Genes.ReproductionStages;
                        break;
                    case GraphMetrics.Gene_OffspringMaxAge:
                        sums[0] += plant.Genes.OffspringMaxAge;
                        break;
                    case GraphMetrics.Gene_ReproductionAge:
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

        public void Show()
        {
            if (Form is null)
            {
                Form = new() { Width = 800, Height = 450, Text = Name };
                Form.Controls.Add(chart);
                Form.FormClosing += FormClosing;
            }
            Form.Show();
            if (Form.WindowState == FormWindowState.Minimized)
                Form.WindowState = FormWindowState.Normal;
            Form.BringToFront();
        }

        private void FormClosing(Object sender, EventArgs e)
        {
            if (!Closing && (e as FormClosingEventArgs).CloseReason == CloseReason.UserClosing)
            {
                (e as FormClosingEventArgs).Cancel = true;    // keep the chart alive so Load Graph can reopen it
                Form.Hide();
            }
        }

        public void Close() // for Delete Graph
        {
            Closing = true;
            Form?.Close();
            chart.Dispose();
        }

        public void Save(DirectoryInfo directory)
        {
            directory.Create();

            using (StreamWriter sw = new(Path.Combine(directory.FullName, "Settings.txt"), false))
            {
                sw.WriteLine(Metric);
                sw.WriteLine(Axis);
                sw.WriteLine(Step);
                sw.WriteLine(LatFilter.ToString());
                sw.WriteLine(LonFilter.ToString());
            }

            for (int i = 0; i < sums.Length; i++)
            {
                using (StreamWriter sw = new(Path.Combine(directory.FullName, $"Series_{i}.txt")))
                {
                    foreach (DataPoint point in chart.Series[i].Points)
                    {
                        sw.WriteLine(point.XValue);
                        sw.WriteLine(point.YValues[0]);
                    }
                }
            }
        }

        public static Graph Load(Terrain terrain, DirectoryInfo directory)
        {
            GraphMetrics metric;
            GraphAxis axis;
            int step;
            int? latFilter;
            int? lonFilter;

            using (StreamReader sr = new(Path.Combine(directory.FullName, "Settings.txt")))
            {
                metric = Enum.Parse<GraphMetrics>(sr.ReadLine());
                axis = Enum.Parse<GraphAxis>(sr.ReadLine());
                step = Convert.ToInt16(sr.ReadLine());
                latFilter = Convert.ToInt16(sr.ReadLine());
                lonFilter = Convert.ToInt16(sr.ReadLine());
            }

            Graph graph = new(terrain, metric, axis, step, latFilter, lonFilter, false);

            for (int i = 0; i < graph.sums.Length; i++)
            {
                using (StreamReader reader = new(Path.Combine(directory.FullName, $"Series_{i}.txt")))
                {
                    string x;
                    while ((x = reader.ReadLine()) != null)
                    {
                        string y = reader.ReadLine();
                        if (y == null)
                            break;                              // truncated file, ignore the dangling x
                        graph.AddPoint(i, Convert.ToDouble(x), Convert.ToDouble(y));
                    }
                }
            }

            graph.chart.Invalidate();
            return graph;
        }
    }
}