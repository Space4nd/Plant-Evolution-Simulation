using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code.Disasters
{
    public class ThunderStorm : Disaster
    {
        public ThunderStorm()
        {
            Random rand = new();
            strength = Math.Round((1 - 5 * Math.Pow(Math.Abs(z) - 0.6, 2)) * rand.Next(40, 100) / 100, 3);
            duration = rand.Next(2, 8);
            size = 0.9;
            name = "Thunder Storm";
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
                        tile.CloudCoverage = Math.Min(tile.CloudCoverage * 1.5 * (1 - tile.DistanceToEpicentre) * strength, 1);
                        tile.Sunlight *= 0.3 * (1 - tile.DistanceToEpicentre) * strength;
                        tile.Precipitation = Math.Max(tile.Precipitation + 15 * (1 - tile.DistanceToEpicentre) * strength, t.PrecipitationMax);
                    }
                }
            }
        }
    }
}
