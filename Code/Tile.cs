using System.Drawing;
using System.Runtime.CompilerServices;

namespace Plant_Evolution_Simulation.Code
{
    public class Tile
    {
        public DirectoryInfo Directory;
        public Biome Biome; // not saved to file

        public double[] CoordDeg = new double[2];
        public double[] Position = new double[3];
        public double Area;

        public List<Plant> Plants = new();
        public double[] FoliageDensity = new double[80]; // percent sunlight that reaches each layer
        public double[] GroundWater = new double[80];

        public double AirDensity;
        public int Altitude; // above sea level
        public double Albedo; // "reflectiveness" of the surface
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
            double z = (latitude / 90);
            Position[0] = Math.Sqrt(1 - (z * z)) * Math.Cos(longitude * Math.PI / 180);
            Position[1] = Math.Sqrt(1 - (z * z)) * Math.Sin(longitude * Math.PI / 180);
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
            Plants.Add(plant);
            plant.Germinate += Germinate;
        }

        public void Save(DirectoryInfo directory)
        {
            using (StreamWriter sw = new StreamWriter(Path.Combine(directory.FullName, "Tile.txt"), false))
            {
                sw.WriteLine(CoordDeg[0]);
                sw.WriteLine(CoordDeg[1]);
                sw.WriteLine(Position[0]);
                sw.WriteLine(Position[1]);
                sw.WriteLine(Position[2]);
                sw.WriteLine(Area);
                sw.WriteLine(AirDensity);
                sw.WriteLine(Altitude);
                sw.WriteLine(Albedo);
                sw.WriteLine(BiotemperatureNoon);
                sw.WriteLine(BiotemperatureSum);
                sw.WriteLine(Biotemperature);
                sw.WriteLine(CloudCoverage);
                sw.WriteLine(DaylightHours);
                sw.WriteLine(DistanceToWater);
                sw.WriteLine(Humidity);
                sw.WriteLine(Precipitation);
                sw.WriteLine(PrecipitationAnnual);
                sw.WriteLine(PrecipitationSum);
                sw.WriteLine(Sunlight);
                sw.WriteLine(Temperature);
                sw.WriteLine(WaterPotential);
            }
            using (StreamWriter sw = new StreamWriter(Path.Combine(directory.FullName, "FoliageDensity.txt"), false))
            {
                foreach (double value in FoliageDensity)
                {
                    sw.WriteLine(value);
                }
            }
            using (StreamWriter sw = new StreamWriter(Path.Combine(directory.FullName, "GroundWater.txt"), false))
            {
                foreach (double value in GroundWater)
                {
                    sw.WriteLine(value);
                }
            }
            int i = 0;
            foreach (Plant p in Plants.Array())
            {
                p.Save(directory.CreateSubdirectory($"Plant_{i.ToString("D3")}"));
                i++;
            }
        }

        public static Tile Load(DirectoryInfo directory)
        {
            Tile tile = new(directory, 0, 0, 0, 0);
            using (StreamReader sr = new StreamReader(Path.Combine(directory.FullName, "Tile.txt")))
            {
                tile.CoordDeg[0] = Convert.ToDouble(sr.ReadLine());
                tile.CoordDeg[1] = Convert.ToDouble(sr.ReadLine());
                tile.Position[0] = Convert.ToDouble(sr.ReadLine());
                tile.Position[1] = Convert.ToDouble(sr.ReadLine());
                tile.Position[2] = Convert.ToDouble(sr.ReadLine());
                tile.Area = Convert.ToDouble(sr.ReadLine());
                tile.AirDensity = Convert.ToDouble(sr.ReadLine());
                tile.Altitude = Convert.ToInt16(sr.ReadLine());
                tile.Albedo = Convert.ToDouble(sr.ReadLine());
                tile.BiotemperatureNoon = Convert.ToDouble(sr.ReadLine());
                tile.BiotemperatureSum = Convert.ToDouble(sr.ReadLine());
                tile.Biotemperature = Convert.ToDouble(sr.ReadLine());
                tile.CloudCoverage = Convert.ToDouble(sr.ReadLine());
                tile.DaylightHours = Convert.ToInt16(sr.ReadLine());
                tile.DistanceToWater = Convert.ToInt16(sr.ReadLine());
                tile.Humidity = Convert.ToDouble(sr.ReadLine());
                tile.Precipitation = Convert.ToDouble(sr.ReadLine());
                tile.PrecipitationAnnual = Convert.ToDouble(sr.ReadLine());
                tile.PrecipitationSum = Convert.ToDouble(sr.ReadLine());
                tile.Sunlight = Convert.ToDouble(sr.ReadLine());
                tile.Temperature = Convert.ToDouble(sr.ReadLine());
                tile.WaterPotential = Convert.ToDouble(sr.ReadLine());
            }
            using (StreamReader sr = new StreamReader(Path.Combine(directory.FullName, "FoliageDensity.txt")))
            {
                for (int i = 0; i < 80; i++)
                {
                    tile.FoliageDensity[i] = Convert.ToDouble(sr.ReadLine());
                }
            }
            using (StreamReader sr = new StreamReader(Path.Combine(directory.FullName, "GroundWater.txt")))
            {
                for (int i = 0; i < 80; i++)
                {
                    tile.FoliageDensity[i] = Convert.ToDouble(sr.ReadLine());
                }
            }
            foreach (DirectoryInfo plantDirectory in directory.GetDirectories())
            {
                tile.Plants.Add(Plant.Load(directory));
            }
            return tile;
        }
    }
}