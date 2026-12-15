using LibNoise.Primitive;
using System.Diagnostics;
using Plant_Evolution_Simulation.Code.Disasters;

namespace Plant_Evolution_Simulation.Code
{
    public class Terrain
    {

        public event Action<int> GenerationStatus_Event;

        #region Global Variables
        private SimplexPerlin Perlin;
        public DirectoryInfo Directory;

        public Tile[,] terrain;
        private double[,,] WeatherTable;
        public List<Graph> Graphs = new();
        public List<Disaster> DisasterQueue = new();
        public List<Disaster> ActiveDisasters = new();

        public int Width => Height * 2;
        public int Height;
        public int Seed;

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

        public int TotalDays { private set; get; }
        public int Day => (TotalDays - 1) % YearLength + 1; 
        public int Year => (TotalDays - Day) / YearLength;
        #endregion

        public Terrain(DirectoryInfo directory)
        {
            Directory = directory;
        }

        public Tile Tile(int lat, int lon)
        {
            return terrain[lat, lon];
        }

        public void FillWithPlants()
        {
            for (int row = 0; row < Height; row++)
            {
                for (int col = 0; col < Width; col++)
                {
                    if (terrain[row, col].Altitude > 0)
                        terrain[row, col].Germinate(new Plant(Genome.Load(new DirectoryInfo("..\\..\\..\\Assets\\DefaultGenes.txt"))));
                }
            }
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

        #region Initialisation
        public void Generate(bool seed = true, bool save = true)
        {
            GenerationStatus_Event?.Invoke(0);
            Perlin = new SimplexPerlin(Seed, LibNoise.NoiseQuality.Standard);
            terrain = new Tile[Height, Width];
            WeatherTable = new double[YearLength, Height, 3]; // Insolation, Day Length, Base Temperature
            WeatherTableCreation();

            InitArray();
            GenerationStatus_Event?.Invoke(1);
            TotalDays = 0;
                
            for (int i = 0; i < YearLength; i++)
            {
                switch (Math.Round(i / (double)YearLength, 1))
                {
                    case (0.2):
                        GenerationStatus_Event?.Invoke(2);
                        break;
                    case (0.6):
                        GenerationStatus_Event?.Invoke(3);
                        break;
                    case (0.9):
                        GenerationStatus_Event?.Invoke(4);
                        break;
                    default:
                        break;
                }
                Step(false);
            }// simulate one full year to decide biomes
            for (int row = 0; row < Height; row++)
            {
                for (int col = 0; col < Width; col++)
                {
                    Tile tile = terrain[row, col];
                    tile.Biome = CompareBiome(tile.Altitude, tile.Biotemperature, tile.PrecipitationAnnual);
                }
            }

            if (seed)
                FillWithPlants();

            TotalDays = 0;
            if (save)
                SaveTerrain();
            GenerationStatus_Event?.Invoke(5);
        }

        private void InitArray()
        {
            double maxAltitude = 0;
            double minAltitude = 0;
            for (int row = 0; row < Height; row++) // Initialise Tiles and find Min / Max Noise
            {
                for (int col = 0; col < Width; col++)
                {
                    terrain[row, col] = new Tile((0.5 - (double)row / Height) * 180, ((double)col / Width - 0.5) * 360, Math.PI / Height);

                    double altitude = GetNoise(terrain[row, col], 8, 0, 0, 0);
                    maxAltitude = Math.Max(maxAltitude, altitude);
                    minAltitude = Math.Min(minAltitude, altitude);
                }
            }

            for (int lat = 0; lat < Height; lat++) // Set Altitude 
            {
                for (int lon = 0; lon < Width; lon++)
                {
                    Tile tile = terrain[lat, lon];
                    int altitude = (int)Math.Round(AltitudeRange * (GetNoise(tile, 8, 0, 0, 0) - minAltitude) / (maxAltitude - minAltitude) - SeaLevel);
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

        private void WeatherTableCreation()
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
        #endregion

        public void Update()
        {
            for (int latitude = 0; latitude < Height; latitude++)
            {
                for (int longitude = 0; longitude < Width; longitude++)
                {
                    Tile tile = terrain[latitude, longitude];
                    #region Sunlight
                    int daylightHours = (int)Convert.ToInt16(WeatherTable[Day - 1, latitude, 1]);
                    double sun = (1 - 0.4 * terrain[latitude, longitude].CloudCoverage * daylightHours / 24) * WeatherTable[Day - 1, latitude, 0];
                    tile.Sunlight = sun * (1 - terrain[latitude, longitude].Albedo);
                    tile.DaylightHours = daylightHours;

                    double sunlightFactor = Math.Pow(2, sun * sun / 1852321) - 1; // "magic number" so that higher solar consts increase humidity more than earth
                    #endregion

                    #region TEMPERATURE
                    double temperature = WeatherTable[Day - 1, latitude, 2] + 10 * GetNoise(tile, 2, 1, 0, TotalDays / 2.0) - 0.0065 * Math.Max(tile.Altitude, 0);
                    temperature += 0.025 * tile.Sunlight - (1 - tile.CloudCoverage);
                    tile.Temperature = 0.7 * temperature;
                    // Biotemperature
                    if (temperature < 0)
                        temperature = 0;
                    else if (temperature > 30)
                        temperature = 30;

                    terrain[latitude, longitude].BiotemperatureSum += temperature;

                    if (Day == YearLength)
                    {
                        terrain[latitude, longitude].Biotemperature = terrain[latitude, longitude].BiotemperatureSum / YearLength;
                        terrain[latitude, longitude].BiotemperatureSum = 0;
                    }
                    #endregion

                    double noise = GetNoise(tile, 5, 2, 0, TotalDays * 0.5);
                    double humidity = (tile.WaterPotential * (HumidityBaseline + (1 - HumidityBaseline) * sunlightFactor) + 0.5 * noise) / 2;
                    tile.Humidity = humidity;

                    #region CLOUDS and RAIN
                    tile.CloudCoverage = humidity > CloudHumidityCutOff ? Math.Clamp((humidity - CloudHumidityCutOff) / (1 - CloudHumidityCutOff), 0, 1) : 0;

                    tile.Precipitation = humidity > RainHumidityCutOff ? PrecipitationMax * Math.Clamp((humidity - RainHumidityCutOff) / (1.5 - RainHumidityCutOff), 0, 1) : 0;
                    // Annual Precipitation
                    tile.PrecipitationSum += tile.Precipitation;

                    if (Day == YearLength)               // last night step of the year
                    {
                        tile.PrecipitationAnnual = tile.PrecipitationSum;
                        tile.PrecipitationSum = 0;
                    }
                    #endregion  
                }
            }
        }

        #region Images
        public void Image_Altitude()
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);
            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    double hue;
                    double lum;
                    double altitude = terrain[latitude, longitude].Altitude;
                    if (altitude > 0)
                    {
                        hue = 360 * altitude / (AltitudeRange - SeaLevel);
                        lum = 0.6 + 0.4 * altitude / (AltitudeRange - SeaLevel);
                    }
                    else
                    {   
                        hue = 360 * (- altitude / SeaLevel);
                        lum = 0.4 * (1 - altitude / SeaLevel);
                    }

                    int[] RGB = HSLtoRGB(hue, 1, lum);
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
            FileInfo path = new(Path.Combine(Directory.FullName, $"Altitude_{Year.ToString("D3")}-{Day.ToString("D3")}.bmp"));
            if (!File.Exists(path.FullName))
                bitmap.Save(path.FullName);
            Process.Start(new ProcessStartInfo(path.FullName) { UseShellExecute = true });
        }

        public void Image_Biome()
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
            FileInfo path = new(Path.Combine(Directory.FullName, $"Biome_{Year.ToString("D3")}-{Day.ToString("D3")}.bmp"));
            if (!File.Exists(path.FullName))
                bitmap.Save(path.FullName);
            Process.Start(new ProcessStartInfo(path.FullName) { UseShellExecute = true });
        }

        public void Image_Cloud()
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);

            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    Tile tile = terrain[latitude, longitude];
                    double sat = Math.Abs(tile.Precipitation / PrecipitationMax);
                    double lum = 1 - Math.Clamp(tile.CloudCoverage, 0, 1) * 0.75;

