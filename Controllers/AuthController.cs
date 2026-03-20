using Microsoft.AspNetCore.Mvc;
using WebApiJwtLab.DTO;
using WebApiJwtLab.Models;
using WebApiJwtLab.Services;
using WebApiJwtLab.Helpers;
using System.Security.Cryptography;
using System.Text;

namespace WebApiJwtLab.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    // Вспомогательный метод для хеширования пароля (SHA256)
    private string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    // Вспомогательный метод для проверки пароля
    private bool VerifyPassword(string password, string storedHash)
    {
        var hashOfInput = HashPassword(password);
        return hashOfInput == storedHash;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        if (UserStore.EmailExists(request.Email))
            return BadRequest("Пользователь с таким email уже зарегистрирован.");

        // Используем SHA256 вместо BCrypt
        string passwordHash = HashPassword(request.Password);

        var user = new User
        {
            Email = request.Email,
            PasswordHash = passwordHash,
            Name = request.Name
        };

        UserStore.Add(user);

        var token = JwtHelper.GenerateToken(user.Id.ToString(), user.Email, _config);

        var response = new AuthResponse
        {
            Token = token,
            Email = user.Email,
            ExpiresAt = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:ExpiryMinutes"]))
        };

        return Ok(response);
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = UserStore.GetByEmail(request.Email);
        if (user == null)
            return Unauthorized("Неверный email или пароль.");

        // Проверка пароля через SHA256
        if (!VerifyPassword(request.Password, user.PasswordHash))
            return Unauthorized("Неверный email или пароль.");

        var token = JwtHelper.GenerateToken(user.Id.ToString(), user.Email, _config);

        var response = new AuthResponse
        {
            Token = token,
            Email = user.Email,
            ExpiresAt = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:ExpiryMinutes"]))
        };

        return Ok(response);
    }
}