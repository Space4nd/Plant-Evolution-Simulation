using LibNoise.Primitive;
using Microsoft.VisualBasic.Logging;
using System.Windows.Forms.DataVisualization.Charting;

namespace Plant_Evolution_Simulation.Code
{
    public class Terrain
    {
        public event Action<int> GenerationStatus_Event;

        #region Global Variables
        private Tile[,] terrain;
        private double[,,] WeatherTable;
        private Graph g = new();

        public int Width => Height * 2;
        public int Height;
        public int Seed;
        private SimplexPerlin Perlin;

        public int AltitudeRange;
        public double AmplitudePercentageChange;
        public double AxialTilt; // in degrees
        public double CloudHumidityCutOff;
        public int DayOffset;
        public double EarthSunDist; //"measured in units of the semi-major axis a"
        public double FrequencyInitial;
        public double FrequencyPercentageChange;
        public double HumidityBaseline; // baseline humidity regardless of sunlight
        public int HumidityDistanceLimit;   // distance in tiles before humidity reaches 0
        public double PrecipitationMax;  // mm per step at the heaviest cloud
        public double RainHumidityCutOff;
        public int SeaLevel;
        public int SolarConstant; // power per square metre from the sun. ~1360 in space but ~1000 past the atmosphere
        public int TemperatureAvg;
        public int TemperatureRange;
        public int YearLength; // in days

        public bool IsNoon { private set; get; }
        public int TotalDays { private set; get; }
        public int Day => (TotalDays - 1) % YearLength + 1; 
        public int Year => (TotalDays - Day) / YearLength;
        #endregion


        #region Graphing
        public GraphSettings GraphSettings;
        private bool graphReady; // true once Graph() has created the series

        // Order matters: index i here matches GeneNames[i] and GraphBucket.GeneSum[i]
        private static readonly GraphMetric[] GeneMetrics =
        {
            GraphMetric.Gene_SunlightAbsorption, GraphMetric.Gene_TemperatureOptimal,
            GraphMetric.Gene_TemperatureRange,   GraphMetric.Gene_WaterOptimal,
            GraphMetric.Gene_WaterRange,         GraphMetric.Gene_MaxHealth,
            GraphMetric.Gene_ReproductionStages, GraphMetric.Gene_OffspringMaxAge,
            GraphMetric.Gene_ReproductionAge
        };

        private static readonly string[] GeneNames =
        {
            "Sunlight Absorption", "Temperature Optimal", "Temperature Range",
            "Water Optimal", "Water Range", "Max Health",
            "Reproduction Stages", "Offspring Max Age", "Reproduction Age"
        };

        private static readonly Color[] GraphPalette =
        {
            Color.Firebrick, Color.SteelBlue, Color.ForestGreen, Color.DarkOrange, Color.MediumPurple,
            Color.Teal, Color.Goldenrod, Color.DeepPink, Color.SaddleBrown, Color.SlateGray,
            Color.Crimson, Color.DarkCyan, Color.OliveDrab, Color.Indigo, Color.Chocolate, Color.Navy
        };

        /// <summary>
        /// Sets up the graph from GraphSettings. Lat/Lon graphs are plotted immediately (one invalidate).
        /// Time graphs only create the series here; points arrive from Step() via Graph_Sample().
        /// </summary>
        public void Graph()
        {
            GraphSettings s = GraphSettings;
            if (s == null)
                return;

            if (s.Axis == GraphAxis.Time)
                s.Metrics.Remove(GraphMetric.Altitude); // altitude never changes with time
            if (s.Step < 1)
                s.Step = 1;
            if (s.Metrics.Count == 0)
                return;

            CreateGraphSeries(s);

            if (s.Axis == GraphAxis.Time)
            {
                graphReady = true;
                return;
            }

            PlotBuckets(s, CollectSpatial(s), true);
        }

        public void GraphFlush()
        {
            g.Invalidate();
        }

        private static bool NeedsPlants(GraphSettings s)
        {
            return s.Metrics.Any(m => m != GraphMetric.Altitude && m != GraphMetric.Climate);
        }

