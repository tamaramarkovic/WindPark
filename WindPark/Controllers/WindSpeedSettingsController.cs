using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WindPark.Models;
using WindPark.Models.DTO;
using WindPark.Services;

namespace WindPark.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = Constants.RoleAdmin)]
    [Route("api/[controller]")]
    [ApiController]
    public class WindSpeedSettingsController : ControllerBase
    {
        private readonly WindSpeedSettingsService _windSpeedSettingsService;

        public WindSpeedSettingsController(WindSpeedSettingsService windSpeedSettingsService)
        {
            _windSpeedSettingsService = windSpeedSettingsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetWindSpeeds()
        {
            var windSpeeds = await _windSpeedSettingsService.GetWindSpeed();

            return Ok(windSpeeds);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateWindSpeed updateWindSpeed)
        {
            try
            {
                await _windSpeedSettingsService.Update(updateWindSpeed);
            }
            catch (ArgumentException ae)
            {
                return BadRequest(ae.Message);
            }
            catch (Exception e)
            {
                return UnprocessableEntity(e.Message);
            }

            return Ok();
        }
    }
}
