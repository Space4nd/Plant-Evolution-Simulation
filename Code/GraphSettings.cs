namespace Plant_Evolution_Simulation.Code
{
    public enum GraphMetric
    {
        Altitude,
        Climate,                    // Temperature + Rainfall
        PlantCount,
        PlantHealth,
        PlantHeight,                // plots Height AND LowestLeaves
        PlantWidth,
        RootDepth,
        Gene_SunlightAbsorption,
        Gene_TemperatureOptimal,
        Gene_TemperatureRange,
        Gene_WaterOptimal,
        Gene_WaterRange,
        Gene_MaxHealth,
        Gene_ReproductionStages,
        Gene_OffspringMaxAge,
        Gene_ReproductionAge // test // test
    }

    public enum GraphAxis { Latitude, Longitude, Time }

    public class GraphSettings
    {
        string str = "";
        public HashSet<GraphMetric> Metrics { get; set; } = new();
        public GraphAxis Axis { get; set; } = GraphAxis.Latitude;

        /// <summary>Lat/Lon axis: sample every Nth tile row/column. Time axis: sample every Nth day.</summary>
        public int Step { get; set; } = 1;

        /// <summary>Only use this latitude row (ignored when Axis == Latitude). null = all rows.</summary>
        public int? LatFilter { get; set; }

        /// <summary>Only use this longitude column (ignored when Axis == Longitude). null = all columns.</summary>
        public int? LonFilter { get; set; }

        public bool LandOnly { get; set; }
    }

    /// <summary>Running totals for a single x value (one latitude, longitude or day).</summary>
    internal sealed class GraphBucket
    {
        public const int GeneCount = 9;

        public double X;
        public int Tiles, Plants;
        public double AltSum, TempSum, RainSum;
        public double HealthSum, HeightSum, LowestSum, WidthSum, DepthSum;
        public double[] GeneSum = new double[GeneCount];
    }
}