using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace WindPark.Extensions
{
    public static class HttpContextAccessorExtensions
    {
        public static string? GetUserId(this HttpContext context)
        {
            return context.User.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.SerialNumber)?.Value;
        }
    }
}
