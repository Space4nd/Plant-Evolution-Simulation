//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web;
//using System.Windows.Forms.DataVisualization.Charting;

//namespace Plant_Evolution_Simulation.Code
//{
//    public enum GraphMetric
//    {
//        None = 0,
//        Altitude = 1 << 0,              // Latitude / Longitude axis only
//        Climate = 1 << 1,               // Temperature + Rainfall
//        PlantCount = 1 << 2,
//        PlantHealth = 1 << 3,
//        PlantHeight = 1 << 4,           // Height AND lowest leaves
//        PlantWidth = 1 << 5,
//        RootDepth = 1 << 6,
//        GeneSunlightAbsorption = 1 << 7,
//        GeneTemperatureOptimal = 1 << 8,
//        GeneTemperatureRange = 1 << 9,
//        GeneWaterOptimal = 1 << 10,
//        GeneWaterRange = 1 << 11,
//        GeneMaxHealth = 1 << 12,
//        GeneReproductionStages = 1 << 13,
//        GeneOffspringMaxAge = 1 << 14,
//        GeneReproductionAge = 1 << 15,
//        AllGenes = GeneSunlightAbsorption | GeneTemperatureOptimal | GeneTemperatureRange | GeneWaterOptimal | GeneWaterRange | GeneMaxHealth | GeneReproductionStages | GeneOffspringMaxAge | GeneReproductionAge
//    }

//    public enum GraphAxis { Latitude, Longitude, Time }

//    internal class Graph
//    {
//        private Chart chart;
//        #region Terrain graphing
//        private enum Div { None, Tiles, Plants }

//        // One row per plotted series. Row index == index into Bucket.Sum.
//        private static readonly (string Name, GraphMetric Metric, Div Div, bool Secondary)[] Columns =
//        {
//            ("Altitude",            GraphMetric.Altitude,               Div.Tiles,  false), // 0
//            ("Temperature",         GraphMetric.Climate,                Div.Tiles,  false), // 1
//            ("Rainfall",            GraphMetric.Climate,                Div.Tiles,  true),  // 2 (own Y axis)
//            ("Plant Count",         GraphMetric.PlantCount,             Div.None,   false), // 3 (total, not an average)
//            ("Avg Health",          GraphMetric.PlantHealth,            Div.Plants, false), // 4
//            ("Avg Height",          GraphMetric.PlantHeight,            Div.Plants, false), // 5
//            ("Avg Lowest Leaves",   GraphMetric.PlantHeight,            Div.Plants, false), // 6
//            ("Avg Width",           GraphMetric.PlantWidth,             Div.Plants, false), // 7
//            ("Avg Root Depth",      GraphMetric.RootDepth,              Div.Plants, false), // 8
//            ("Sunlight Absorption", GraphMetric.GeneSunlightAbsorption, Div.Plants, false), // 9
//            ("Temperature Optimal", GraphMetric.GeneTemperatureOptimal, Div.Plants, false), // 10
//            ("Temperature Range",   GraphMetric.GeneTemperatureRange,   Div.Plants, false), // 11
//            ("Water Optimal",       GraphMetric.GeneWaterOptimal,       Div.Plants, false), // 12
//            ("Water Range",         GraphMetric.GeneWaterRange,         Div.Plants, false), // 13
//            ("Max Health",          GraphMetric.GeneMaxHealth,          Div.Plants, false), // 14
//            ("Reproduction Stages", GraphMetric.GeneReproductionStages, Div.Plants, false), // 15
//            ("Offspring Max Age",   GraphMetric.GeneOffspringMaxAge,    Div.Plants, false), // 16
//            ("Reproduction Age",    GraphMetric.GeneReproductionAge,    Div.Plants, false), // 17
//        };

//        private const int PlantCountColumn = 3;

//        private static readonly Color[] Palette =
//        {
//            Color.Firebrick, Color.SteelBlue, Color.ForestGreen, Color.DarkOrange, Color.MediumPurple, Color.Teal,
//            Color.Goldenrod, Color.DeepPink, Color.SaddleBrown, Color.SlateGray, Color.Crimson, Color.DarkCyan,
//            Color.OliveDrab, Color.Indigo, Color.Chocolate, Color.Navy, Color.Gray, Color.Black
//        };

//        private sealed class Bucket // running totals for one x value (a latitude, longitude or day)
//        {
//            public double X;
//            public int Tiles;
//            public double[] Sum = new double[Columns.Length];
//        }

