using Microsoft.AspNetCore.Mvc;
using WindPark.Models.DTO;
using WindPark.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.VisualBasic;
using WindPark.Models;

namespace WindPark.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class WindTurbineController : ControllerBase
    {
        private readonly WindTurbineService _windTurbineService;

        public WindTurbineController(WindTurbineService windTurbineService)
        {
            _windTurbineService = windTurbineService;
        }

        [HttpGet]
        [Authorize(Roles = Models.Constants.RoleAdmin)]
        public async Task<IActionResult> AllWindTurbines()
        {
            var allWindTurbines = await _windTurbineService.AllWindTurbines();

            return Ok(allWindTurbines);
        }

        [HttpGet("windTurbines")]
        [Authorize]
        public async Task<IActionResult> AllWindTurbinesByUserId()
        {
            var allWindTurbinesByUserId = await _windTurbineService.AllWindTurbinesByUserId();

            return Ok(allWindTurbinesByUserId);
        }

        [HttpPost]
        [Authorize(Roles = Models.Constants.RoleUser)]
        public async Task<IActionResult> AddWindTurbine(WindTurbineAdd windTurbineAdd)
        {
            try
            {
                var userId = HttpContext.User.FindFirst(ClaimTypes.SerialNumber)?.Value;

                if(userId != null)
                {
                    await _windTurbineService.AddWindTurbine(windTurbineAdd, userId);
                    return Ok();
                }
                else
                {
                    return BadRequest("This user does not exist.");
                }
            }
            catch (ArgumentException ae)
            {
                return BadRequest(ae.Message);
            }
        }

        [HttpGet("report/{turbineId}")]
        [Authorize]
        public async Task<IActionResult> PowerAndSpeedReport(string turbineId)
        {
            try
            {
                var report = await _windTurbineService.PowerAndSpeedReport(turbineId);

                return Ok(report);
            }
            catch (ArgumentException ae)
            {
                return BadRequest(ae.Message);
            }
        }

        [HttpGet("profitReport/{turbineId}")]
        [Authorize]
        public async Task<IActionResult> HourlyComed5MinuteFeedReport(string turbineId)
        {
            try
            {
                var report = await _windTurbineService.HourlyComed5MinuteFeedReport(turbineId);

                return Ok(report);
            }
            catch (ArgumentException ae)
            {
                return BadRequest(ae.Message);
            }
        }
    }
}