        private void CreateGraphSeries(GraphSettings s)
        {
            int c = 0;
            void Add(string name, bool secondary = false)
            {
                g.AddSeries(name, SeriesChartType.Line, GraphPalette[c++ % GraphPalette.Length], secondary);
            }

            if (s.Metrics.Contains(GraphMetric.Altitude)) Add("Altitude");
            if (s.Metrics.Contains(GraphMetric.Climate))
            {
                Add("Temperature");
                Add("Rainfall", true); // different units, so secondary Y axis
            }
            if (s.Metrics.Contains(GraphMetric.PlantCount)) Add("Plant Count");
            if (s.Metrics.Contains(GraphMetric.PlantHealth)) Add("Avg Health");
            if (s.Metrics.Contains(GraphMetric.PlantHeight))
            {
                Add("Avg Height");
                Add("Avg Lowest Leaves");
            }
            if (s.Metrics.Contains(GraphMetric.PlantWidth)) Add("Avg Width");
            if (s.Metrics.Contains(GraphMetric.RootDepth)) Add("Avg Root Depth");
            for (int i = 0; i < GeneMetrics.Length; i++)
            {
                if (s.Metrics.Contains(GeneMetrics[i]))
                    Add(GeneNames[i]);
            }

            g.AddLegend(); // after all series exist
        }

        private static IEnumerable<int> GraphRange(int? filter, int size, int step)
        {
            if (filter.HasValue)
            {
                yield return Math.Clamp(filter.Value, 0, size - 1);
                yield break;
            }
            for (int i = 0; i < size; i += step)
                yield return i;
        }

        // Latitude / Longitude axis: one bucket per row / column
        private List<GraphBucket> CollectSpatial(GraphSettings s)
        {
            bool plants = NeedsPlants(s);
            int? latFilter = s.Axis == GraphAxis.Latitude ? null : s.LatFilter;
            int? lonFilter = s.Axis == GraphAxis.Longitude ? null : s.LonFilter;
            Dictionary<int, GraphBucket> buckets = new();

            foreach (int lat in GraphRange(latFilter, Height, s.Step))
            {
                foreach (int lon in GraphRange(lonFilter, Width, s.Step))
                {
                    Tile tile = terrain[lat, lon];
                    if (s.LandOnly && tile.Altitude < 0)
                        continue;

                    int key = s.Axis == GraphAxis.Latitude ? lat : lon;
                    if (!buckets.TryGetValue(key, out GraphBucket b))
                    {
                        b = new GraphBucket { X = s.Axis == GraphAxis.Latitude ? tile.CoordDeg[0] : tile.CoordDeg[1] };
                        buckets[key] = b;
                    }
                    Accumulate(s, b, tile, plants);
                }
            }

            return buckets.Values.OrderBy(b => b.X).ToList();
        }

        // Time axis: called from Step(); one bucket per sampled day
        private void Graph_Sample()
        {
            GraphSettings s = GraphSettings;
            if (!graphReady || s == null || s.Axis != GraphAxis.Time)
                return;

            bool plants = NeedsPlants(s);
            GraphBucket b = new() { X = TotalDays };

            foreach (int lat in GraphRange(s.LatFilter, Height, s.Step))
            {
                foreach (int lon in GraphRange(s.LonFilter, Width, s.Step))
                {
                    Tile tile = terrain[lat, lon];
                    if (s.LandOnly && tile.Altitude < 0)
                        continue;
                    Accumulate(s, b, tile, plants);
                }
            }

            PlotBuckets(s, new[] { b }, false); // no invalidate; GraphFlush() refreshes
        }

