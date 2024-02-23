using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using LibraryManagementAPIDemo.Contexts;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace LibraryManagementAPIDemo.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IConfiguration _config;

        private readonly LibraryContext _context;
        private readonly IAuthenticationRepository _authenticationRepository;
        private readonly ILogger<AuthenticationController> _logger;
        public AuthenticationController(IConfiguration configuration, LibraryContext context, IAuthenticationRepository authenticationRepository, ILogger<AuthenticationController> logger)
        {
            _config = configuration;
            _context = context;
            _authenticationRepository = authenticationRepository;
            _logger = logger;
        }


        [Authorize(Roles = "Admin")]
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromForm] UserDto request)
        {
            var user = await _context.User.FirstOrDefaultAsync(s => s.UserName == request.UserName);
            if (user != null)
            {
                throw new BadHttpRequestException("User Alredy Exist");
            }
            CreatePasswordHash(request.Password, out byte[] PasswordHash, out byte[] PasswordSalt);
            var users = new User()
            {
                UserName = request.UserName,
                PasswordHash = PasswordHash,
                PasswordSalt = PasswordSalt,
                role = request.role
            };
            _authenticationRepository.AddUser(users);


            return Ok("User Registered successfully");

        }


        [HttpPost("Login")]
        public async Task<ActionResult<string>> Login([FromForm] UserDto request)   
        {
            var user = _context.User.FirstOrDefault(x => x.UserName.ToLower() == request.UserName.ToLower());
            if (user.UserName == null)
            {
                throw new BadHttpRequestException("User not found");
            }   

            if (!VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
            {
                _logger.LogError("Wrong Password");
                throw new BadHttpRequestException("Wrong Password");
            }
            string token = CreateToken(user);
            return Ok(token);


        }

       
        private string CreateToken(User user)
        {
            List<Claim> claims = new List<Claim>();
            if (user.role == "Admin")
            {
                claims.Add(new Claim(ClaimTypes.Name, user.UserName));
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Name, user.UserName));
                claims.Add(new Claim(ClaimTypes.Role, "user"));
                claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            }

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_config.GetSection("AppSettings:Token").Value));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);


            return jwt;
        }


        private void CreatePasswordHash(string password, out byte[] PasswordHash, out byte[] PasswordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                PasswordSalt = hmac.Key;
                PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

            }
        }

        private bool VerifyPassword(string password, byte[] PasswordHash, byte[] PasswordSalt)
        {
            using (var hmac = new HMACSHA512(PasswordSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(PasswordHash);
            }
        }
    }
}
