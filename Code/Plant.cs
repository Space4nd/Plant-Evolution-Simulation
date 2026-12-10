using System.Globalization;
using System.IO;

namespace Plant_Evolution_Simulation.Code
{
    public class Plant
    {
        public const double MaxHeight = 80;
        public const double MaxDepth = 80;
        public const double MaxWidth = 50;
        public const double SoftBarrierStart = 0.8;

        private const int SuitabilityMaxRange = 40;

        public Action<Plant> Germinate;
        public Action<Plant> Death;

        public Genome Genes { private set; get; }
        public bool ReproductionEligible => Age >= Genes.ReproductionAge;

        public int Age; // days
        public double Depth;
        public double EnergyActive;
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

        public static double Limit(double size, double max)
        {
            double start = max * SoftBarrierStart;
            if (size <= start) return 1;
            if (size >= max) return 0;
            double t = (size - start) / (max - start);
            return 1 - t * t * (3 - 2 * t);
        }

        public void Update(double sunlight, double temperature, double water)
        {
            Genome g = Genes;
            Age++;
            double suitability = (Suitability(temperature, g.TemperatureOptimal, g.TemperatureRange) + Suitability(water, g.WaterOptimal, g.WaterRange)) / 2;
            EnergyActive = sunlight * g.SunlightAbsorptionEfficiency * suitability + EnergyStored;

            double sunlightLimit = (Width * Width + 440) / 2941;
            if (g.SunlightAbsorptionEfficiency > sunlightLimit)
                Health -= g.MaxHealth * (g.SunlightAbsorptionEfficiency - sunlightLimit) / (1 - sunlightLimit);

            if (EnergyActive <= 0) // plant not suited to environment
                Health += EnergyActive;

            double volume = Width * Width * (Height + Depth - LowestLeaves);
            double energy = EnergyActive * g.PriorityHealth;
            double healingRequirement = volume * (g.MaxHealth - Health) / g.MaxHealth;

            if (energy >= healingRequirement)
            {
                Health = g.MaxHealth;
                EnergyActive -= healingRequirement;
            }
            else
            {
                EnergyActive -= energy;
                Health += energy * g.MaxHealth / volume;
            }

            if (Health <= 0)
            {
                Death?.Invoke(this);
                return;
            }

            energy = EnergyActive * g.PriorityStore;
            EnergyStored = energy;
            EnergyActive -= energy;

            if (ReproductionEligible)
            {
                double budget = EnergyActive * g.PrioritySeeds;
                energy = budget;
                double cost = g.PrioritySeeds * g.MaxHealth;
                Random rand = Random.Shared;

                while (energy > cost)
                {
                    energy -= cost;
                    if (rand.NextDouble() < energy / (energy + 40.0))
                        Germinate?.Invoke(new(g.Mutate()));
                }
                EnergyActive += energy - budget;
            }

            GrowDimension(ref Height, ref EnergyActive, Genes.PriorityGrowthShoots, MaxHeight);
            GrowDimension(ref Depth, ref EnergyActive, Genes.PriorityGrowthRoots, MaxDepth);
            GrowDimension(ref Width, ref EnergyActive, 1.0, MaxWidth);
            EnergyActive = 0;
        }

        private void GrowDimension(ref double size, ref double available, double share, double max)
        {
            double energy = available * share;
            double growth = Math.Round(energy / (size * Genes.MaxHealth), 3) * Limit(size, max);
            double newSize = Math.Min(size + growth, max);
            available -= Math.Min((newSize - size) * size * Genes.MaxHealth, energy);
            size = newSize;
        }

        public void Save(FileInfo file)
        {
            using (StreamWriter sw = new StreamWriter(file.FullName, false))
            {
                sw.WriteLine(Age);
                sw.WriteLine(Depth);
                sw.WriteLine(EnergyStored);
                sw.WriteLine(Health);
                sw.WriteLine(Height);
                sw.WriteLine(LowestLeaves);
                sw.WriteLine(Width);
                sw.WriteLine(Genes.SunlightAbsorptionEfficiency);
                sw.WriteLine(Genes.TemperatureOptimal);
                sw.WriteLine(Genes.TemperatureRange);
                sw.WriteLine(Genes.WaterOptimal);
                sw.WriteLine(Genes.WaterRange);
                sw.WriteLine(Genes.MaxHealth);
                sw.WriteLine(Genes.ReproductionStages);
                sw.WriteLine(Genes.ReproductionAgePerStage);
                sw.WriteLine(Genes.ReproductionAge);
                sw.WriteLine(Genes.PriorityHealth);
                sw.WriteLine(Genes.PrioritySeeds);
                sw.WriteLine(Genes.PriorityStore);
                sw.WriteLine(Genes.PriorityGrowthShoots);
                sw.WriteLine(Genes.PriorityGrowthRoots);
            }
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
                    ReproductionStages = Convert.ToInt16(sr.ReadLine()),
                    ReproductionAgePerStage = Convert.ToInt16(sr.ReadLine()),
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