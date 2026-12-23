namespace WindPark.Models
{
    public class WindTurbine
    {
        public WindTurbine(string? id, string userId, double installedPower, double positionX, double positionY, User user)
        {
            Id = id;
            UserId = userId;
            InstalledPower = installedPower;
            PositionX = positionX;
            PositionY = positionY;
            User = user;
        }

        public WindTurbine()
        {
            Id = Guid.NewGuid().ToString();
            UserId = "";
            InstalledPower = 0;
            PositionX = 0;
            PositionY = 0;
            User = null;
        }

        public string? Id { get; set; }

        public required string UserId { get; set; }

        public required double InstalledPower { get; set; }

        public required double PositionX { get; set; }

        public required double PositionY { get; set; }

        public User? User { get; set; }
    }
}
