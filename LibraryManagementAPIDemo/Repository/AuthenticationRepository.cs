using LibraryManagementAPIDemo.Dtos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Contexts;

namespace LibraryManagementAPIDemo.Repository
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        
        private readonly IConfiguration _configuration;
        private readonly LibraryContext _context;
        public AuthenticationRepository(IConfiguration configuration, LibraryContext context)
        {
            _configuration = configuration;
            _context = context;
        }

      
        public async Task<int> AddUser(User user)
        {
            _context.User.Add(user);
            return await _context.SaveChangesAsync();
            //return user.Id;
        }

        public IEnumerable<User> GetUsers()
        {
            List<User> users = _context.User.ToList();
            return users;
        }
        //public string CreateToken(User user)
        //{
        //    List<Claim> claims = new List<Claim>
        //    {
        //        new Claim(ClaimTypes.Name, user.UserName)
        //    };
        //    var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value));

        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        //    var token = new JwtSecurityToken(
        //        claims: claims,
        //        expires: DateTime.Now.AddDays(1),
        //        signingCredentials: creds
        //    );
        //    var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        //    return jwt;
        //}

        //public void CreateHashPassword(string password, out byte[] passwordSalt, out byte[] passwordHash)
        //{
        //    using (var hmac = new HMACSHA512())
        //    {
        //        passwordSalt = hmac.Key;
        //        passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        //    }
        //}

        //public bool VerifyPassword(string password, byte[] passwordSalt, byte[] passwordHash)
        //{
        //    using (var hmac = new HMACSHA512(passwordSalt))
        //    {
        //        var computePasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

        //        return computePasswordHash.SequenceEqual(passwordHash);
        //    }
        //}
    }
}
