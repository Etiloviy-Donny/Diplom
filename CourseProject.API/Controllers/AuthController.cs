using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CourseProject.API.Data;
using CourseProject.Shared.Constants;
using CourseProject.Shared.DTOs.Auth;
using CourseProject.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CourseProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            // ✅ Исправлено: Include Role, а не IdRole
            var user = await _context.Users
                .Include(u => u.Role)  // ← Навигационное свойство
                .FirstOrDefaultAsync(u =>
                    u.UserLogin == dto.Login &&
                    u.UserPassword == dto.Password);

            if (user == null)
                return Unauthorized(new { message = "Неверный логин или пароль" });

            var token = GenerateJwtToken(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                FullName = user.FullName,
                // ✅ Исправлено: Role.RoleName вместо user.RoleName
                Role = user.Role?.RoleName ?? "Зарегистрированый пользователь",
                UserId = user.IdUser
            });
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.UserLogin == dto.Login))
                return Conflict(new { message = "Пользователь с таким логином уже существует" });

            var clientRole = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.RoleName.Contains("пользователь") ||
                    r.RoleName.Contains("client") ||
                    r.RoleName == "Клиент");

            var user = new User
            {
                UserLogin = dto.Login,
                UserPassword = dto.Password,
                UserSurname = dto.Surname,
                UserName = dto.Name,
                UserPatronymic = dto.Patronymic,
                TelephoneNumber = dto.Phone,
                IdRole = clientRole?.IdRole ?? AppRoles.GetRoleId(AppRoles.Client)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Регистрация успешна" });
        }

        private string GenerateJwtToken(User user)
        {
            var roleName = user.Role?.RoleName ?? "Зарегистрированый пользователь";

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, roleName),
                new Claim("login", user.UserLogin)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}