using System;
using System.IO;
namespace Plant_Evolution_Simulation.Code
{
    public class Genome
    {
        public double SunlightAbsorptionEfficiency { private set; get; }
        public double TemperatureOptimal { private set; get; }
        public double TemperatureRange { private set; get; }
        public double WaterOptimal { private set; get; }
        public double WaterRange { private set; get; }

        public double MaxHealth { private set; get; }
        public int ReproductionStages { private set; get; } // Better chance of offspring living // Less offspring and energy
        public int OffspringMaxAge { private set; get; } // Better chance of offspring living // Less offspring and energy
        public int ReproductionAge { private set; get; } // More offspring throughout life // Less energy for other things

        public double PriorityHealth { private set; get; } // More energy for healing // less energy for other things
        public double PrioritySeeds { private set; get; } // More energy for reproduction = more offspring // Less energy for other things
        public double PriorityStore { private set; get; } // More active energy for later use // less Energy for current growth
        public double PriorityGrowthShoots { private set; get; } // More energy for stronger Shoots // Less energy for other
        public double PriorityGrowthRoots { private set; get; } // More energy for stronger Roots // Less energy for trunk

        public Genome()
        {
        }

        public Genome Mutate()
        {
            Random random = new Random();

            Genome genes = new Genome
            {
                SunlightAbsorptionEfficiency = Math.Round(SunlightAbsorptionEfficiency * random.Next(90, 110) / 100.0, 2),
                TemperatureOptimal = Math.Round(TemperatureOptimal * random.Next(90, 110) / 100.0, 2),
                TemperatureRange = Math.Round(TemperatureRange * random.Next(90, 110) / 100.0, 2),
                WaterOptimal = Math.Round(WaterOptimal * random.Next(90, 110) / 100.0, 2),
                WaterRange = Math.Round(WaterRange * random.Next(90, 110) / 100.0, 2),
                MaxHealth = Math.Round(MaxHealth * random.Next(90, 110) / 100.0, 2),
                ReproductionStages = (int)Math.Round(ReproductionStages * random.Next(90, 110) / 100.0),
                OffspringMaxAge = (int)Math.Round(OffspringMaxAge * random.Next(90, 110) / 100.0),
                ReproductionAge = (int)Math.Round(ReproductionAge * random.Next(90, 110) / 100.0),
                PriorityHealth = Math.Round(Math.Max(PriorityHealth * random.Next(90, 110) / 100.0, 0.95), 2),
                PrioritySeeds = Math.Round(Math.Max(PrioritySeeds * random.Next(90, 110) / 100.0, 0.95), 2),
                PriorityStore = Math.Round(Math.Max(PriorityStore * random.Next(90, 110) / 100.0, 0.95), 2),
                PriorityGrowthShoots = Math.Round(Math.Max(PriorityGrowthShoots * random.Next(90, 110) / 100.0, 0.95), 2),
                PriorityGrowthRoots = Math.Round(Math.Max(PriorityGrowthRoots * random.Next(90, 110) / 100.0, 0.95), 2)
            };

            return genes;
        }

        public void Save(DirectoryInfo directory)
        {
            using (StreamWriter sw = new StreamWriter(directory.FullName, false))
            {
                sw.WriteLine(SunlightAbsorptionEfficiency);
                sw.WriteLine(TemperatureOptimal);
                sw.WriteLine(TemperatureRange);
                sw.WriteLine(WaterOptimal);
                sw.WriteLine(WaterRange);
                sw.WriteLine(MaxHealth);
                sw.WriteLine(ReproductionStages);
                sw.WriteLine(OffspringMaxAge);
                sw.WriteLine(ReproductionAge);
                sw.WriteLine(PriorityHealth);
                sw.WriteLine(PrioritySeeds);
                sw.WriteLine(PriorityStore);
                sw.WriteLine(PriorityGrowthShoots);
            }
        }

        public static Genome Load(DirectoryInfo directory)
        {
            Genome genes = new();
            using (StreamReader sr = new(directory.FullName))
            {
                genes.SunlightAbsorptionEfficiency = Convert.ToDouble(sr.ReadLine());
                genes.TemperatureOptimal = Convert.ToDouble(sr.ReadLine());
                genes.TemperatureRange = Convert.ToDouble(sr.ReadLine());
                genes.WaterOptimal = Convert.ToDouble(sr.ReadLine());
                genes.WaterRange = Convert.ToDouble(sr.ReadLine());
                genes.MaxHealth = Convert.ToDouble(sr.ReadLine());
                genes.ReproductionStages = Convert.ToInt16(sr.ReadLine());
                genes.OffspringMaxAge = Convert.ToInt16(sr.ReadLine());
                genes.ReproductionAge = Convert.ToInt16(sr.ReadLine());
                genes.PriorityHealth = Convert.ToDouble(sr.ReadLine());
                genes.PrioritySeeds = Convert.ToDouble(sr.ReadLine());
                genes.PriorityStore = Convert.ToDouble(sr.ReadLine());
                genes.PriorityGrowthShoots = Convert.ToDouble(sr.ReadLine());
                genes.PriorityGrowthRoots = Convert.ToDouble(sr.ReadLine());
            }
            return genes;
        }
    }
}