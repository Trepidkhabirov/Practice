using api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize(Roles = "Администратор")]
[ApiController]
[Route("api")]
public class AdminController : ControllerBase
{
    [HttpGet("role/list")]
    public IActionResult roles()
    {
        var list = db.dispatchContext.Roles
            .Select(r => new { r.Id, r.Name })
            .ToList();
        return Ok(list);
    }

    [HttpGet("user/list")]
    public IActionResult userList()
    {
        var list = db.dispatchContext.Users
            .OrderBy(u => u.Id)
            .Select(u => new { u.Id, u.Login, u.FullName, u.RoleId, role = u.Role.Name })
            .ToList();
        return Ok(list);
    }

    [HttpPost("user/update")]
    public IActionResult userUpdate(UpdateUserDto dto)
    {
        if (dto == null)
        {
            return BadRequest(new { message = "Нет данных для изменения" });
        }

        var user = db.dispatchContext.Users.FirstOrDefault(u => u.Id == dto.Id);
        if (user == null)
        {
            return NotFound(new { message = "Пользователь не найден" });
        }

        int currentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (dto.RoleId != null && dto.RoleId != user.RoleId)
        {
            if (dto.Id == currentId)
            {
                return BadRequest(new { message = "Нельзя менять роль самому себе" });
            }
            var role = db.dispatchContext.Roles.FirstOrDefault(r => r.Id == dto.RoleId);
            if (role == null)
            {
                return BadRequest(new { message = "Такой роли нет" });
            }
            user.RoleId = role.Id;
        }

        if (!string.IsNullOrWhiteSpace(dto.FullName))
        {
            user.FullName = dto.FullName;
        }

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            if (dto.Password.Length < 4)
            {
                return BadRequest(new { message = "Пароль должен быть не короче 4 символов" });
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }

        db.dispatchContext.SaveChanges();
        return Ok(new { message = "Пользователь обновлён" });
    }

    [HttpPost("user/delete")]
    public IActionResult userDelete(int id)
    {
        int currentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (id == currentId)
        {
            return BadRequest(new { message = "Нельзя удалить самого себя" });
        }

        var user = db.dispatchContext.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound(new { message = "Пользователь не найден" });
        }

        var log = db.dispatchContext.EventLogs.FirstOrDefault(l => l.UserId == id);
        var accident = db.dispatchContext.Accidents.FirstOrDefault(a => a.RegisteredBy == id);
        if (log != null || accident != null)
        {
            return BadRequest(new { message = "У пользователя есть записи в журнале или авариях, удалить нельзя" });
        }

        db.dispatchContext.Users.Remove(user);
        db.dispatchContext.SaveChanges();
        return Ok(new { message = "Пользователь удалён" });
    }

    [HttpPost("equipment/add")]
    public IActionResult equipmentAdd(EquipmentDto dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.Code)
            || string.IsNullOrWhiteSpace(dto.Name)
            || string.IsNullOrWhiteSpace(dto.Location))
        {
            return BadRequest(new { message = "Заполните код, название и место установки" });
        }

        if (dto.Code.Length > 30 || dto.Name.Length > 150 || dto.Location.Length > 150)
        {
            return BadRequest(new { message = "Слишком длинное значение (код до 30, название и место до 150 символов)" });
        }

        var same = db.dispatchContext.Equipment.FirstOrDefault(e => e.Code == dto.Code);
        if (same != null)
        {
            return BadRequest(new { message = "Оборудование с таким кодом уже есть" });
        }

        var workState = db.dispatchContext.States.FirstOrDefault(s => s.Name == "Работает");
        if (workState == null)
        {
            return BadRequest(new { message = "В справочнике состояний нет «Работает»" });
        }

        var item = new Equipment
        {
            Code = dto.Code,
            Name = dto.Name,
            Location = dto.Location,
            CurrentStateId = workState.Id
        };
        db.dispatchContext.Equipment.Add(item);
        db.dispatchContext.SaveChanges();
        return Ok(new { message = "Оборудование добавлено", id = item.Id });
    }

    [HttpPost("equipment/update")]
    public IActionResult equipmentUpdate(EquipmentDto dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.Code)
            || string.IsNullOrWhiteSpace(dto.Name)
            || string.IsNullOrWhiteSpace(dto.Location))
        {
            return BadRequest(new { message = "Заполните код, название и место установки" });
        }

        if (dto.Code.Length > 30 || dto.Name.Length > 150 || dto.Location.Length > 150)
        {
            return BadRequest(new { message = "Слишком длинное значение (код до 30, название и место до 150 символов)" });
        }

        var item = db.dispatchContext.Equipment.FirstOrDefault(e => e.Id == dto.Id);
        if (item == null)
        {
            return NotFound(new { message = "Оборудование не найдено" });
        }

        var same = db.dispatchContext.Equipment.FirstOrDefault(e => e.Code == dto.Code && e.Id != dto.Id);
        if (same != null)
        {
            return BadRequest(new { message = "Оборудование с таким кодом уже есть" });
        }

        item.Code = dto.Code;
        item.Name = dto.Name;
        item.Location = dto.Location;
        db.dispatchContext.SaveChanges();
        return Ok(new { message = "Оборудование обновлено" });
    }

    [HttpPost("equipment/delete")]
    public IActionResult equipmentDelete(int id)
    {
        var item = db.dispatchContext.Equipment.FirstOrDefault(e => e.Id == id);
        if (item == null)
        {
            return NotFound(new { message = "Оборудование не найдено" });
        }

        var accident = db.dispatchContext.Accidents.FirstOrDefault(a => a.EquipmentId == id);
        var log = db.dispatchContext.EventLogs.FirstOrDefault(l => l.EquipmentId == id);
        if (accident != null || log != null)
        {
            return BadRequest(new { message = "У оборудования есть аварии или записи в журнале, удалить нельзя" });
        }

        db.dispatchContext.Equipment.Remove(item);
        db.dispatchContext.SaveChanges();
        return Ok(new { message = "Оборудование удалено" });
    }
}

public class UpdateUserDto
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public int? RoleId { get; set; }
    public string? Password { get; set; }
}

public class EquipmentDto
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
}