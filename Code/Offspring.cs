using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code
{
    public class Offspring
    {
        public StreamWriter writer;

        public Genome Genes { private set; get; }
        public int Age;
        public int Stage;
        public int Points => Age * Stage / 10;

        public Offspring(Genome genes)
        {
            Genes = genes;
            // Add mutation here
        }

        public Plant Germinate()
        {
            return new Plant(Genes);
        }

        public void Save(DirectoryInfo directory)
        {
            using (StreamWriter sw = new StreamWriter(Path.Combine(directory.FullName, "Seed.txt"), false))
            {
                sw.WriteLine(Age);
                sw.WriteLine(Stage);
            }
            Genes.Save(new DirectoryInfo(Path.Combine(directory.FullName, "Genes.txt")));
        }

        public static Offspring Load(DirectoryInfo directory)
        {
            Offspring seed;
            using (StreamReader sr = new StreamReader(Path.Combine(directory.FullName, "Seed.txt")))
            {
                seed = new(Genome.Load(new DirectoryInfo(Path.Combine(directory.FullName, "Genes.txt"))))
                {
                    Age = Convert.ToInt16(sr.ReadLine()),
                    Stage = Convert.ToInt16(sr.ReadLine())
                };
            }
            return seed;
        }
    }
}
