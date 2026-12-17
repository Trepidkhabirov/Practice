using api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api")]
public class EquipmentController : ControllerBase
{
    private readonly EquipmentDispatchContext context;

    public EquipmentController(EquipmentDispatchContext context)
    {
        this.context = context;
    }

    [HttpGet("states/list")]
    public IActionResult states()
    {
        var list = context.States
            .Select(s => new { s.Id, s.Name })
            .ToList();
        return Ok(list);
    }

    [HttpGet("equipment/list")]
    public IActionResult equipmentList(int? stateId, string? search, string? location)
    {
        var query = context.Equipment.AsQueryable();

        if (stateId != null)
        {
            query = query.Where(e => e.CurrentStateId == stateId);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e => e.Name.Contains(search) || e.Code.Contains(search));
        }
        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(e => e.Location.Contains(location));
        }

        var list = query
            .OrderBy(e => e.Code)
            .Select(e => new
            {
                e.Id,
                e.Code,
                e.Name,
                e.Location,
                stateId = e.CurrentStateId,
                state = e.CurrentState.Name
            })
            .ToList();
        return Ok(list);
    }

    [HttpGet("equipment/get")]
    public IActionResult equipmentById(int id)
    {
        var item = context.Equipment
            .Where(e => e.Id == id)
            .Select(e => new
            {
                e.Id,
                e.Code,
                e.Name,
                e.Location,
                stateId = e.CurrentStateId,
                state = e.CurrentState.Name,
                accidents = e.Accidents
                    .OrderByDescending(a => a.RegisteredAt)
                    .Select(a => new { a.Id, a.Description, a.Severity, a.Status, a.RegisteredAt, a.ClosedAt })
                    .ToList(),
                events = e.EventLogs
                    .OrderByDescending(l => l.CreatedAt)
                    .Take(20)
                    .Select(l => new
                    {
                        l.Id,
                        l.EventType,
                        oldState = l.OldState == null ? null : l.OldState.Name,
                        newState = l.NewState == null ? null : l.NewState.Name,
                        l.Description,
                        l.CreatedAt,
                        user = l.User.FullName
                    })
                    .ToList()
            })
            .FirstOrDefault();

        if (item == null)
        {
            return NotFound(new { message = "Оборудование не найдено" });
        }
        return Ok(item);
    }

    [HttpPost("equipment/changestate")]
    public IActionResult changeState(ChangeStateDto dto)
    {
        if (dto == null)
        {
            return BadRequest(new { message = "Укажите оборудование и новое состояние" });
        }

        var item = context.Equipment.FirstOrDefault(e => e.Id == dto.Id);
        if (item == null)
        {
            return NotFound(new { message = "Оборудование не найдено" });
        }

        var newState = context.States.FirstOrDefault(s => s.Id == dto.StateId);
        if (newState == null)
        {
            return BadRequest(new { message = "Такого состояния нет" });
        }

        if (item.CurrentStateId == newState.Id)
        {
            return BadRequest(new { message = "Оборудование уже в этом состоянии" });
        }

        if (newState.Name == "Авария")
        {
            return BadRequest(new { message = "Состояние «Авария» ставится через регистрацию аварии" });
        }

        var openAccident = context.Accidents
            .FirstOrDefault(a => a.EquipmentId == dto.Id && a.Status != "Устранена");
        if (openAccident != null)
        {
            return BadRequest(new { message = "Есть неустранённая авария. Сначала закройте её" });
        }

        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        int oldStateId = item.CurrentStateId;

        item.CurrentStateId = newState.Id;
        context.EventLogs.Add(new EventLog
        {
            EquipmentId = item.Id,
            EventType = "Смена состояния",
            OldStateId = oldStateId,
            NewStateId = newState.Id,
            Description = dto.Description,
            CreatedAt = DateTime.Now,
            UserId = userId
        });
        context.SaveChanges();
        return Ok(new { message = "Состояние изменено", state = newState.Name });
    }
}

public class ChangeStateDto
{
    public int Id { get; set; }
    public int StateId { get; set; }
    public string? Description { get; set; }
}