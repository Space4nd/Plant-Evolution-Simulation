using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code.Disasters
{
    public class Flood : Disaster
    {
        public Flood()
        {
            Random rand = new();
            strength = Math.Round((1 - 12 * Math.Pow(Math.Abs(z) - 0.6, 2)) * rand.Next(40, 100) / 100, 3);
            duration = rand.Next(4, 10);
            size = 0.35;
            name = "Flood";
        }

        public override void Trigger(Terrain t)
        {
            base.Trigger(t);
            for (int row = 0; row < t.terrain.GetLength(0); row++)
            {
                for (int col = 0; col < t.terrain.GetLength(1); col++)
                {
                    Tile tile = t.terrain[row, col];
                    if (tile.DistanceToEpicentre < 1)
                    {
                        tile.Precipitation = Math.Min(tile.Precipitation + 25 * (1 - tile.DistanceToEpicentre) * strength, t.PrecipitationMax);
                    }
                }
            }
        }
    }
}