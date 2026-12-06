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

        public Offspring(string genes)
        {
            // Add mutation here
        }

        public Plant Germinate()
        {
            return new Plant(Genes);
        }

        private void Save(string directory)
        {
            directory += "\\Seed.txt";
            writer = new StreamWriter(directory);

            using (writer)
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(directory));
            }

            Genes.Save(directory);

            writer.WriteLine(Genes);
            writer.WriteLine(Age);
            writer.WriteLine(Stage);
        }
    }
}