//        private readonly Terrain terrain;
//        private readonly GraphMetric metrics;
//        private readonly GraphAxis axis;
//        private readonly int step;          // Lat/Lon: every Nth tile. Time: every Nth day
//        private readonly int? latFilter;    // only this row (ignored on the Latitude axis)
//        private readonly int? lonFilter;    // only this column (ignored on the Longitude axis)
//        private readonly bool landOnly;
//        private readonly int[] seriesOf = new int[Columns.Length]; // column -> chart series index, -1 if unused

//        public Graph(Terrain terrain, GraphMetric metrics, GraphAxis axis, int step = 1, int? latFilter = null, int? lonFilter = null, bool landOnly = false, string title = "Graph")
//        {
//            this.terrain = terrain;
//            this.axis = axis;
//            this.step = Math.Max(step, 1);
//            this.latFilter = latFilter;
//            this.lonFilter = lonFilter;
//            this.landOnly = landOnly;
//            this.metrics = metrics;

//            for (int i = 0; i < Columns.Length; i++)
//            {
//                seriesOf[i] = -1;
//                if ((this.metrics & Columns[i].Metric) == 0)
//                    continue;
//                seriesOf[i] = chart.Series.Count;
//                AddSeries(Columns[i].Name, SeriesChartType.Line, Palette[i % Palette.Length], Columns[i].Secondary);
//            }
//            AddLegend();

//            if (axis == GraphAxis.Time)
//            {
//                terrain.Stepped += OnStep;
//                chart.FindForm().FormClosed += (_, _) => terrain.Stepped -= OnStep;
//            }
//            else
//            {
//                Plot(Collect());
//                chart.Invalidate(); // single invalidate once every point is added
//            }

//            Application.EnableVisualStyles();

//            chart = new Chart();
//            chart.Dock = DockStyle.Fill;
//            chart.ChartAreas.Add(new ChartArea("default"));

//            Form form = new()
//            {
//                Width = 800,
//                Height = 450,
//                Text = title
//            };

//            form.Controls.Add(chart);
//            form.Show();
//        }

//        private void OnStep()
//        {
//            if (!terrain.IsNoon || terrain.TotalDays % step != 0) // always sample the same phase of the day
//                return;

//            Plot(Collect());
//            if (terrain.Day == terrain.YearLength)
//                chart.Invalidate(); // refresh once a year, not every sample
//        }

//        private IEnumerable<int> Range(int? filter, int size)
//        {
//            if (filter.HasValue)
//            {
//                yield return Math.Clamp(filter.Value, 0, size - 1);
//                yield break;
//            }
//            for (int i = 0; i < size; i += step)
//                yield return i;
//        }

//        private List<Bucket> Collect()
//        {
//            bool plants = (metrics & ~(GraphMetric.Altitude | GraphMetric.Climate)) != 0;
//            bool live = axis == GraphAxis.Time; // live weather vs stable yearly climate values
//            Dictionary<int, Bucket> buckets = new();

//            foreach (int lat in Range(axis == GraphAxis.Latitude ? null : latFilter, terrain.Height))
//            {
//                foreach (int lon in Range(axis == GraphAxis.Longitude ? null : lonFilter, terrain.Width))
//                {
//                    Tile tile = terrain.Tile(lat, lon);
//                    if (landOnly && tile.Altitude < 0)
//                        continue;

//                    int key = axis switch { GraphAxis.Latitude => lat, GraphAxis.Longitude => lon, _ => 0 };
//                    if (!buckets.TryGetValue(key, out Bucket b))
//                    {
//                        b = new Bucket
//                        {
//                            X = axis switch
//                            {
//                                GraphAxis.Latitude => tile.CoordDeg[0],
//                                GraphAxis.Longitude => tile.CoordDeg[1],
//                                _ => terrain.TotalDays
//                            }
//                        };
//                        buckets[key] = b;
//                    }

//                    b.Tiles++;
//                    double[] s = b.Sum;
//                    s[0] += tile.Altitude;
//                    s[1] += live ? tile.Temperature : tile.Biotemperature;
//                    s[2] += live ? tile.Precipitation : tile.PrecipitationAnnual;

//                    if (!plants)
//                        continue;

