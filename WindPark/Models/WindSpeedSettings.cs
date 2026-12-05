namespace WindPark.Models
{
    public class WindSpeedSettings
    {
        public WindSpeedSettings(string? id, double min, double full, double max)
        {
            Id = id;
            Min = min;
            Full = full;
            Max = max;
        }

        public WindSpeedSettings()
        {
            Id = Guid.NewGuid().ToString();
            Min = 0;
            Full = 0;
            Max = 0;
        }

        public string? Id { get; set; }

        public double Min { get; set; }

        public double Full { get; set; }

        public double Max { get; set; }
    }
}
