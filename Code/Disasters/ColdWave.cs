using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code.Disasters
{
    public class ColdWave : Disaster
    {
        public ColdWave()
        {
            Random rand = new();
            strength = Math.Round((1 - 3 * Math.Pow(Math.Abs(z - 0.9), 2)) * rand.Next(40, 100) / 100, 3);
            duration = rand.Next(4, 30);
            size = 1.5;
            name = "Cold Wave";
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
                        tile.Temperature -= 30 * (1 - tile.DistanceToEpicentre) * strength;
                    }
                }
            }
        }
    }
}