        private static void Accumulate(GraphSettings s, GraphBucket b, Tile tile, bool plants)
        {
            b.Tiles++;

            if (s.Metrics.Contains(GraphMetric.Altitude))
                b.AltSum += tile.Altitude;

            if (s.Metrics.Contains(GraphMetric.Climate))
            {
                if (s.Axis == GraphAxis.Time)
                {
                    b.TempSum += tile.Temperature;      // live values, sampled at noon
                    b.RainSum += tile.Precipitation;
                }
                else
                {
                    b.TempSum += tile.Biotemperature;   // stable yearly values
                    b.RainSum += tile.PrecipitationAnnual;
                }
            }

            if (!plants)
                return;

            foreach (Plant plant in tile.Plants)
            {
                b.Plants++;
                b.HealthSum += plant.Health;
                b.HeightSum += plant.Height;
                b.LowestSum += plant.LowestLeaves;
                b.WidthSum += plant.Width;
                b.DepthSum += plant.Depth;

                Genome genes = plant.Genes;
                b.GeneSum[0] += genes.SunlightAbsorptionEfficiency;
                b.GeneSum[1] += genes.TemperatureOptimal;
                b.GeneSum[2] += genes.TemperatureRange;
                b.GeneSum[3] += genes.WaterOptimal;
                b.GeneSum[4] += genes.WaterRange;
                b.GeneSum[5] += genes.MaxHealth;
                b.GeneSum[6] += genes.ReproductionStages;
                b.GeneSum[7] += genes.OffspringMaxAge;
                b.GeneSum[8] += genes.ReproductionAge;
            }
        }

        // Builds every point first, then adds them; only the very last point triggers an invalidate.
        private void PlotBuckets(GraphSettings s, IEnumerable<GraphBucket> buckets, bool invalidate)
        {
            List<(string series, double x, double y)> points = new();

            foreach (GraphBucket b in buckets)
            {
                if (b.Tiles == 0)
                    continue;

                if (s.Metrics.Contains(GraphMetric.Altitude))
                    points.Add(("Altitude", b.X, b.AltSum / b.Tiles));

                if (s.Metrics.Contains(GraphMetric.Climate))
                {
                    points.Add(("Temperature", b.X, b.TempSum / b.Tiles));
                    points.Add(("Rainfall", b.X, b.RainSum / b.Tiles));
                }

                if (s.Metrics.Contains(GraphMetric.PlantCount))
                    points.Add(("Plant Count", b.X, b.Plants)); // total, not an average

                if (b.Plants == 0)
                    continue; // skip plant averages rather than plotting a false 0

                if (s.Metrics.Contains(GraphMetric.PlantHealth))
                    points.Add(("Avg Health", b.X, b.HealthSum / b.Plants));

                if (s.Metrics.Contains(GraphMetric.PlantHeight))
                {
                    points.Add(("Avg Height", b.X, b.HeightSum / b.Plants));
                    points.Add(("Avg Lowest Leaves", b.X, b.LowestSum / b.Plants));
                }

                if (s.Metrics.Contains(GraphMetric.PlantWidth))
                    points.Add(("Avg Width", b.X, b.WidthSum / b.Plants));

                if (s.Metrics.Contains(GraphMetric.RootDepth))
                    points.Add(("Avg Root Depth", b.X, b.DepthSum / b.Plants));

                for (int i = 0; i < GeneMetrics.Length; i++)
                {
                    if (s.Metrics.Contains(GeneMetrics[i]))
                        points.Add((GeneNames[i], b.X, b.GeneSum[i] / b.Plants));
                }
            }

            for (int i = 0; i < points.Count; i++)
            {
                var p = points[i];
                g.AddPoint(p.series, p.x, p.y, invalidate && i == points.Count - 1);
            }

            if (invalidate && points.Count == 0)
                g.Invalidate();
        }
        #endregion

        public Terrain()
        {
        }

        public void Generate()
        {
            GenerationStatus_Event.Invoke(0);
            Perlin = new SimplexPerlin(Seed, LibNoise.NoiseQuality.Standard);
            terrain = new Tile[Height, Width];
            WeatherTable = new double[YearLength, Height, 3]; // Insolation, Day Length, Base Temperature
            Weather_WeatherTable();

            InitArray();
            GenerationStatus_Event.Invoke(1);
            IsNoon = false;
            TotalDays = 0;

            for (int i = 0; i < YearLength * 2; i++)
            {
                switch (Math.Round(i / (double)YearLength, 1))
                {
                    case (0.2):
                        GenerationStatus_Event.Invoke(2);
                        break;
                    case (0.6):
                        GenerationStatus_Event.Invoke(3);
                        break;
                    case (0.9):
                        GenerationStatus_Event.Invoke(4);
                        break;
                    default:
                        break;
                }
                Step();
            }// simulate one full year to decide biomes
            GenerationStatus_Event.Invoke(5);
        }

