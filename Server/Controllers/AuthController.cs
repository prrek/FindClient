using BCrypt.Net;  // ← Пакет для хеширования
using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Data;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private const string SecretKey = "my_super_secret_key_csharp_12345";

    public AuthController(AppDbContext db) => _db = db;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] AuthRequest req)
    {
        // Проверка: существует ли пользователь
        if (await _db.Users.AnyAsync(u => u.Username == req.Username))
            return Conflict(new { message = "Пользователь существует" });

        // 🔐 ХЕШИРОВАНИЕ ПАРОЛЯ ПЕРЕД СОХРАНЕНИЕМ
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(req.Password);
        
        _db.Users.Add(new UserEntity 
        { 
            Username = req.Username, 
            Password = hashedPassword  // Сохраняем хеш, а не пароль
        });
        
        await _db.SaveChangesAsync();
        return Ok(new { message = "Регистрация успешна" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest req)
    {
        // 🔐 ПРОВЕРКА ПАРОЛЯ ЧЕРЕЗ ХЕШ
        // 1. Сначала ищем пользователя по имени
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        
        // 2. Если не найден ИЛИ пароль не совпадает с хешем → ошибка
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
            return Unauthorized(new { message = "Неверные данные" });

        // Генерация JWT токена (без изменений)
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(SecretKey);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] 
            { 
                new Claim(ClaimTypes.Name, req.Username) 
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), 
                SecurityAlgorithms.HmacSha256Signature)
        };
        
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return Ok(new { token = tokenHandler.WriteToken(token) });
    }
}