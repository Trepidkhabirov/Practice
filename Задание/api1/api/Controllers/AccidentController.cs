using api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api")]
public class AccidentController : ControllerBase
{
    private readonly EquipmentDispatchContext context;

    public AccidentController(EquipmentDispatchContext context)
    {
        this.context = context;
    }

    [HttpGet("accident/list")]
    public IActionResult accidentList(string? status, int? equipmentId, string? severity)
    {
        var query = context.Accidents.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(a => a.Status == status);
        }
        if (equipmentId != null)
        {
            query = query.Where(a => a.EquipmentId == equipmentId);
        }
        if (!string.IsNullOrWhiteSpace(severity))
        {
            query = query.Where(a => a.Severity == severity);
        }

        var list = query
            .OrderByDescending(a => a.RegisteredAt)
            .Select(a => new
            {
                a.Id,
                a.EquipmentId,
                equipmentCode = a.Equipment.Code,
                equipment = a.Equipment.Name,
                a.Description,
                a.Severity,
                a.Status,
                a.RegisteredAt,
                a.ClosedAt,
                registeredBy = a.RegisteredByNavigation.FullName
            })
            .ToList();
        return Ok(list);
    }

    [HttpPost("accident/add")]
    public IActionResult accidentAdd(AddAccidentDto dto)
    {
        if (dto == null || string.IsNullOrWhiteSpace(dto.Description))
        {
            return BadRequest(new { message = "Опишите аварию" });
        }

        string[] severities = { "Низкая", "Средняя", "Высокая", "Критическая" };
        if (!severities.Contains(dto.Severity))
        {
            return BadRequest(new { message = "Критичность: Низкая, Средняя, Высокая или Критическая" });
        }

        var item = context.Equipment.FirstOrDefault(e => e.Id == dto.EquipmentId);
        if (item == null)
        {
            return NotFound(new { message = "Оборудование не найдено" });
        }

        var open = context.Accidents
            .FirstOrDefault(a => a.EquipmentId == dto.EquipmentId && a.Status != "Устранена");
        if (open != null)
        {
            return BadRequest(new { message = "На этом оборудовании уже есть неустранённая авария" });
        }

        var accidentState = context.States.FirstOrDefault(s => s.Name == "Авария");
        if (accidentState == null)
        {
            return BadRequest(new { message = "В справочнике состояний нет «Авария»" });
        }

        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        int oldStateId = item.CurrentStateId;

        var accident = new Accident
        {
            EquipmentId = item.Id,
            Description = dto.Description,
            Severity = dto.Severity,
            Status = "Открыта",
            RegisteredAt = DateTime.Now,
            RegisteredBy = userId
        };
        context.Accidents.Add(accident);

        item.CurrentStateId = accidentState.Id;
        context.EventLogs.Add(new EventLog
        {
            EquipmentId = item.Id,
            EventType = "Авария зарегистрирована",
            OldStateId = oldStateId,
            NewStateId = accidentState.Id,
            Description = dto.Description,
            CreatedAt = DateTime.Now,
            UserId = userId
        });
        context.SaveChanges();
        return Ok(new { message = "Авария зарегистрирована", id = accident.Id });
    }

    [HttpPost("accident/status")]
    public IActionResult accidentStatus(AccidentStatusDto dto)
    {
        if (dto == null || (dto.Status != "В работе" && dto.Status != "Устранена"))
        {
            return BadRequest(new { message = "Статус может быть «В работе» или «Устранена»" });
        }

        var accident = context.Accidents.FirstOrDefault(a => a.Id == dto.Id);
        if (accident == null)
        {
            return NotFound(new { message = "Авария не найдена" });
        }

        if (accident.Status == "Устранена")
        {
            return BadRequest(new { message = "Авария уже устранена" });
        }

        if (accident.Status == dto.Status)
        {
            return BadRequest(new { message = "Авария уже в этом статусе" });
        }

        if (dto.Status == "В работе")
        {
            accident.Status = "В работе";
            context.SaveChanges();
            return Ok(new { message = "Авария взята в работу" });
        }

        var item = context.Equipment.FirstOrDefault(e => e.Id == accident.EquipmentId);
        var workState = context.States.FirstOrDefault(s => s.Name == "Работает");
        if (item == null || workState == null)
        {
            return BadRequest(new { message = "Не найдено оборудование или состояние «Работает»" });
        }

        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        int oldStateId = item.CurrentStateId;

        accident.Status = "Устранена";
        accident.ClosedAt = DateTime.Now;
        item.CurrentStateId = workState.Id;
        context.EventLogs.Add(new EventLog
        {
            EquipmentId = item.Id,
            EventType = "Авария закрыта",
            OldStateId = oldStateId,
            NewStateId = workState.Id,
            Description = string.IsNullOrWhiteSpace(dto.Comment) ? "Авария устранена" : dto.Comment,
            CreatedAt = DateTime.Now,
            UserId = userId
        });
        context.SaveChanges();
        return Ok(new { message = "Авария устранена, оборудование снова работает" });
    }
}

public class AddAccidentDto
{
    public int EquipmentId { get; set; }
    public string Description { get; set; }
    public string Severity { get; set; }
}

public class AccidentStatusDto
{
    public int Id { get; set; }
    public string Status { get; set; }
    public string? Comment { get; set; }
}