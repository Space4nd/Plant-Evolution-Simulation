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
            x = Math.Round(rand.NextDouble(), 3) * 2 - 1;
            y = Math.Round(rand.NextDouble(), 3) * 2 - 1;
            z = Math.Round(rand.NextDouble(), 3) * 2 - 1;
        }

        public void Trigger(ref Tile[,] t)
        {
            FindDistances(ref t);
            Tile closest = t[0, 0];
            for (int row = 0; row < t.GetLength(0); row++)
            {
                for (int col = 0; col < t.GetLength(1); col++)
                {
                    if (t[row, col].DistanceToEpicentre < closest.DistanceToEpicentre)
                        closest = t[row, col];
                }
            }
            x = closest.Position[0];
            y = closest.Position[1];
            z = closest.Position[2];
            FindDistances(ref t);
        }

        private void FindDistances(ref Tile[,] t)
        {
            for (int row = 0; row < t.GetLength(0); row++)
            {
                for (int col = 0; col < t.GetLength(1); col++)
                {
                    Tile tile = t[row, col];
                    double dx = x - tile.Position[0];
                    double dy = y - tile.Position[1];
                    double dz = z - tile.Position[2];
                    tile.DistanceToEpicentre = Math.Sqrt(Math.Pow(dx, 2) + Math.Pow(dy, 2) + Math.Pow(dz, 2)) / size;
                }
            }
        }

        public virtual void Effects(Terrain t)
        {
            duration--;
        }
    }
}