//                    foreach (Plant p in tile.Plants)
//                    {
//                        s[PlantCountColumn]++;
//                        s[4] += p.Health;
//                        s[5] += p.Height;
//                        s[6] += p.LowestLeaves;
//                        s[7] += p.Width;
//                        s[8] += p.Depth;
//                        Genome gn = p.Genes;
//                        s[9] += gn.SunlightAbsorptionEfficiency;
//                        s[10] += gn.TemperatureOptimal;
//                        s[11] += gn.TemperatureRange;
//                        s[12] += gn.WaterOptimal;
//                        s[13] += gn.WaterRange;
//                        s[14] += gn.MaxHealth;
//                        s[15] += gn.ReproductionStages;
//                        s[16] += gn.OffspringMaxAge;
//                        s[17] += gn.ReproductionAge;
//                    }
//                }
//            }

//            return buckets.Values.OrderBy(b => b.X).ToList();
//        }

//        private void Plot(List<Bucket> buckets)
//        {
//            foreach (Bucket b in buckets)
//            {
//                for (int i = 0; i < Columns.Length; i++)
//                {
//                    if (seriesOf[i] < 0)
//                        continue;

//                    double divisor = Columns[i].Div switch
//                    {
//                        Div.Tiles => b.Tiles,
//                        Div.Plants => b.Sum[PlantCountColumn],
//                        _ => 1
//                    };
//                    if (divisor == 0)
//                        continue; // no plants here: skip the point rather than plotting a false 0

//                    AddPoint(seriesOf[i], b.X, b.Sum[i] / divisor);
//                }
//            }
//        }
//#endregion

//        #region Chart
//        public void AddSeries(string name, SeriesChartType type, Color colour, bool secondaryAxis = false)
//        {
//            Series series = new(name)
//            {
//                ChartType = type,
//                Color = colour,
//                ChartArea = "default",
//                MarkerStyle = MarkerStyle.Cross,
//                YAxisType = secondaryAxis ? AxisType.Secondary : AxisType.Primary
//            };
//            chart.Series.Add(series);
//        }

//        public void AddSeries(string name, SeriesChartType type)
//        {
//            AddSeries(name, type, Color.Black);
//            return;
//        }

//        public bool AddPoint(int index, double x, double y, bool invalidate = false)
//        {
//            if (index < 0 || index >= chart.Series.Count)
//                return false;

//            chart.Series[index].Points.AddXY(x, y);

//            if (invalidate)
//                chart.Invalidate();
//            return true;
//        }

//        public bool AddPoint(string name, double x, double y, bool invalidate = false)
//        {
//            int pos = FindSeries(name);
//            if (pos == -1)
//                return false;

//            AddPoint(pos, x, y, invalidate);
//            return true;
//        }

//        public int FindSeries(string name)
//        {
//            for (int i = 0; i < chart.Series.Count; i++)
//            {
//                if (chart.Series[i].Name == name)
//                    return i;
//            }
//            return -1;
//        }

//        public void AddTrend(int pos)
//        {
//            Series series = chart.Series[pos];
//            int n = series.Points.Count;
//            double[] xs = new double[n];
//            double[] ys = new double[n];
//            for (int i = 0; i < n; i++)
//            {
//                xs[i] = series.Points[i].XValue;
//                ys[i] = series.Points[i].YValues[0];
//            }

//            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
//            for (int i = 0; i < n; i++)
//            {
//                sumX += xs[i];
//                sumY += ys[i];
//                sumXY += xs[i] * ys[i];
//                sumX2 += xs[i] * xs[i];
//            }

//            double denominator = n * sumX2 - sumX * sumX;
//            double slope = denominator == 0 ? 0 : (n * sumXY - sumX * sumY) / denominator;
//            double intercept = (sumY - slope * sumX) / n;

//            AddSeries($"{series.Name}_TREND", SeriesChartType.Line, series.Color);
//            int pos2 = chart.Series.Count - 1;
//            chart.Series[pos2].BorderWidth = 2;
//            chart.Series[pos2].MarkerStyle = MarkerStyle.None;
//            for (int i = 0; i < n; i++)
//            {
//                double x = series.Points[i].XValue;
//                AddPoint(pos2, x, intercept + slope * x, i == n - 1); // only invalidate graph once all points plotted
//            }
//        }

//        public void AddTrend(string name)
//        {
//            AddTrend(FindSeries(name));
//        }

//        public void AddLegend()
//        {
//            Legend legend = new()
//            {
//                DockedToChartArea = "default",
//                Name = "Legend"
//            };

//            chart.Legends.Add(legend);

//            foreach (Series series in chart.Series)
//            {
//                series.Legend = "Legend";
//            }
//        }
//        #endregion
//    }
//}