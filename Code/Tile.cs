using System.Drawing;
using System.Runtime.CompilerServices;

namespace Plant_Evolution_Simulation.Code
{
    public class Tile
    {
        #region Global Variables
        public Biome Biome; // not saved to file
        private const int Layers = 80;
        public double DistanceToEpicentre;

        public double[] CoordDeg = new double[2];
        public double[] Position = new double[3];
        public double Area;
            
        public List<Plant> Plants = new();
        private readonly List<Plant> Born = new();
        private readonly List<Plant> Dead = new();
        public double[] FoliageDensity = new double[Layers]; // percent sunlight that reaches each layer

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
        #endregion

        public Tile(double latitude, double longitude, double deltaLatitude)
        {
            CoordDeg[0] = latitude;
            CoordDeg[1] = longitude;
            double z = latitude / 90;
            double ring = Math.Sqrt(1 - (z * z));
            double lonRad = longitude * Math.PI / 180;
            Position[0] = Math.Round(ring * Math.Cos(lonRad), 5);
            Position[1] = Math.Round(ring * Math.Sin(lonRad), 5);
            Position[2] = Math.Round(z, 5);
            Area = 50000;// earthRadius * earthRadius * deltaLatitude * Math.Abs(Math.Sin(2 * deltaLatitude) - Math.Sin(deltaLatitude));

            Albedo = 0;
            CloudCoverage = 0;
            DistanceToWater = -1;
        }

        private static int FoliageLayer(Plant p)
        {
            int layer = (int)Math.Round((p.Height + p.LowestLeaves) / 2);
            return layer >= Layers ? Layers - 1 : layer;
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
                double sun = Sunlight * FoliageDensity[FoliageLayer(p)] * DaylightHours;
                sun *= 2 * p.Width * Math.Sqrt(2 * gap * gap + p.Width * p.Width) / 5431; // power * filtered * leaf area = energy absorbed
                double water = Math.Round(Precipitation * p.Width * p.Width / Area, 3) + Precipitation * p.Depth / 160 + Humidity * 10;
                p.Update(Math.Round(sun, 2), Temperature, water);
            }
            foreach (Plant p in Dead.Array())
            {
                Plants.Remove(p);
            }
            foreach (Plant p in Born.Array())
            {
                Plants.Add(p);
                if (Plants.Count > 200)
                    Plants.Remove(0);
            }
            Born.Clear();
            Dead.Clear();
        }

        public void AddPlant(Plant plant)
        {
            Plants.Add(plant);
            plant.GerminateEvent += Germinate;
            plant.DeathEvent += KillPlant;
        }

        public void Germinate(Plant plant)
        {
            Born.Add(plant);
            plant.GerminateEvent += Germinate;
            plant.DeathEvent += KillPlant;
        }

        public void KillPlant(Plant plant)
        {
            Dead.Add(plant);
        }
    }
}