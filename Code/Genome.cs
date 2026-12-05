using System; //test
namespace Plant_Evolution_Simulation.Code
{
    public class Genome
    {
        public string Genes { private set; get; }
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
        public double[] PriorityGrowth { private set; get; } // More energy for stronger Shoots/Roots // Less energy for counterpart and trunk

        public Genome(string genes)
        {
            Genes = genes;
        }
    }
}