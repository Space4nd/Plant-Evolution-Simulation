using System.Globalization;
using System.IO;

namespace Plant_Evolution_Simulation.Code
{
    public class Plant
    {
        public Action<Plant> Germinate;
        public Action<Plant> Death;

        public Genome Genes { private set; get; }
        public bool ReproductionEligible => Age >= Genes.ReproductionAge && ReproductionCooldown <= 0;
        private int ReproductionCooldown;
        private const int SuitabilityMaxRange = 40;

        public int Age; // days
        public double Depth;
        public double EnergyStored;
        public double Health;
        public double Height;
        public double LowestLeaves;
        public double Width;

        public Plant(Genome genes)
        {
            Age = 0;
            Genes = genes;
            Health = genes.MaxHealth;
            Width = 1;
            Height = 1;
            Depth = 1;
            LowestLeaves = 0.5;
        }

        public static double Suitability(double value, double optimal, double range)
        {
            double half = range / 2;
            double curve = (value - optimal - half) * (optimal - half - value) * 4 * (SuitabilityMaxRange - range) / (range * range * (SuitabilityMaxRange - 5));
            return Math.Max(curve, (range - SuitabilityMaxRange) / (double)SuitabilityMaxRange);
        }

        public void Update(double sunlight, double temperature, double water)
        {
            Genome g = Genes;
            Age++;
            ReproductionCooldown--;
            double suitability = (Suitability(temperature, g.TemperatureOptimal, g.TemperatureRange) + Suitability(water, g.WaterOptimal, g.WaterRange)) / 2;
            double ActiveEnergy = sunlight * g.SunlightAbsorptionEfficiency * suitability + EnergyStored;

            double sunlightLimit = (Width * Width + 440) / 2941;
            if (g.SunlightAbsorptionEfficiency > sunlightLimit)
                Health -= g.MaxHealth * (g.SunlightAbsorptionEfficiency - sunlightLimit) / (1 - sunlightLimit);

            if (ActiveEnergy <= 0) // plant not suited to environment
                Health += ActiveEnergy;

            double volume = Width * Width * (Height + Depth - LowestLeaves);
            double energy = ActiveEnergy * g.PriorityHealth;
            double healingRequirement = volume * (g.MaxHealth - Health) / g.MaxHealth;

            if (energy >= healingRequirement)
            {
                Health = g.MaxHealth;
                ActiveEnergy -= healingRequirement;
            }
            else
            {
                ActiveEnergy -= energy;
                Health += energy * g.MaxHealth / volume;
            }

            if (Health <= 0)
            {
                Death?.Invoke(this);
                return;
            }

            energy = ActiveEnergy * g.PriorityStore;
            EnergyStored = energy;
            ActiveEnergy -= energy;

            if (ReproductionEligible)
            {
                double budget = ActiveEnergy * g.PrioritySeeds;
                energy = budget;
                double cost = g.PrioritySeeds * g.MaxHealth * 2;
                Random rand = new();

                if (energy > cost)
                {
                    energy -= cost;
                    if (rand.NextDouble() < energy / (energy + 40.0))
                        Germinate?.Invoke(new(g.Mutate()));
                    ActiveEnergy += energy - budget;
                    ReproductionCooldown = Math.Max((int)Math.Round(g.MaxHealth / 5), 5);
                }
            }

            GrowDimension(ref Height, ref ActiveEnergy, g.PriorityGrowthShoots, 80);
            LowestLeaves = Height * g.LowestLeavesRatio;
            GrowDimension(ref Depth, ref ActiveEnergy, g.PriorityGrowthRoots, 80);
            GrowDimension(ref Width, ref ActiveEnergy, 1, 50);
            ActiveEnergy = 0;
        }

        private void GrowDimension(ref double size, ref double available, double share, double max)
        {
            double energy = available * share;
            double growth = Math.Round(energy / (size * Genes.MaxHealth), 3);
            double newSize = Math.Min(size + growth, max);
            available -= Math.Min((newSize - size) * size * Genes.MaxHealth, energy);
            size = newSize;
        }

        public string ToCsv()
        {
            return $"{Age},{Math.Round(Depth, 3)},{Math.Round(EnergyStored, 3)},{Math.Round(Health, 3)},{Math.Round(Height, 3)},{Math.Round(LowestLeaves, 3)},{Math.Round(Width, 3)}";
        }

        public static Plant FromCsv(string plantLine, string genomeLine)
        {
            string[] p = plantLine.Split(',');
            return new Plant(Genome.FromCsv(genomeLine))
            {
                Age = Convert.ToInt16(p[0]),
                Depth = Convert.ToDouble(p[1]),
                EnergyStored = Convert.ToDouble(p[2]),
                Health = Convert.ToDouble(p[3]),
                Height = Convert.ToDouble(p[4]),
                LowestLeaves = Convert.ToDouble(p[5]),
                Width = Convert.ToDouble(p[6])
            };
        }

        public static Plant Load(FileInfo file)
        {
            Plant plant;
            using (StreamReader sr = new StreamReader(file.FullName))
            {
                int age = Convert.ToInt16(sr.ReadLine());
                double depth = Convert.ToDouble(sr.ReadLine()); 
                double energyStored = Convert.ToDouble(sr.ReadLine());
                double health = Convert.ToDouble(sr.ReadLine());
                double height = Convert.ToDouble(sr.ReadLine());
                double lowestLeaves = Convert.ToDouble(sr.ReadLine());
                double width = Convert.ToDouble(sr.ReadLine());

                // Construct Genome using a constructor or a factory method (assumed here)
                Genome genes = new () {
                    SunlightAbsorptionEfficiency = Convert.ToDouble(sr.ReadLine()),
                    TemperatureOptimal = Convert.ToDouble(sr.ReadLine()),
                    TemperatureRange = Convert.ToDouble(sr.ReadLine()),
                    WaterOptimal = Convert.ToDouble(sr.ReadLine()),
                    WaterRange = Convert.ToDouble(sr.ReadLine()),
                    MaxHealth = Convert.ToDouble(sr.ReadLine()),
                    LowestLeavesRatio = Convert.ToDouble(sr.ReadLine()),
                    ReproductionAge = Convert.ToInt16(sr.ReadLine()),
                    PriorityHealth = Convert.ToDouble(sr.ReadLine()),
                    PrioritySeeds = Convert.ToDouble(sr.ReadLine()),
                    PriorityStore = Convert.ToDouble(sr.ReadLine()),
                    PriorityGrowthShoots = Convert.ToDouble(sr.ReadLine()),
                    PriorityGrowthRoots = Convert.ToDouble(sr.ReadLine())
                };

                plant = new Plant(genes)
                {
                    Age = age,
                    Depth = depth,
                    EnergyStored = energyStored,
                    Health = health,
                    Height = height,
                    LowestLeaves = lowestLeaves,
                    Width = width
                };
            }
            return plant;
        }
    }
}