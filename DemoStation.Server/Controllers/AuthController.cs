using Microsoft.AspNetCore.Mvc;
using DemoStation.Core;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore;
using DemoStation.Server.Data;

namespace DemoStation.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DBContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(DBContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            // 1. Validate User Credentials
            var user = await _context.User.FirstOrDefaultAsync(u =>
                u.FullName.ToLower().Trim() == request.UserName.ToLower().Trim());

            // التحقق من وجود المستخدم
            if (user == null)
            {
                return Unauthorized(new { Message = "اسم المستخدم أو كلمة المرور غير صحيحة." });
            }

            // 2. Verify Password (تم إضافة هذا الجزء)
            if (!VerifyPasswordHash(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { Message = "اسم المستخدم أو كلمة المرور غير صحيحة." });
            }

            // 3. Generate JWT Token
            var token = GenerateJwtToken(user);

            return Ok(new LoginResponse
            {
                Token = token,
                User = new UserDto { Id = user.Id, FullName = user.FullName, Role = user.Role }
            });
        }

        // Helper method to verify password hash
        private bool VerifyPasswordHash(string password, string storedHash)
        {
            return password == storedHash; // مقارنة مباشرة لكلمة المرور (حالياً)
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                
                 new Claim("role", user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7), // Token valid for 7 days
                SigningCredentials = creds,
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}