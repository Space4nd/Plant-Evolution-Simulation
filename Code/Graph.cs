using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms.DataVisualization.Charting;

namespace Plant_Evolution_Simulation.Code
{
    public enum GraphMetric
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
        private int count;                  // tiles (Altitude/Climate/PlantCount) or plants (everything else)

        public GraphMetric Metric;
        public GraphAxis Axis;
        public int Step;           // Lat/Lon: every Nth row/col. Time: every Nth day
        public int? LatFilter;      // only this row (ignored when Axis == Latitude)
        public int? LonFilter;      // only this col (ignored when Axis == Longitude)
        public bool LandOnly;

        /// Creates a graph window measuring one metric. Latitude/Longitude graphs are plotted immediately
        /// (create them after Terrain.Generate()). Time graphs register with the terrain and are fed from Terrain.Step().
        public Graph(Terrain terrain, GraphMetric metric, GraphAxis axis, int step = 1, int? latFilter = null, int? lonFilter = null, bool landOnly = false)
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
                case GraphMetric.Climate:
                    AddSeries("Temperature", SeriesChartType.Line, Color.Firebrick);
                    AddSeries("Rainfall", SeriesChartType.Line, Color.SteelBlue, true);
                    break;
                case GraphMetric.PlantHeight:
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

            Collect(Terrain.TotalDays);
            chart.Invalidate();
        }

        // One bucket per row (Latitude) or column (Longitude); chart invalidated once at the end.
        private void PlotSpatial()
        {
            //bool byLat = Axis == GraphAxis.Latitude;
            //for (int i = 0; i < (byLat ? Terrain.Height : Terrain.Width); i++)
            //{
            //    IEnumerable<int> lats = byLat ? new[] { i } : Range(LatFilter, Terrain.Height);
            //    IEnumerable<int> lons = byLat ? Range(LonFilter, Terrain.Width) : new[] { i };
            //    Tile first = byLat ? Terrain.Tile(i, 0) : Terrain.Tile(0, i);
            //    Collect(byLat ? first.CoordDeg[0] : first.CoordDeg[1], lats, lons);
            //}
            //chart.Invalidate();


            if (Axis == GraphAxis.Latitude)
            {
                Array.Clear(sums, 0, sums.Length);
                count = 0;

                for (int i = 0; i < Terrain.Height; i++)
                {
                    if (i % Step == 0)
                    {
                        Tile tile = Terrain.Tile(i, LonFilter);
                        if (LandOnly && tile.Altitude < 0)
                            continue;
                        Accumulate(tile);
                    }
                }

                if (count == 0)
                    return; // nothing to average (e.g. no plants): skip rather than plot a false 0

                for (int i = 0; i < sums.Length; i++)
                    AddPoint(i, x, Metric == GraphMetric.PlantCount ? sums[i] : sums[i] / count);
            }

        }

        // Totals every sampled tile into one x value, then adds the point(s). Never invalidates.
        private void Collect(double x)
        {
            Array.Clear(sums, 0, sums.Length);
            count = 0;

            switch (this.Axis)
            {
                case GraphAxis.Latitude:
                    for (int i = 0; i < Terrain.Height; i++)
                    {
                        Tile tile = Terrain.Tile(i, LonFilter);
                        if (LandOnly && tile.Altitude < 0)
                            continue;
                        Accumulate(tile);
                    }
                    break;
            }            

            if (count == 0)
                return; // nothing to average (e.g. no plants): skip rather than plot a false 0

            for (int i = 0; i < sums.Length; i++)
                AddPoint(i, x, Metric == GraphMetric.PlantCount ? sums[i] : sums[i] / count);
        }

        private void Accumulate(Tile tile)
        {
            switch (Metric)
            {
                case GraphMetric.Altitude:
                    sums[0] += tile.Altitude;
                    count++;
                    return;
                case GraphMetric.Climate:
                    bool live = Axis == GraphAxis.Time; // live values over time, stable yearly values otherwise
                    sums[0] += live ? tile.Temperature : tile.Biotemperature;
                    sums[1] += live ? tile.Precipitation : tile.PrecipitationAnnual;
                    count++;
                    return;
                case GraphMetric.PlantCount:
                    sums[0] += tile.Plants.Count;
                    count++;
                    return;
            }

            foreach (Plant plant in tile.Plants.Array())
            {
                count++;
                switch (Metric)
                {
                    case GraphMetric.PlantHealth: sums[0] += plant.Health; break;
                    case GraphMetric.PlantHeight:
                        sums[0] += plant.Height;
                        sums[1] += plant.LowestLeaves;
                        break;
                    case GraphMetric.PlantWidth: sums[0] += plant.Width; break;
                    case GraphMetric.RootDepth: sums[0] += plant.Depth; break;
                    default: sums[0] += Gene(plant.Genes, Metric); break;
                }
            }
        }

        private static double Gene(Genome g, GraphMetric metric) => metric switch
        {
            GraphMetric.Gene_SunlightAbsorption => g.SunlightAbsorptionEfficiency,
            GraphMetric.Gene_TemperatureOptimal => g.TemperatureOptimal,
            GraphMetric.Gene_TemperatureRange => g.TemperatureRange,
            GraphMetric.Gene_WaterOptimal => g.WaterOptimal,
            GraphMetric.Gene_WaterRange => g.WaterRange,
            GraphMetric.Gene_MaxHealth => g.MaxHealth,
            GraphMetric.Gene_ReproductionStages => g.ReproductionStages,
            GraphMetric.Gene_OffspringMaxAge => g.OffspringMaxAge,
            GraphMetric.Gene_ReproductionAge => g.ReproductionAge,
            _ => 0
        };

        // ───────────── General chart helpers ─────────────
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

        public void AddSeries(string name, SeriesChartType type)
        {
            AddSeries(name, type, Color.Black);
        }

        public bool AddPoint(int index, double x, double y, bool invalidate = false)
        {
            if (index < 0 || index >= chart.Series.Count)
                return false;

            chart.Series[index].Points.AddXY(x, y);

            if (invalidate)
                chart.Invalidate();
            return true;
        }

        public bool AddPoint(string name, double x, double y, bool invalidate = false)
        {
            int pos = FindSeries(name);
            if (pos == -1)
                return false;

            return AddPoint(pos, x, y, invalidate);
        }

        public int FindSeries(string name)
        {
            for (int i = 0; i < chart.Series.Count; i++)
            {
                if (chart.Series[i].Name == name)
                    return i;
            }
            return -1;
        }

        public void Invalidate()
        {
            chart.Invalidate();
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
                AddPoint(pos2, x, intercept + slope * x, i == n - 1); // only invalidate graph once all points plotted
            }
        }

        public void AddTrend(string name)
        {
            AddTrend(FindSeries(name));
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