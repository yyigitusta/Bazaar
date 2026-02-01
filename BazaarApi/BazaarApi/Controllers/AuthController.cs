using BazaarApi.Data;
using BazaarApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace BazaarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BazaarContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(BazaarContext context , IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(string username, string email, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                return BadRequest("Bu email zaten kayitli");
            }
            var user = new User
            {
                Name = username,
                Email = email,
                PasswordHash = password,
                Role = "Customer"
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
        [HttpPost("make-admin")]
        public async Task<ActionResult> MakeAdmin(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return BadRequest("Bu email ile kayıtlı kimse yok.");
            }

            user.Role = "Admin";

            await _context.SaveChangesAsync();

            return Ok($"Tebrikler! {user.Name} artık bir ADMIN.");
        }

        [HttpPost("Login")]
        // Değişiklik Burası: Parametreleri tek tek değil, sınıf olarak ve [FromBody] ile alıyoruz
        public async Task<ActionResult<string>> Login([FromBody] LoginRequest request)
        {
            // request.Email ve request.Password olarak kullanıyoruz
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null) { return BadRequest("Kullanıcı yok"); }

            if (user.PasswordHash != request.Password) { return BadRequest("şifre yanliş"); }

            string token = CreateToken(user);
            return Ok(new { token = token }); // Frontend response.data.token beklediği için JSON formatında dönmek daha garanti
        }

        private string CreateToken(User user)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name,user.Name),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,user.Role)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddDays(1), // Token 1 gün geçerli olsun
                    signingCredentials: creds
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }
        [HttpGet("test_auth")]
        [Authorize]
        public ActionResult<string> TestAuth()
        {
            var username = User.Identity?.Name;
            return Ok($"Tebrikler {username}! Bu mesajı sadece giriş yapmış kişiler görebilir.");
        }
        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }
    }
}
