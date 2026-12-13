using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code.Disasters
{
    public class Drought : Disaster
    {
        public Drought()
        {
            Random rand = new();
            strength = Math.Round((1 - 14 * Math.Pow(Math.Abs(z) - 0.2, 2)) * rand.Next(40, 100) / 100, 3);
            duration = rand.Next(4, 10);
            size = 0.8;
            name = "Drought";
        }

        public override void Effects(Terrain t)
        {
            base.Effects(t);
            for (int row = 0; row < t.terrain.GetLength(0); row++)
            {
                for (int col = 0; col < t.terrain.GetLength(1); col++)
                {
                    Tile tile = t.terrain[row, col];
                    if (tile.DistanceToEpicentre < 1)
                    {
                        tile.Precipitation = Math.Max(tile.Precipitation - 10 * (1 - tile.DistanceToEpicentre) * strength, 0);
                    }
                }
            }
        }
    }
}