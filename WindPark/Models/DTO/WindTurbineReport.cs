namespace WindPark.Models.DTO
{
    public class WindTurbineReport
    {
        public List<DailyWindTurbineReport> DailyWindTurbineReportList { get; set; }

        public double MinSpeed { get; set; }

        public double FullSpeed { get; set; }

        public double MaxSpeed { get; set; }

        public double InstalledPower { get; set; }

    }
}
