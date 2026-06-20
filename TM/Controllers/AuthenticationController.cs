using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TM.DbContexts;
using TM.DTos.Authentication;
using TM.Models;

namespace TM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        public readonly TMContext _dbContext;

        public AuthenticationController (TMContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost("SignUp")]
        public IActionResult Signup(SignUpDto signUpDto)
        {
            var newUser = new User()
            {
                UserName = signUpDto.UserName,
                Email = signUpDto.Email,
                HashedPassword = BCrypt.Net.BCrypt.HashPassword(signUpDto.Password),
            };

            var userNameCheck = _dbContext.Users.Any(x => x.UserName == newUser.UserName); 
            if (userNameCheck == true)
            {
                return BadRequest("UserName is already taken");
            }
            var EmailCheck = _dbContext.Users.Any(x => x.Email == newUser.Email);
            if (EmailCheck == true)
            {
                return BadRequest("Email is already taken");
            }
            _dbContext.Users.Add(newUser);
            _dbContext.SaveChanges();
            return Ok();
        }

        [HttpPost("Login")]
        public IActionResult LogIn (LogInDto LogInDto)
        {
            var user = _dbContext.Users.FirstOrDefault(x => x.UserName.ToUpper() == LogInDto.UserName.ToUpper());
            if (user == null)
            {
                return Unauthorized ("Invalid Username Or Password");
            }
            if(!BCrypt.Net.BCrypt.Verify(LogInDto.Password, user.HashedPassword))
            {
                return Unauthorized("Invalid Username Or Password");
            }
            string token = GenerateJwtToken(user);
            return Ok(token);
        }
        private string GenerateJwtToken (User user)
        {
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.UserName));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("WHAFWEI#!@S!!112312WQEQW@RWQEQW432"));

            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var tokensettings = new JwtSecurityToken(
                claims : claims,
                signingCredentials : creds,
                expires : DateTime.Now.AddDays(1)
                );

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.WriteToken(tokensettings);

            return token;

        }
    }
}
