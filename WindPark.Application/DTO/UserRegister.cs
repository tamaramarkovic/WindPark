namespace WindPark.Models.DTO
{
    public class UserRegister
    {
        public required string Username { get; set; }

        public required string Password { get; set; }

        public required string ConfirmPassword { get; set; }
    }
}
