using System;
using System.IO;
namespace Plant_Evolution_Simulation.Code
{
    public class Genome
    {
        public double SunlightAbsorptionEfficiency;
        public double TemperatureOptimal;
        public double TemperatureRange;
        public double WaterOptimal;
        public double WaterRange;

        public double MaxHealth;
        public double LowestLeavesRatio;
        public int ReproductionAge; // More offspring throughout life // Less energy for other things

        public double PriorityHealth; // More energy for healing // less energy for other things
        public double PrioritySeeds; // More energy for reproduction = more offspring // Less energy for other things
        public double PriorityStore; // More active energy for later use // less Energy for current growth
        public double PriorityGrowthShoots; // More energy for stronger Shoots // Less energy for other
        public double PriorityGrowthRoots;  // More energy for stronger Roots // Less energy for trunk

        public Genome()
        {
        }

        public Genome Mutate()
        {
            Random random = new Random();

            Genome genes = new Genome
            {
                SunlightAbsorptionEfficiency = Math.Clamp(Math.Round(SunlightAbsorptionEfficiency * random.Next(90, 110) / 100.0, 2), 0, 1),
                TemperatureOptimal = Math.Round(TemperatureOptimal * random.Next(90, 110) / 100.0, 2),
                TemperatureRange = Math.Round(TemperatureRange * random.Next(90, 110) / 100.0, 2),
                WaterOptimal = Math.Round(WaterOptimal * random.Next(90, 110) / 100.0, 2),
                WaterRange = Math.Round(WaterRange * random.Next(90, 110) / 100.0, 2),
                MaxHealth = Math.Round(MaxHealth * random.Next(90, 110) / 100.0, 2),
                LowestLeavesRatio = Math.Round(Math.Clamp(MaxHealth * random.Next(90, 110) / 100.0, 0, 1), 2),
                ReproductionAge = Math.Max(ReproductionAge + random.Next(-10, 10) / 10, 1),
                PriorityHealth = Math.Round(Math.Clamp(PriorityHealth * random.Next(90, 110) / 100.0, 0, 0.95), 2),
                PrioritySeeds = Math.Round(Math.Clamp(PrioritySeeds * random.Next(90, 110) / 100.0, 0, 0.95), 2),
                PriorityStore = Math.Round(Math.Clamp(PriorityStore * random.Next(90, 110) / 100.0, 0, 0.95), 2),
                PriorityGrowthShoots = Math.Round(Math.Clamp(PriorityGrowthShoots * random.Next(90, 110) / 100.0, 0,0.95), 2),
                PriorityGrowthRoots = Math.Round(Math.Clamp(PriorityGrowthRoots * random.Next(90, 110) / 100.0, 0, 0.95), 2)
            };

            return genes;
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
                genes.LowestLeavesRatio = Convert.ToDouble(sr.ReadLine());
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