                    int[] RGB = HSLtoRGB(240 - (int)Math.Round(240 * Math.Max(1 - tile.DistanceToEpicentre, 0)), sat, lum);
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
            FileInfo path = new(Path.Combine(Directory.FullName, $"Cloud_{Year.ToString("D3")}-{Day.ToString("D3")}.bmp"));
            if (!File.Exists(path.FullName))
                bitmap.Save(path.FullName);
            Process.Start(new ProcessStartInfo(path.FullName) { UseShellExecute = true });
        }

        public void Image_PlantCount()
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);
            int max = 0;
            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    max = Math.Max(max, terrain[latitude, longitude].Plants.Count);
                }
            }
            if (max == 0)
            {
                MessageBox.Show("No plants on planet");
                return;
            }
            MessageBox.Show($"Maximum Plant Count: {max}");
            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    int[] RGB = HSLtoRGB(0, 0, terrain[latitude, longitude].Plants.Count / (double)max);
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
            FileInfo path = new(Path.Combine(Directory.FullName, $"PlantCount_{Year.ToString("D3")}-{Day.ToString("D3")}.bmp"));
            if (!File.Exists(path.FullName))
                bitmap.Save(path.FullName);
            Process.Start(new ProcessStartInfo(path.FullName) { UseShellExecute = true });
        }

        public void Image_Sunlight()
        {
            var bitmap = new Bitmap(Width * 3, Height * 3);

            for (int longitude = 0; longitude < Width; longitude++)
            {
                for (int latitude = 0; latitude < Height; latitude++)
                {
                    Tile tile = terrain[latitude, longitude];
                    int[] RGB = HSLtoRGB(0, 0, Math.Abs(tile.Sunlight / SolarConstant));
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
            FileInfo path = new(Path.Combine(Directory.FullName, $"Sunlight_{Year.ToString("D3")}-{Day.ToString("D3")}.bmp"));
            if (!File.Exists(path.FullName))
                bitmap.Save(path.FullName);
            Process.Start(new ProcessStartInfo(path.FullName) { UseShellExecute = true });
        }

        public void Image_Temperature(bool includeOceans)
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
                            hue = 120 - (int)Math.Round((temp - 15) * 2);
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
            FileInfo path = new(Path.Combine(Directory.FullName, $"Temperature_{Year.ToString("D3")}-{Day.ToString("D3")}.bmp"));
            if (!File.Exists(path.FullName))
                bitmap.Save(path.FullName);
            Process.Start(new ProcessStartInfo(path.FullName) { UseShellExecute = true });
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
        #endregion

        public void Step(bool disaster = true)
        {
            TotalDays++;

            Update();
            Random rand = new Random();
            if (disaster)
            {
                if (rand.Next(3) == 1)
                {
                    Disaster d;
                    switch(rand.Next(7))
                    {
                        case 0:
                            d = new ColdWave(); break;
                        case 1:
                            d = new Drought(); break;
                        case 2:
                            d = new FireStorm(); break;
                        case 3:
                            d = new Flood(); break;
                        case 4:
                            d = new HeatWave(); break;
                        case 5:
                            d = new SnowStorm(); break;
                        case 6:
                            d = new ThunderStorm(); break;
                        default:
                            throw new InvalidOperationException("Unsupported disaster type.");
                    }
                    if (d.strength > 0.1)
                        DisasterQueue.Add(d);
                }
                if (ActiveDisasters.Count != 0)
                {
                    List<Disaster> depleted = new();
                    foreach (Disaster d in ActiveDisasters.Array())
                    {
                        d.Trigger(this);
                        if (d.duration <= 0)
                            depleted.Add(d);
                    }
                    foreach (Disaster d in depleted.Array())
                    {
                        ActiveDisasters.Remove(d);
                    }
                }
                if (DisasterQueue.Count > 0 && rand.Next(5) == 1)
                {
                    Disaster d = DisasterQueue.Remove(0);
                    ActiveDisasters.Add(d);
                    d.Activate(ref terrain);
                    //MessageBox.Show($"Name: {d.name} \nPosition: {d.x}, {d.y}, {d.z} \nSize: {d.size} \nStrength: {d.strength} \nDuration: {d.duration}", "A NEW DISASTER HAS OCCURRED");
                }
            }

            for (int latitude = 0; latitude < Height; latitude++) // update tiles
            {
                for (int longitude = 0; longitude < Width; longitude++)
                {
                    Tile tile = terrain[latitude, longitude];
                    tile.Update(Day % (YearLength / 10) == 0); // update foliage 10 times a year
                }
            }

            for (int i = 0; i < Graphs.Count; i++)
                Graphs.Item(i).Update();
        }   

        public void Save()
        {
            SaveTerrain();
            using (StreamWriter sw = new StreamWriter(Path.Combine(Directory.FullName, "Plants.txt"), false))
            {
                for (int i = 0; i < Height; i++)
                {
                    for (int j = 0; j < Width; j++)
                    {
                        foreach (Plant p in terrain[i, j].Plants.Array())
                        {
                            sw.WriteLine($"{i},{j},{p.ToCsv()}");
                            sw.WriteLine(p.Genes.ToCsv());
                        }
                    }
                }
            }
            DirectoryInfo subDirectory = Directory.CreateSubdirectory("Graphs");
            foreach (Graph g in Graphs.Array())
            {
                g.Save(subDirectory.CreateSubdirectory(g.Name));
            }
        }

        public void SaveTerrain()
        {
            if (!Directory.Exists)
                Directory.Create();
            using (StreamWriter sw = new StreamWriter(Path.Combine(Directory.FullName, "Terrain.txt"), false))
            {
                sw.WriteLine(Height);
                sw.WriteLine(Seed);
                sw.WriteLine(AltitudeRange);
                sw.WriteLine(AmplitudePercentageChange);
                sw.WriteLine(AxialTilt);
                sw.WriteLine(CloudHumidityCutOff);
                sw.WriteLine(DayOffset);
                sw.WriteLine(EarthSunDist);
                sw.WriteLine(FrequencyInitial);
                sw.WriteLine(FrequencyPercentageChange);
                sw.WriteLine(HumidityBaseline);
                sw.WriteLine(HumidityDistanceLimit);
                sw.WriteLine(PrecipitationMax);
                sw.WriteLine(RainHumidityCutOff);
                sw.WriteLine(SeaLevel);
                sw.WriteLine(SolarConstant);
                sw.WriteLine(TemperatureAvg);
                sw.WriteLine(TemperatureRange);
                sw.WriteLine(YearLength);
                sw.WriteLine(TotalDays);
            }
        }

        public void Load()
        {
            int totalDays;
            using (StreamReader sr = new StreamReader(Path.Combine(Directory.FullName, "Terrain.txt")))
            {
                Height = Convert.ToInt16(sr.ReadLine());
                Seed = Convert.ToInt16(sr.ReadLine());
                AltitudeRange = Convert.ToInt16(sr.ReadLine());
                AmplitudePercentageChange = Convert.ToDouble(sr.ReadLine());
                AxialTilt = Convert.ToDouble(sr.ReadLine());
                CloudHumidityCutOff = Convert.ToDouble(sr.ReadLine());
                DayOffset = Convert.ToInt16(sr.ReadLine());
                EarthSunDist = Convert.ToDouble(sr.ReadLine());
                FrequencyInitial = Convert.ToDouble(sr.ReadLine());
                FrequencyPercentageChange = Convert.ToDouble(sr.ReadLine());
                HumidityBaseline = Convert.ToDouble(sr.ReadLine());
                HumidityDistanceLimit = Convert.ToInt16(sr.ReadLine());
                PrecipitationMax = Convert.ToDouble(sr.ReadLine());
                RainHumidityCutOff = Convert.ToDouble(sr.ReadLine());
                SeaLevel = Convert.ToInt16(sr.ReadLine());
                SolarConstant = Convert.ToInt16(sr.ReadLine());
                TemperatureAvg = Convert.ToInt16(sr.ReadLine());
                TemperatureRange = Convert.ToInt16(sr.ReadLine());
                YearLength = Convert.ToInt16(sr.ReadLine());
                totalDays = Convert.ToInt16(sr.ReadLine());
            }
            Generate(false, false);
            TotalDays = totalDays;

            string path = Path.Combine(Directory.FullName, "Plants.txt");
            if (!File.Exists(Path.Combine(path)))
                return;

            string[] lines = File.ReadAllLines(path);
            for (int n = 0; n < lines.Length - 1; n += 2)
            {
                string[] line = lines[n].Split(',', 3); // row, col, rest of plant data
                Plant plant = Plant.FromCsv(line[2], lines[n + 1]);
                terrain[Convert.ToInt16(line[0]), Convert.ToInt16(line[1])].AddPlant(plant);
            }
            foreach (DirectoryInfo directory in (new DirectoryInfo(Path.Combine(Directory.FullName, "Graphs"))).GetDirectories())
            {
                Graphs.Add(Graph.Load(this, directory));
            }
        }
    }
}