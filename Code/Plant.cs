using System.IO;

namespace Plant_Evolution_Simulation.Code
{
    public class Plant
    {
        public Action<Plant> Germinate;
        public int Generation { private set; get; }
        public Genome Genes { private set; get; }

        public int Age { private set; get; } // days
        public double Health { private set; get; }
        public int ReproductionStage { private set; get; }
        public List<Offspring> Seeds { private set; get; }
        public bool ReproductionEligible => Age >= Genes.ReproductionAge;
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
                    Seeds.Add(new(Genes.Genes));
                    energy -= cost;
                }
                ActiveEnergy += energy - ActiveEnergy * Genes.PriorityReproduction;
            }
            energy = ActiveEnergy * Genes.PriorityStore;
            StoredEnergy = energy;
            ActiveEnergy -= energy;


            energy = ActiveEnergy * Genes.PriorityGrowth[0];
            StrengthShoots += energy;
            ActiveEnergy -= energy;

            energy = ActiveEnergy * Genes.PriorityGrowth[1];
            StrengthRoots += energy;
            ActiveEnergy -= energy;

            StrengthTrunk = ActiveEnergy;
            ActiveEnergy = 0;
        }
        
        private void Save(string directory, Tile tile, int lon, int lat)
        {
            StreamWriter writer = new StreamWriter(directory);

            for (int i = 0; i < tile.Plants.Count;  i++)
            {
                using (writer)
                {
                    System.IO.Directory.CreateDirectory(directory + $"\\Plant_{i}");
                }

                tile.Plants.Item(i).Genes.Save(directory + $"\\Plant_{i}");

                writer = new StreamWriter(directory + $"\\Plant_{i}");
                System.IO.Directory.CreateDirectory(directory + $"\\Plant_{i}\\Plant.txt");

                writer.WriteLine(Generation);
                writer.WriteLine(Genes);
                writer.WriteLine(Age);
                writer.WriteLine(Health);
                writer.WriteLine(ReproductionStage);
                writer.WriteLine(StrengthShoots);
                writer.WriteLine(StrengthRoots);
                writer.WriteLine(StrengthTrunk);
                writer.WriteLine(ActiveEnergy);
                writer.WriteLine(StoredEnergy);
                writer.WriteLine(Width);
                writer.WriteLine(Height);
                writer.WriteLine(Depth);
                writer.WriteLine(LowestLeaves);
            }
        }
    }
}