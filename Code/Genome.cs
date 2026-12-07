using System;
using System.IO;
namespace Plant_Evolution_Simulation.Code
{
    public class Genome
    {
        public double SunlightAbsorptionEfficiency { private set; get; }
        public double TemperatureOptimal { private set; get; }
        public int TemperatureRange { private set; get; }
        public double WaterOptimal { private set; get; }
        public int WaterRange { private set; get; }

        public double MaxHealth { private set; get; }
        public int ReproductionStages { private set; get; } // Better chance of offspring living // Less offspring and energy
        public int OffspringMaxAge { private set; get; } // Better chance of offspring living // Less offspring and energy
        public int ReproductionAge { private set; get; } // More offspring throughout life // Less energy for other things

        public double PriorityHealth { private set; get; } // More energy for healing // less energy for other things
        public double PriorityReproduction { private set; get; } // More energy for reproduction = more offspring // Less energy for other things
        public double PriorityStore { private set; get; } // More active energy for later use // less Energy for current growth
        public double PriorityGrowthShoots { private set; get; } // More energy for stronger Shoots // Less energy for other
        public double PriorityGrowthRoots { private set; get; } // More energy for stronger Roots // Less energy for trunk

        public Genome()
        {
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
                sw.WriteLine(PriorityReproduction);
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
                genes.TemperatureRange = Convert.ToInt16(sr.ReadLine());
                genes.WaterOptimal = Convert.ToDouble(sr.ReadLine());
                genes.WaterRange = Convert.ToInt16(sr.ReadLine());
                genes.MaxHealth = Convert.ToDouble(sr.ReadLine());
                genes.ReproductionStages = Convert.ToInt16(sr.ReadLine());
                genes.OffspringMaxAge = Convert.ToInt16(sr.ReadLine());
                genes.ReproductionAge = Convert.ToInt16(sr.ReadLine());
                genes.PriorityHealth = Convert.ToDouble(sr.ReadLine());
                genes.PriorityReproduction = Convert.ToDouble(sr.ReadLine());
                genes.PriorityStore = Convert.ToDouble(sr.ReadLine());
                genes.PriorityGrowthShoots = Convert.ToDouble(sr.ReadLine());
                genes.PriorityGrowthRoots = Convert.ToDouble(sr.ReadLine());
            }
            return genes;
        }
    }
}