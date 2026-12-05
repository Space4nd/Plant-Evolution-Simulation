namespace Plant_Evolution_Simulation.Code
{
    public class Biome
    {
        public string name;
        public float annualPrecipitationMin;
        public float annualPrecipitationMax;
        public float biotemperatureMin;
        public float biotemperatureMax;
        public int R;
        public int G;
        public int B;
        public Color Colour => Color.FromArgb(R, G, B);

        public Biome(string name, int R, int G, int B)
        {
            this.name = name;
            this.R = R;
            this.G = G;
            this.B = B;
        }
    }
}