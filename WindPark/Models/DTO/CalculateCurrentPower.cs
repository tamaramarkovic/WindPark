namespace WindPark.Models.DTO
{
    public class CalculateCurrentPower
    {
        public required string WindTurbineId { get; set; }

        public required double CurrentSpeed { get; set; }
    }
}
