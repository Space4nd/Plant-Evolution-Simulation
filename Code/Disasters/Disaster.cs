namespace Plant_Evolution_Simulation.Code.Disasters
{
    public abstract class Disaster
    {
        public double x;
        public double y;
        public double z;
        public double strength;
        public double duration;
        public double size;
        public string name;

        public Disaster()
        {
            Random rand = new();
            x = Math.Round(rand.NextDouble(), 3);
            y = Math.Round(rand.NextDouble(), 3);
            z = Math.Round(rand.NextDouble(), 3);
        }

        public void Trigger(ref Tile[,] t)
        {
            for (int row = 0; row < t.GetLength(0); row++)
            {
                for (int col = 0; col < t.GetLength(1); col++)
                {
                    Tile tile = t[row, col];
                    tile.DistanceToEpicentre = Math.Sqrt(Math.Pow(x - tile.Position[0], 2) + Math.Pow(y - tile.Position[1], 2) + Math.Pow(z - tile.Position[2], 2)) / size;
                }
            }
        }

        public virtual void Effects(ref Tile[,] t)
        {
            duration--;
        }
    }
}
