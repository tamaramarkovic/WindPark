namespace WindPark.Models.DTO
{
    public class DailyWindTurbineReport
    {
        public required DateTime Date { get; set; }

        public required List<float?> WindSpeed { get; set; }

        public required List<float?> WindTurbinePower { get; set; }

        public List<float?>? PriceList { get; set; }

        public List<float?>? ProfitList { get; set; }
    }
}