        public Tile Tile(int lat, int lon)
        {
            return terrain[lat, lon];
        }

        private double GetNoise(Tile tile, int octaves, double xOffset, double yOffset, double zOffset)
        {
            double height = 0;
            double amplitude = 1;
            double frequency = FrequencyInitial;
            double x = tile.Position[0] + xOffset * 2;
            double y = tile.Position[1] + yOffset * 2; // the offset has to be x2 since the diameter is 2
            double z = tile.Position[2] + zOffset * 2;

            for (int i = 0; i < octaves; i++)
            {
                double noise = Perlin.GetValue((float)(x * frequency), (float)(y * frequency), (float)(z * frequency));
                height += noise * amplitude;

                amplitude *= AmplitudePercentageChange;   // reduces amplitude each octave
                frequency *= FrequencyPercentageChange;    // increases frequency each octave
            }

            return height;
        }

        private void InitArray()
        {
            double maxAltitude = 0;
            double minAltitude = 0;
            for (int lat = 0; lat < Height; lat++)
            {
                for (int lon = 0; lon < Width; lon++)
                {
                    terrain[lat, lon] = new Tile((0.5 - (double)lat / Height) * 180, ((double)lon / Width - 0.5) * 360, 2000, Math.PI / Height);

                    double altitude = GetNoise(terrain[lat, lon], 8, 0, 0, 0);
                    maxAltitude = Math.Max(maxAltitude, altitude);
                    minAltitude = Math.Min(minAltitude, altitude);
                }
            }// Initialise Tiles and find Min / Max Noise

            for (int lat = 0; lat < Height; lat++) // Set Altitude 
            {
                for (int lon = 0; lon < Width; lon++)
                {
                    Tile tile = terrain[lat, lon];
                    int altitude = (int)Math.Round(AltitudeRange * (GetNoise(tile, 8, 0, 0, 0) - minAltitude) / (maxAltitude - minAltitude) - SeaLevel); // normalise to approximate earth altitudes.if (tile.Altitude < 0)
                    tile.Altitude = altitude;
                    if (altitude < 0)
                    {
                        tile.Albedo = 0.5;
                        tile.DistanceToWater = 0;
                        tile.WaterPotential = 1;       // open water
                    }
                }
            }// Set Altitude and Stats for Oceans

            for (int lat = 0; lat < Height; lat++) 
            {
                for (int lon = 0; lon < Width; lon++)
                {
                    Tile tile = terrain[lat, lon];
                    if (tile.Altitude < 0)
                        continue;

                    int distance = CheckVerticalTiles(lat, lon, 1, HumidityDistanceLimit);
                    distance = Math.Min(distance, CheckVerticalTiles(lat, lon, -1, HumidityDistanceLimit));
                    distance = Math.Min(distance, CheckHorizontalTiles(lat, lon, 1, HumidityDistanceLimit));
                    distance = Math.Min(distance, CheckHorizontalTiles(lat, lon, -1, HumidityDistanceLimit));

                    tile.DistanceToWater = distance;
                    terrain[lat, lon].WaterPotential = Math.Pow(2, Math.Pow(HumidityDistanceLimit - distance, 2) / Math.Pow(HumidityDistanceLimit, 2)) - 1;
                }
            }// Water Potential
        }

        private int CheckVerticalTiles(int lat, int lon, int direction, int limit)
        {
            int distance = 1;
            int latitude = lat;
            int longitude = lon;
            while (distance < limit)
            {
                latitude += direction;
                if (latitude >= Height)
                {
                    latitude = Height + distance - limit; // resets to opposite longitude from the end latitude down
                    longitude = (lon + Width / 2) % Width;
                }
                if (latitude < 0)
                {
                    latitude = limit - distance; // resets to opposite longitude from the end latitude up
                    longitude = (lon + Width / 2) % Width;
                }

                Tile tile = terrain[latitude, longitude];

                if (tile.DistanceToWater != -1) // check if tile has known distance
                {
                    distance += tile.DistanceToWater;
                    break;
                }
                distance++;
            }
            return distance;
        }

