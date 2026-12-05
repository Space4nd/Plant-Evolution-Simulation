namespace Plant_Evolution_Simulation.Code
{
    public class Tile
    {
        public double[] CoordDeg = new double[2];
        public double[] CoodRad = new double[2];
        public double[] Position = new double[3];
        public double Area;
        public string Directory;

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

        public Tile(string directory, double latitude, double longitude, int earthRadius, double deltaLatitude)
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
                for (int i = 0; i < Plants.length; i++)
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

            for (int i = 0; i < Plants.length; i++)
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

        private void Save(string Directory)
        {
            Directory += ""
        }
    }
}