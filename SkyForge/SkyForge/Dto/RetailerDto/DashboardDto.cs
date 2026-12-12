namespace SkyForge.Dto.RetailerDto
{
    public class TrendChartData
    {
        public List<string> Categories { get; set; } = new();
        public List<TrendSeries> Series { get; set; } = new();
    }

    public class TrendSeries
    {
        public string Name { get; set; } = string.Empty;   // "Sales" or "Purchase"
        public List<decimal> Data { get; set; } = new();
        public string Color { get; set; } = string.Empty;
    }
}