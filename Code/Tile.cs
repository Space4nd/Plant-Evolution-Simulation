namespace Plant_Evolution_Simulation.Code
{
    public class Tile
    {
        public double[] CoordDeg = new double[2];
        public double[] CoodRad = new double[2];
        public double[] Position = new double[3];
        public double Area;
        public DirectoryInfo Directory;

        public List<Plant> Plants = new();
        public double[] FoliageDensity = new double[80]; // percent sunlight that reaches each layer
        public double[] GroundWater = new double[80];

        public double AirDensity { private set; get; }
        public int Altitude; // above sea level
        public double Albedo; // "reflectiveness" of the surface
        public Biome Biome;
        public double BiotemperatureNoon; // temporarily store temperature at noon
        public double BiotemperatureSum; // Stores the sum of Biotemperatures
        public double Biotemperature;
        public double CloudCoverage;
        public int DaylightHours;
        public int DistanceToWater;
        public double Humidity; // relative humidity
        public double Precipitation;
        public double PrecipitationAnnual; // Same as sum but only updates once a year
        public double PrecipitationSum; // Updates every day
        public double Sunlight;
        public double Temperature;
        public double WaterPotential;

        public Tile(DirectoryInfo directory, double latitude, double longitude, int earthRadius, double deltaLatitude)
        {
            Directory = directory;
            CoordDeg[0] = latitude;
            CoordDeg[1] = longitude;
            CoodRad[0] = latitude * Math.PI / 180;
            CoodRad[1] = longitude * Math.PI / 180;
            double z = (latitude / 90);
            Position[0] = Math.Sqrt(1 - (z * z)) * Math.Cos(CoodRad[1]);
            Position[1] = Math.Sqrt(1 - (z * z)) * Math.Sin(CoodRad[1]);
            Position[2] = z;
            Area = earthRadius * earthRadius * deltaLatitude * Math.Abs(Math.Sin(2 * deltaLatitude) - Math.Sin(deltaLatitude));

            AirDensity = Math.Max(1 - 0.0001 * Math.Max(Altitude, 0), 0);

            Albedo = 0;
            CloudCoverage = 0;
            DistanceToWater = -1;
        }

        public void Update(bool updateFoliage)
        {
            if (updateFoliage)
            {
                Array.Fill(FoliageDensity, 0);
                for (int i = 0; i < Plants.Count; i++)
                {
                    Plant p = Plants.Item(i);
                    FoliageDensity[(int)Math.Round((p.Height + p.LowestLeaves) / 2)] += p.Width * p.Width / Area;
                }
                double total = 1;
                for (int i = FoliageDensity.Length - 1; i >= 0; i--)
                {
                    double cover = FoliageDensity[i];
                    FoliageDensity[i] = total;
                    total -= cover;
                }
            }

            for (int i = 0; i < Plants.Count; i++)
            {
                Plant p = Plants.Item(i);
                double gap = p.Height - p.LowestLeaves;
                double sun = Sunlight * FoliageDensity[(int)Math.Round((p.Height + p.LowestLeaves) / 2)] * DaylightHours    ;
                sun *= 2 * p.Width * Math.Sqrt(2 * gap * gap + p.Width * p.Width); // power * filtered * leaf area = energy absorbed
                double rain = Math.Round(Precipitation * p.Width * p.Width / Area, 3);
                p.Update(sun, Temperature, rain, Humidity, AirDensity);
            }
        }

        public void Germinate(Plant plant)
        {

        }

        public void Save(Terrain terrainInstance, string directory, int height)
        {
            StreamWriter writer = new StreamWriter(directory);
            string tileDirectory = directory;

            for (int i = 0; i < (height * 2) * height; i++)
            {
                int lat = i / (height * 2);
                int lon = i % (height * 2);
                Tile tile = terrainInstance.terrain[lat, lon];

                tileDirectory = directory + $"\\Tile_{lat}_{lon}";
                using (writer)
                {
                    System.IO.Directory.CreateDirectory(tileDirectory);
                }

                writer = new StreamWriter(tileDirectory);
                System.IO.Directory.CreateDirectory(tileDirectory + "\\Tile.txt");

                writer.WriteLine(CoordDeg);
                writer.WriteLine(CoodRad);
                writer.WriteLine(Position);
                writer.WriteLine(Area);
                writer.WriteLine(FoliageDensity);
                writer.WriteLine(GroundWater);
                writer.WriteLine(AirDensity);
                writer.WriteLine(Albedo);
                writer.WriteLine(Biome);
                writer.WriteLine(BiotemperatureNoon);
                writer.WriteLine(BiotemperatureSum);
                writer.WriteLine(Biotemperature);
                writer.WriteLine(CloudCoverage);
                writer.WriteLine(DaylightHours);
                writer.WriteLine(DistanceToWater);
                writer.WriteLine(Humidity);
                writer.WriteLine(Precipitation);
                writer.WriteLine(PrecipitationAnnual);
                writer.WriteLine(PrecipitationSum);
                writer.WriteLine(Sunlight);
                writer.WriteLine(Temperature);
                writer.WriteLine(WaterPotential);

                for (int j = 0; j < tile.Plants.Count; j++)
                {
                    tile.Plants.Item(j).Save(tileDirectory, tile);
                }
            }
        }
    }
}