        private int CheckHorizontalTiles(int lat, int lon, int direction, int limit)
        {
            int distance = 1;
            int latitude = lat;
            int longitude = lon;
            while (distance < limit)
            {
                longitude = (longitude + direction + Width) % Width; // increments longitude without going out of bounds

                Tile tile = terrain[latitude, longitude];

                if (tile.DistanceToWater != -1) // check if known tile has known distance
                {
                    distance += tile.DistanceToWater;
                    break;
                }
                distance++;
            }
            return distance;
        }

        private void Weather_WeatherTable()
        {
            for (int day = 0; day < YearLength; day++)
            {
                double declination = (Math.PI * AxialTilt / 180) * Math.Sin(2 * Math.PI / YearLength * (day - DayOffset));

                for (int latitude = 0; latitude < Height; latitude++)
                {
                    double lat = (0.5 - (double)latitude / Height) * Math.PI; // normalises latitude to between pi/2 and /pi/2
                    double fraction = Math.Max(Math.Cos(lat - declination), 0);
                    WeatherTable[day, latitude, 0] = SolarConstant * fraction / Math.Pow(EarthSunDist, 2);

                    double x = -Math.Tan(lat) * Math.Tan(declination);
                    double dayLength;
                    if (x >= 1)
                        dayLength = 0;      // Polar night
                    else if (x <= -1)
                        dayLength = 24;     // Polar day
                    else
                        dayLength = (24.0 / Math.PI) * Math.Acos(x);
                    WeatherTable[day, latitude, 1] = dayLength;
                    WeatherTable[day, latitude, 2] = Math.Max(-73, TemperatureAvg - TemperatureRange * (Math.Pow(Math.Sin(lat), 2) - 2 * Math.Sin(lat) * Math.Sin(declination))); // baseline temperature
                }
            }   
        }

        public void Weather_Update()
        {
            for (int latitude = 0; latitude < Height; latitude++)
            {
                for (int longitude = 0; longitude < Width; longitude++)
                {
                    Tile tile = terrain[latitude, longitude];
                    #region Sunlight
                    int daylightHours = (int)Convert.ToInt16(WeatherTable[Day - 1, latitude, 1]);
                    double sun = IsNoon ? (1 - 0.4 * terrain[latitude, longitude].CloudCoverage * daylightHours / 24) * WeatherTable[Day - 1, latitude, 0] : 0;
                    tile.Sunlight = sun * (1 - terrain[latitude, longitude].Albedo);
                    tile.DaylightHours = daylightHours;

                    double sunlightFactor = Math.Pow(2, sun * sun / 1852321) - 1; // "magic number" so that higher solar consts increase humidity more than earth
                    #endregion

                    #region TEMPERATURE
                    double temperature = WeatherTable[Day - 1, latitude, 2] + 10 * GetNoise(tile, 2, 1, 0, TotalDays / 2.0) - 0.0065 * Math.Max(tile.Altitude, 0);
                    if (IsNoon)
                        temperature += 0.025 * tile.Sunlight;
                    else
                        temperature -= (1 - tile.CloudCoverage);
                    tile.Temperature = 0.7 * temperature;
                    // Biotemperature
                    if (IsNoon)
                    {
                        terrain[latitude, longitude].BiotemperatureNoon = temperature;
                    }
                    else
                    {
                        double dailyMean = (terrain[latitude, longitude].BiotemperatureNoon + temperature) / 2;

                        if (dailyMean < 0)
                            dailyMean = 0;
                        else if (dailyMean > 30)
                            dailyMean = 30;

                        terrain[latitude, longitude].BiotemperatureSum += dailyMean;

                        if (Day == YearLength)
                        {
                            terrain[latitude, longitude].Biotemperature = terrain[latitude, longitude].BiotemperatureSum / YearLength;
                            terrain[latitude, longitude].BiotemperatureSum = 0;
                        }
                    }
                    #endregion

                    double noise = GetNoise(tile, 3, 2, 0, TotalDays * 0.5);
                    double humidity = (tile.WaterPotential * (HumidityBaseline + (1 - HumidityBaseline) * sunlightFactor) + 0.5 * noise) / 2;
                    tile.Humidity = humidity;

                    #region CLOUDS and RAIN
                    tile.CloudCoverage = humidity > CloudHumidityCutOff ? Math.Clamp((humidity - CloudHumidityCutOff) * (GetNoise(tile, 5, 3, 0, TotalDays * 0.5) / 4 + 0.5) / (1 - CloudHumidityCutOff), 0, 1) : 0;

                    tile.Precipitation = PrecipitationMax * (humidity > RainHumidityCutOff ? Math.Clamp((humidity - RainHumidityCutOff) * (GetNoise(tile, 5, 4, 0, TotalDays * 0.5) / 4 + 0.5) / (1 - RainHumidityCutOff), 0, 1) : 0);
                    // Annual Precipitation
                    if (IsNoon)
                    {
                        tile.PrecipitationSum += tile.Precipitation;

                        if (Day == YearLength)               // last night step of the year
                        {
                            tile.PrecipitationAnnual = tile.PrecipitationSum;
                            tile.PrecipitationSum = 0;
                        }
                    }
                    #endregion  
                }
            }
        }

