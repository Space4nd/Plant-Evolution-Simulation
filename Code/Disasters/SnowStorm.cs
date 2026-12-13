using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plant_Evolution_Simulation.Code.Disasters
{
    public class SnowStorm : Disaster
    {

        /// <summary> 
        /// 
        /// ------------------------------------- READ ME -------------------------------------
        /// 
        /// 
        /// Make sure to add the new disaster .cs file to the Disasters folder
        /// 
        /// Things to change:
        /// - optimal latitude for disaster 
        ///     - between 0 / equator and 1 / pole
        /// - duration bounds
        /// - size of disaster
        ///     - keep < 0.2, 0.2 is the height of mexico!
        /// - name of disaster
        ///     - if possible use ".. storm" instead of "blizzard" etc
        /// - effects of disaster
        ///     - check whether the affected stat is a value or percentage
        ///     - if percentage make sure it is capped between 0 and 1
        ///     - always multiply by (1 - tile.DistanceToEpicentre) and strength
        /// 
        /// Add a case to the switch in Terrain.cs line 629 and increase the random max value
        /// Delete this summary in each new disaster you make
        /// 
        /// 
        /// -----------------------------------------------------------------------------------
        ///     
        /// </summary>



        public SnowStorm()
        {
            Random rand = new();
            strength = Math.Round((1 - 10 * Math.Pow(Math.Abs(z) - 0.9, 2)) * rand.Next(30, 100) / 100, 3); // 0.9 is the optimal latitude ( -1 to 1) for the disaster
            duration = rand.Next(5, 20); // Between 5 and 20 days long
            size = 0.15; // maximum range of disaster
            name = "Snow Storm";
        }

        public override void Effects(ref Tile[,] t)
        {
            base.Effects(ref t);
            for (int row = 0; row < t.GetLength(0); row++)
            {
                for (int col = 0; col < t.GetLength(1); col++)
                {
                    Tile tile = t[row, col];
                    if (tile.DistanceToEpicentre < 1)
                    {
                        tile.Temperature -= 40 * (1 - tile.DistanceToEpicentre) * strength; // 40 is the max temperature drop
                        tile.CloudCoverage = Math.Min(tile.CloudCoverage * 1.5 * (1 - tile.DistanceToEpicentre) * strength, 1); // cloud coverage cannot be greater than 1
                        tile.Sunlight *= 0.2 * (1 - tile.DistanceToEpicentre) * strength; // in this case it is better to multiply sunlight by a 0.3 rather than subtract by a fixed value
                    }
                }
            }
        }
    }
}
