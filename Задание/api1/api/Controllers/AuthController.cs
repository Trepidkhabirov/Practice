using api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    [HttpPost("user/auth")]
    public IActionResult auth([FromBody] LoginDto dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest(new { message = "Введите логин и пароль" });
        }

        var user = db.dispatchContext.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Login == dto.Login);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Неверный логин или пароль" });
        }

        return Ok(new
        {
            message = "Успешный вход!",
            token = Jwt.Create(user),
            user = new
            {
                user.Id,
                user.Login,
                user.FullName,
                role = user.Role.Name
            }
        });
    }

    [Authorize]
    [HttpGet("user/me")]
    public IActionResult me()
    {
        return Ok(new
        {
            id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            login = User.Identity?.Name,
            fullName = User.FindFirstValue("full_name"),
            role = User.FindFirstValue(ClaimTypes.Role)
        });
    }

    [Authorize(Roles = "Администратор")]
    [HttpPost("user/register")]
    public IActionResult Register(RegisterDto user)
    {
        if (user == null || string.IsNullOrWhiteSpace(user.Login)
            || string.IsNullOrWhiteSpace(user.Password)
            || string.IsNullOrWhiteSpace(user.FullName))
        {
            return BadRequest("Заполните логин, пароль и ФИО");
        }

        if (user.Password.Length < 4)
        {
            return BadRequest("Пароль должен быть не короче 4 символов");
        }

        var users = db.dispatchContext.Users.FirstOrDefault(u => u.Login == user.Login);
        if (users != null)
        {
            return BadRequest("Такой логин уже есть!");
        }

        var role = db.dispatchContext.Roles.FirstOrDefault(r => r.Id == user.RoleId);
        if (role == null)
        {
            return BadRequest("Такой роли нет");
        }

        var newuser = new User
        {
            Login = user.Login,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password),
            FullName = user.FullName,
            RoleId = user.RoleId
        };
        db.dispatchContext.Users.Add(newuser);
        db.dispatchContext.SaveChanges();
        return Ok("Пользователь создан!");
    }
}

public class LoginDto
{
    public string Login { get; set; }
    public string Password { get; set; }
}

public class RegisterDto
{
    public string Login { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
    public int RoleId { get; set; }
}