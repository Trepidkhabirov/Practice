using api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        if (user == null || user.Password != dto.Password)
        {
            return Unauthorized(new { message = "Неверный логин или пароль" });
        }

        return Ok(new
        {
            message = "Успешный вход!",
            token = "",
            user = new
            {
                user.Id,
                user.Login,
                user.FullName,
                role = user.Role.Name
            }
        });
    }

    [HttpGet("user/me")]
    public IActionResult me(int? id = 1)
    {
        var user = db.dispatchContext.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Id == (id ?? 1));

        if (user == null)
        {
            return NotFound(new { message = "Пользователь не найден" });
        }

        return Ok(new
        {
            id = user.Id,
            login = user.Login,
            fullName = user.FullName,
            role = user.Role.Name
        });
    }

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

        var exists = db.dispatchContext.Users.FirstOrDefault(u => u.Login == user.Login);
        if (exists != null)
        {
            return BadRequest("Такой логин уже есть!");
        }

        var role = db.dispatchContext.Roles.FirstOrDefault(r => r.Id == user.RoleId);
        if (role == null)
        {
            return BadRequest("Такой роли нет");
        }

        var newUser = new User
        {
            Login = user.Login,
            Password = user.Password,
            FullName = user.FullName,
            RoleId = user.RoleId
        };

        db.dispatchContext.Users.Add(newUser);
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