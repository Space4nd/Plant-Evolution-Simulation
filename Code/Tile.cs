using System.Drawing;
using System.Runtime.CompilerServices;

namespace Plant_Evolution_Simulation.Code
{
    public class Tile
    {
        public Biome Biome; // not saved to file
        private const int Layers = 80;
        public double DistanceToEpicentre;

        public double[] CoordDeg = new double[2];
        public double[] Position = new double[3];
        public double Area;
            
        public List<Plant> Plants = new();
        private bool _updating;
        private readonly List<Plant> Born = new();
        private readonly List<Plant> Dead = new();
        public double[] FoliageDensity = new double[Layers]; // percent sunlight that reaches each layer
        public double[] GroundWater = new double[Layers];

        public int Altitude; // above sea level
        public double Albedo; // "reflectiveness" of the surface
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

        public Tile(double latitude, double longitude, int earthRadius, double deltaLatitude)
        {
            CoordDeg[0] = latitude;
            CoordDeg[1] = longitude;
            double z = latitude / 90;
            double ring = Math.Sqrt(1 - (z * z));
            double lonRad = longitude * Math.PI / 180;
            Position[0] = ring * Math.Cos(lonRad);
            Position[1] = ring * Math.Sin(lonRad);
            Position[2] = z;
            Area = earthRadius * earthRadius * deltaLatitude * Math.Abs(Math.Sin(2 * deltaLatitude) - Math.Sin(deltaLatitude));

            Albedo = 0;
            CloudCoverage = 0;
            DistanceToWater = -1;
        }

        private static int FoliageLayer(Plant p)
        {
            int layer = (int)Math.Round((p.Height + p.LowestLeaves) / 2);
            return layer < 0 ? 0 : (layer >= Layers ? Layers - 1 : layer);
        }

        public void Update(bool updateFoliage)
        {
            if (updateFoliage)
            {
                Array.Fill(FoliageDensity, 0);
                for (int i = 0; i < Plants.Count; i++)
                {
                    Plant p = Plants.Item(i);
                    FoliageDensity[FoliageLayer(p)] += p.Width * p.Width / Area;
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
                double sun = Sunlight * FoliageDensity[(int)Math.Round((p.Height + p.LowestLeaves) / 2)] * DaylightHours;
                sun *= 2 * p.Width * Math.Sqrt(2 * gap * gap + p.Width * p.Width) / 5431; // power * filtered * leaf area = energy absorbed
                double rain = Math.Round(Precipitation * p.Width * p.Width / Area, 3);
                p.Update(Math.Round(sun, 2), Temperature, rain);
            }
            foreach (Plant p in Dead.Array())
            {
                Plants.Remove(p);
            }
            foreach (Plant p in Born.Array())
            {
                Plants.Add(p);
            }
            Born.Clear();
            Dead.Clear();
        }

        public void Germinate(Plant plant)
        {
            Born.Add(plant);
            plant.Germinate += Germinate;
            plant.Death += KillPlant;
        }

        public void KillPlant(Plant plant)
        {
            Dead.Add(plant);
        }

        public void Save(DirectoryInfo directory)
        {
            int i = 0;
            foreach (Plant p in Plants.Array())
            {
                p.Save(new FileInfo(Path.Combine(directory.FullName, $"Plant_{i.ToString("D3")}")));
                i++;
            }
        }

        public void Load(DirectoryInfo directory)
        {
            foreach (FileInfo plantFile in directory.GetFiles())
            {
                Plant plant = Plant.Load(plantFile);
                Plants.Add(plant);
                plant.Germinate += Germinate;
                plant.Death += KillPlant;
            }
        }
    }
}