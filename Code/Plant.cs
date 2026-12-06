using System.IO;

namespace Plant_Evolution_Simulation.Code
{
    public class Plant
    {
        public Action<Plant> Germinate;
        public List<Offspring> Seeds { private set; get; }
        public bool ReproductionEligible => Age >= Genes.ReproductionAge;

        public int Generation { private set; get; }
        public Genome Genes { private set; get; }

        public int Age { private set; get; } // days
        public double Health { private set; get; }
        public int ReproductionStage { private set; get; }
        public double StrengthShoots { private set; get; }
        public double StrengthRoots { private set; get; }
        public double StrengthTrunk { private set; get; }

        public double ActiveEnergy { private set; get; }
        public double StoredEnergy { private set; get; }

        public double Width { private set; get; }
        public double Height { private set; get; }
        public double Depth { private set; get; }
        public double LowestLeaves { private set; get; }

        public Plant(Genome genes)
        {
            Age = 0;
            Genes = genes;
            Health = genes.MaxHealth;
            ReproductionStage = -1;
            Seeds = new ();
        }

        public static double Suitability(double value, double optimal, double range)
        {
            return Math.Exp(-3 * Math.Pow(value - optimal, 2) / Math.Pow(range, 2)) / (0.68 * Math.Pow(range, 0.25));
        }

        public void Update(double sunlight, double temperature, double water, double humidity, double airDensity)
        {
            Age++;
            ActiveEnergy = sunlight * Genes.SunlightAbsorptionEfficiency * Suitability(temperature, Genes.TemperatureOptimal, Genes.TemperatureRange) * Suitability(water, Genes.WaterOptimal, Genes.WaterRange) * airDensity + StoredEnergy;
            
            double volume = Math.PI * Width * Width * (Height + Depth - LowestLeaves) / 4; // volume of a cylinder
            double energy = ActiveEnergy * Genes.PriorityHealth;
            double healingRequirement = volume * (Genes.MaxHealth - Health) / Genes.MaxHealth;

            if (energy >= healingRequirement)
            {
                Health = Genes.MaxHealth;
                ActiveEnergy -= healingRequirement;
            }
            else
            {
                double healthGain = energy * Genes.MaxHealth / volume;
                ActiveEnergy -= volume * healthGain / Genes.MaxHealth;
                Health += healthGain;
            }

            if (ReproductionEligible)
            {
                energy = ActiveEnergy * Genes.PriorityReproduction;
                double cost = Genes.PriorityReproduction;
                Random rand = new();
                foreach(Offspring seed in Seeds.Array())
                {
                    if (energy > cost)
                    {
                        energy -= cost;
                        seed.Age++;
                        if (seed.Age > seed.Stage * seed.Genes.OffspringMaxAge)
                        {
                            seed.Stage++;
                            if (seed.Stage > seed.Genes.ReproductionStages && rand.Next(seed.Points) != 1)
                            {
                                Germinate.Invoke(seed.Germinate()); // Make seed an independent plant
                                Seeds.Remove(seed);
                            }
                        }
                    }
                    else // kill seed if no more energy
                    {
                        Seeds.Remove(seed);
                    }
                }
                while (energy / cost > 0)
                {
                    Seeds.Add(new(Genes));
                    energy -= cost;
                }
                ActiveEnergy += energy - ActiveEnergy * Genes.PriorityReproduction;
            }
            energy = ActiveEnergy * Genes.PriorityStore;
            StoredEnergy = energy;
            ActiveEnergy -= energy;


            energy = ActiveEnergy * Genes.PriorityGrowthShoots;
            StrengthShoots += energy;
            ActiveEnergy -= energy;

            energy = ActiveEnergy * Genes.PriorityGrowthRoots;
            StrengthRoots += energy;
            ActiveEnergy -= energy;

            StrengthTrunk = ActiveEnergy;
            ActiveEnergy = 0;
        }
        
        public void Save(DirectoryInfo directory)
        {
            using (StreamWriter sw = new StreamWriter(Path.Combine(directory.FullName, "Plant.txt"), false))
            {
                sw.WriteLine(Generation);
                sw.WriteLine(Genes);
                sw.WriteLine(Age);
                sw.WriteLine(Health);
                sw.WriteLine(ReproductionStage);
                sw.WriteLine(StrengthShoots);
                sw.WriteLine(StrengthRoots);
                sw.WriteLine(StrengthTrunk);
                sw.WriteLine(ActiveEnergy);
                sw.WriteLine(StoredEnergy);
                sw.WriteLine(Width);
                sw.WriteLine(Height);
                sw.WriteLine(Depth);
                sw.WriteLine(LowestLeaves);
            }
            Genes.Save(new DirectoryInfo(Path.Combine(directory.FullName, "Genes.txt")));

            int i = 0;
            foreach (Offspring seed in Seeds.Array())
            {
                seed.Save(directory.CreateSubdirectory($"Seed_{i.ToString("D3")}"));
                i++;
            }
        }
    }
}