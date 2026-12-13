using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code.Disasters
{
    public class FireStorm : Disaster
    {
        public FireStorm()
        {
            Random rand = new();
            strength = Math.Round((1 - 15 * Math.Pow(Math.Abs(z) - 0.2, 2)) * rand.Next(50, 100) / 100, 3);
            duration = rand.Next(2, 7);
            size = 0.35;
            name = "Fire Storm";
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
                        tile.Temperature += 50 * (1 - tile.DistanceToEpicentre) * strength;
                        tile.CloudCoverage = Math.Min(tile.CloudCoverage * 1.3 * (1 - tile.DistanceToEpicentre) * strength, 1);
                        tile.Humidity *= 0.5 * (1 - tile.DistanceToEpicentre) * strength;
                    }
                }
            }
        }
    }
}
