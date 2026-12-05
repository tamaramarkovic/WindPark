using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WindPark.Database;
using WindPark.Models;
using WindPark.Models.DTO;

namespace WindPark.Services
{
    public class UserService
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _configuration;

        public UserService(UserManager<User> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        /// <summary>
        ///     This method enables registration for user.
        /// </summary>
        public async Task<User> Register(UserRegister userRegister)
        {
            if(userRegister == null)
            {
                throw new ArgumentException("User cannot be null.");
            }

            if (string.IsNullOrEmpty(userRegister.Username))
            {
                throw new ArgumentException("Username cannot be empty.");
            }

            if (string.IsNullOrEmpty(userRegister.Password))
            {
                throw new ArgumentException("Password cannot be empty.");
            }

            if (userRegister.Username.Length < 6 || userRegister.Username.Length > 12)
            {
                throw new ArgumentException("Username must have more than 6 and less than 12 characters.");
            }

            if (userRegister.Password.Length < 6)
            {
                throw new ArgumentException("Password must have more than 6.");
            }

            var userExists = await _userManager.FindByNameAsync(userRegister.Username);

            if (userExists != null)
            {
                throw new ArgumentException("This user already exists.");
            }

            var result = await _userManager.CreateAsync(new User 
            {
                UserName = userRegister.Username,
            },
            userRegister.Password);

            if (!result.Succeeded)
            {
                throw new Exception("User cannot be registered.");
            }

            var createdUser = await _userManager.FindByNameAsync(userRegister.Username)!;

            var isUserAddedToRole = await _userManager.AddToRoleAsync(createdUser, Constants.RoleAdmin);

            if (!isUserAddedToRole.Succeeded)
            {
                await _userManager.DeleteAsync(createdUser);
                throw new Exception("User cannot be added to role.");
            }

            return createdUser;
        }

        /// <summary>
        ///     This method enables login for user.
        /// </summary>
        public async Task<string> Login(UserLogin userLogin)
        {
            if (userLogin == null)
            {
                throw new ArgumentException("User cannot be null.");
            }

            if (string.IsNullOrEmpty(userLogin.Username))
            {
                throw new ArgumentException("Username cannot be empty.");
            }

            if (string.IsNullOrEmpty(userLogin.Password))
            {
                throw new ArgumentException("Password cannot be empty.");
            }
            
            var registeredUser = await _userManager.FindByNameAsync(userLogin.Username);

            if (registeredUser == null)
            {
                throw new ArgumentException("This user does not exist.");
            }

            if (registeredUser.IsBlocked)
            {
                throw new ArgumentException("This user is blocked.");
            }

            var result = await _userManager.CheckPasswordAsync(registeredUser, userLogin.Password);

            if (!result)
            {
                throw new Exception("User cannot be signed in.");
            }

            var token = await GenerateJWT(registeredUser);

            return token;
        }

        /// <summary>
        ///     This method enables blocking user.
        /// </summary>
        public async Task BlockUser(string id)
        {
            var userExists = await _userManager.FindByIdAsync(id);
            var userRole = await _userManager.GetRolesAsync(userExists);

            if (userExists == null)
            {
                throw new ArgumentException("This user does not exist.");
            }

            if (userExists.IsBlocked)
            {
                throw new ArgumentException("This user is already blocked.");
            }

            foreach (var role in userRole)
            {
                if(role != Constants.RoleAdmin)
                {
                    userExists.IsBlocked = true;

                    var result = await _userManager.UpdateAsync(userExists);
                    if (!result.Succeeded)
                    {
                        throw new Exception("User cannot be blocked.");
                    }
                }
                else
                {
                    throw new ArgumentException("Role must not be admin");
                }
            }
        }

        /// <summary>
        ///     This method enables generate JWT token.
        /// </summary>
        private async Task<string> GenerateJWT(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.SerialNumber, user.Id)
            };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
                claims.Add(new Claim("role", role));
            }

            var token = new JwtSecurityToken(_configuration["Jwt:Issuer"],
                _configuration["Jwt:Issuer"], claims, expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        ///     This method returns all user with 'user' role.
        /// </summary>
        public async Task<List<User>> AllUsersWithoutAdmin()
        {
            var allUsers = await _userManager.GetUsersInRoleAsync(Constants.RoleAdmin);
            
            return allUsers.ToList();
        }
    }
}
