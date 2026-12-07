using System.IO;

namespace Plant_Evolution_Simulation.Code
{
    public class Plant
    {
        public Action<Plant> Germinate;
        public List<Offspring> Seeds { private set; get; }

        public Genome Genes { private set; get; }
        public bool ReproductionEligible => Age >= Genes.ReproductionAge;

        public int Age; // days
        public double Depth;
        public double EnergyActive;
        public double EnergyStored;
        public int Generation;
        public double Health;
        public double Height;
        public double LowestLeaves;
        public double StrengthRoots;
        public double StrengthShoots;
        public double StrengthTrunk;
        public double Width;

        public Plant(Genome genes)
        {
            Age = 0;
            Genes = genes;
            Health = genes.MaxHealth;
            Seeds = new ();
            Width = 1;
            Height = 1;
            Depth = 1;
            LowestLeaves = 0.5;
        }

        public static double Suitability(double value, double optimal, double range)
        {
            return Math.Exp(-3 * Math.Pow(value - optimal, 2) / Math.Pow(range, 2)) / (0.68 * Math.Pow(range, 0.25));
        }

        public void Update(double sunlight, double temperature, double water, double humidity, double airDensity)
        {
            Age++;
            EnergyActive = sunlight * Genes.SunlightAbsorptionEfficiency * Suitability(temperature, Genes.TemperatureOptimal, Genes.TemperatureRange) * Suitability(water, Genes.WaterOptimal, Genes.WaterRange) * airDensity + EnergyStored;
            
            double volume = Math.PI * Width * Width * (Height + Depth - LowestLeaves) / 4; // volume of a cylinder
            double energy = EnergyActive * Genes.PriorityHealth;
            double healingRequirement = volume * (Genes.MaxHealth - Health) / Genes.MaxHealth;

            if (energy >= healingRequirement)
            {
                Health = Genes.MaxHealth;
                EnergyActive -= healingRequirement;
            }
            else
            {
                double healthGain = energy * Genes.MaxHealth / volume;
                EnergyActive -= volume * healthGain / Genes.MaxHealth;
                Health += healthGain;
            }

            energy = EnergyActive * Genes.PriorityStore;
            EnergyStored = energy;
            EnergyActive -= energy;

            if (ReproductionEligible)
            {
                energy = EnergyActive * Genes.PrioritySeeds;
                double cost = Genes.PrioritySeeds * Genes.MaxHealth;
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
                        continue;
                    }
                }
                cost *= 2;
                while (energy / cost > 0)
                {
                    Seeds.Add(new(Genes.Mutate()));
                    energy -= cost;
                }
                EnergyActive += energy - EnergyActive * Genes.PrioritySeeds;
            }


            energy = EnergyActive * Genes.PriorityGrowthShoots;
            StrengthShoots += energy;
            EnergyActive -= energy;

            energy = EnergyActive * Genes.PriorityGrowthRoots;
            StrengthRoots += energy;
            EnergyActive -= energy;

            StrengthTrunk = EnergyActive;
            EnergyActive = 0;
        }
        
        public void Save(DirectoryInfo directory)
        {
            using (StreamWriter sw = new StreamWriter(Path.Combine(directory.FullName, "Plant.txt"), false))
            {
                sw.WriteLine(Age);
                sw.WriteLine(Depth);
                sw.WriteLine(EnergyActive);
                sw.WriteLine(EnergyStored);
                sw.WriteLine(Generation);
                sw.WriteLine(Health);
                sw.WriteLine(Height);
                sw.WriteLine(LowestLeaves);
                sw.WriteLine(StrengthShoots);
                sw.WriteLine(StrengthRoots);
                sw.WriteLine(StrengthTrunk);
                sw.WriteLine(Width);
            }
            Genes.Save(new DirectoryInfo(Path.Combine(directory.FullName, "Genes.txt")));

            int i = 0;
            foreach (Offspring seed in Seeds.Array())
            {
                seed.Save(directory.CreateSubdirectory($"Seed_{i.ToString("D3")}"));
                i++;
            }
        }

        public static Plant Load(DirectoryInfo directory)
        {
            Plant plant;
            using (StreamReader sr = new StreamReader(Path.Combine(directory.FullName, "Plant.txt")))
            {
                plant = new(Genome.Load(new DirectoryInfo(Path.Combine(directory.FullName, "Genes.txt"))))
                {
                    Age = Convert.ToInt16(sr.ReadLine()),
                    Depth = Convert.ToInt16(sr.ReadLine()),
                    EnergyActive = Convert.ToInt16(sr.ReadLine()),
                    EnergyStored = Convert.ToInt16(sr.ReadLine()),
                    Generation = Convert.ToInt16(sr.ReadLine()),
                    Health = Convert.ToInt16(sr.ReadLine()),
                    Height = Convert.ToInt16(sr.ReadLine()),
                    LowestLeaves = Convert.ToInt16(sr.ReadLine()),
                    StrengthRoots = Convert.ToInt16(sr.ReadLine()),
                    StrengthShoots = Convert.ToInt16(sr.ReadLine()),
                    StrengthTrunk = Convert.ToInt16(sr.ReadLine()),
                    Width = Convert.ToInt16(sr.ReadLine())
                };
            }
            foreach (DirectoryInfo plantDirectory in directory.GetDirectories())
            {
                plant.Seeds.Add(Offspring.Load(directory));
            }
            return plant;
        }
    }
}