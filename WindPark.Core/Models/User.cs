using Microsoft.AspNetCore.Identity;

namespace WindPark.Models
{
    public class User: IdentityUser
    {
        public bool IsBlocked { get; set; }

        public IEnumerable<WindTurbine>? WindTurbines { get; set; }
    }
}