        #region Images
        public Bitmap Image_Basic()
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);
            int minAltitude = 0 - SeaLevel;
            int maxAltitude = 19700 - SeaLevel;
            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    double value = terrain[latitude, longitude].Altitude;
                    Color colour;
                    if (terrain[latitude, longitude].Temperature < -10 && value > 0)
                        colour = Color.FromArgb(255, 255, 255);
                    else if (terrain[latitude, longitude].Temperature < -10 && value <= 0)
                        colour = Color.FromArgb(96, 96, 255);
                    else if (value < 0)
                        colour = Color.FromArgb(0, 0, (int)Math.Round((1 - 0.5 * value / minAltitude) * 250));
                    else
                        colour = Color.FromArgb((int)Math.Round(value / maxAltitude * 250), 180, (int)Math.Round(value / maxAltitude * 100));

                    for (int i = longitude * 3; i < (longitude + 1) * 3; i++)
                    {
                        for (int j = latitude * 3; j < (latitude + 1) * 3; j++)
                        {
                            bitmap.SetPixel(i, j, colour);
                        }
                    }
                }
            }
            return bitmap;
        }

        public Bitmap Image_Altitude(bool includeOceans)
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);
            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    double hue;
                    double lum = 0.6;
                    if (includeOceans)
                    {
                        hue = 240 * (terrain[latitude, longitude].Altitude + SeaLevel) / 19700.0;
                    }
                    else
                    {
                        hue = 240 * Math.Max(terrain[latitude, longitude].Altitude, 0) / (19700.0 - SeaLevel);
                        lum = (terrain[latitude, longitude].Altitude > 0) ? lum : 0;
                    }
                    int[] RGB = HSLtoRGB(hue, 0.8, lum);
                    Color colour = Color.FromArgb(RGB[0], RGB[1], RGB[2]);

                    for (int i = longitude * 3; i < (longitude + 1) * 3; i++)
                    {
                        for (int j = latitude * 3; j < (latitude + 1) * 3; j++)
                        {
                            bitmap.SetPixel(i, j, colour);
                        }
                    }
                }
            }
            return bitmap;
        }

        public Bitmap Image_Temperature(bool includeOceans)
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);
            double maxTemp = 0;
            double minTemp = 0;

            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    double temp = terrain[latitude, longitude].Temperature;
                    Color colour;
                    if (!includeOceans && terrain[latitude, longitude].Altitude < 0)
                        colour = Color.FromArgb(0, 0, 0);
                    else
                    {
                        int hue;
                        if (temp > 60)
                            hue = 0;
                        else if (temp < -30)
                            hue = 240;
                        else
                            hue = 120 - (int)Math.Round((temp-15) * 2);
                        int[] RGB = HSLtoRGB(hue, 1, 0.63);
                        colour = Color.FromArgb(RGB[0], RGB[1], RGB[2]);
                    }

                    for (int i = longitude * 3; i < (longitude + 1) * 3; i++)
                    {
                        for (int j = latitude * 3; j < (latitude + 1) * 3; j++)
                        {
                            bitmap.SetPixel(i, j, colour);
                        }
                    }
                }
            }
            return bitmap;
        }

        public Bitmap Image_Cloud()
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);

            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    Tile tile = terrain[latitude, longitude];
                    double sat = Math.Abs(tile.Precipitation / PrecipitationMax);
                    double lum = 1 - Math.Clamp(tile.CloudCoverage, 0, 1) / 0.75;

                    int[] RGB = HSLtoRGB(240, sat, lum);
                    Color colour = Color.FromArgb(RGB[0], RGB[1], RGB[2]);

                    for (int i = longitude * 3; i < (longitude + 1) * 3; i++)
                    {
                        for (int j = latitude * 3; j < (latitude + 1) * 3; j++)
                        {
                            bitmap.SetPixel(i, j, colour);
                        }
                    }
                }
            }
            return bitmap;
        }

        public Bitmap Image_Biome()
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);

            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    Color colour = terrain[latitude, longitude].Biome.Colour;

                    for (int i = longitude * 3; i < (longitude + 1) * 3; i++)
                    {
                        for (int j = latitude * 3; j < (latitude + 1) * 3; j++)
                        {
                            bitmap.SetPixel(i, j, colour);
                        }
                    }
                }
            }
            return bitmap;
        }

        private Biome CompareBiome(int Altitude, double Biotemperature, double PrecipitationAnnual)
        {
            if (Altitude < 0) // ocean
                return MainForm.Biomes[MainForm.Biomes.Length - 1];

            if (Biotemperature < 1.5) // cold desert
                return MainForm.Biomes[0];

            for (int attempt = 0; attempt < 10; attempt++)
            {
                for (int k = 1; k < MainForm.Biomes.Length - 1; k++)
                {
                    Biome b = MainForm.Biomes[k];
                    if (Biotemperature >= b.biotemperatureMin && Biotemperature < b.biotemperatureMax && PrecipitationAnnual >= b.annualPrecipitationMin * YearLength / 365 && PrecipitationAnnual < b.annualPrecipitationMax * YearLength / 365)
                    {
                        return MainForm.Biomes[k];
                    }
                }

                PrecipitationAnnual = Math.Round(PrecipitationAnnual / 2.0, 2);
                Biotemperature = Math.Round(Biotemperature * 2.0, 2);
            }
            return new Biome("null", 255, 0, 0);
        }

        private int[] HSLtoRGB(double H, double S, double L)
        {
            double C = (1 - Math.Abs(2 * L - 1)) * S;
            double X = C * (1 - Math.Abs((H / 60) % 2 - 1));
            double m = L - (C / 2);

            double R;
            double G;
            double B;
            if (H < 120)
            {
                R = X;
                G = C;
                B = 0;
                if (H < 60)
                {
                    R = C;
                    G = X;
                }
            }
            else if (H < 240)
            {
                R = 0;
                G = X;
                B = C;
                if (H < 180)
                {
                    G = C;
                    B = X;
                }
            }
            else
            {
                R = C;
                G = 0;
                B = X;
                if (H < 300)
                {
                    R = X;
                    B = C;
                }
            }
            return [(int)Math.Round((R+m)*255), (int)Math.Round((G+m) * 255), (int)Math.Round((B+m) * 255)];
        }

        public void Graph()
        {
            //g.AddSeries("AltitudeSeries", SeriesChartType.Point, Color.Firebrick);
            //for (int i = 0; i < Height; i++)
            //{
            //    Tile tile = Tile(i, 0);
            //    g.AddPoint("AltitudeSeries", tile.CoordDeg[0], tile.Altitude, i == Height - 1);
            //}
        }
        #endregion

        public void Step()
        {
            if (!IsNoon)
                TotalDays++;
            IsNoon = IsNoon ^ true; // xor operation

            Weather_Update();

            for (int latitude = 0; latitude < Height; latitude++)
            {
                for (int longitude = 0; longitude < Width; longitude++)
                {
                    Tile tile = terrain[latitude, longitude];
                    if (TotalDays == YearLength && !IsNoon)
                        tile.Biome = CompareBiome(tile.Altitude, tile.Biotemperature, tile.PrecipitationAnnual);
                    tile.Update(Day % YearLength / 12 == 0); // update foliage 12 times a year
                }
            }
        }   
    }
}