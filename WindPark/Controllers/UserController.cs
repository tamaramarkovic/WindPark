using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using WindPark.Models;
using WindPark.Models.DTO;
using WindPark.Services;

namespace WindPark.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = Models.Constants.RoleAdmin)]
        public async Task<IActionResult> AllUsersWithoutAdmin()
        {
            var users = await _userService.AllUsersWithoutAdmin();

            return Ok(users);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(UserRegister userRegister)
        {
            try
            {
                await _userService.Register(userRegister);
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

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(UserLogin userLogin)
        {
            try
            {
                var token = await _userService.Login(userLogin);
                return Ok(token);
            }
            catch (ArgumentException ae)
            {
                return BadRequest(ae.Message);
            }
            catch (Exception e)
            {
                return UnprocessableEntity(e.Message);
            }
        }

        [HttpPut("block/{id}")]
        [Authorize(Roles = Models.Constants.RoleAdmin)]
        public async Task<IActionResult> BlockUser(string id)
        {
            try
            {
                await _userService.BlockUser(id);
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
