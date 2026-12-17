using api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api")]
public class EventLogController : ControllerBase
{
    private readonly EquipmentDispatchContext context;

    public EventLogController(EquipmentDispatchContext context)
    {
        this.context = context;
    }

    [HttpGet("event/list")]
    public IActionResult eventList(DateTime? dateFrom, DateTime? dateTo, int? equipmentId,
                                   string? eventType, int? userId, int limit = 200)
    {
        if (limit < 1)
        {
            limit = 1;
        }
        if (limit > 500)
        {
            limit = 500;
        }

        var query = context.EventLogs.AsQueryable();

        if (dateFrom != null)
        {
            query = query.Where(l => l.CreatedAt >= dateFrom.Value.Date);
        }
        if (dateTo != null)
        {
            query = query.Where(l => l.CreatedAt < dateTo.Value.Date.AddDays(1));
        }
        if (equipmentId != null)
        {
            query = query.Where(l => l.EquipmentId == equipmentId);
        }
        if (!string.IsNullOrWhiteSpace(eventType))
        {
            query = query.Where(l => l.EventType == eventType);
        }
        if (userId != null)
        {
            query = query.Where(l => l.UserId == userId);
        }

        var list = query
            .OrderByDescending(l => l.CreatedAt)
            .Take(limit)
            .Select(l => new
            {
                l.Id,
                l.EquipmentId,
                equipmentCode = l.Equipment.Code,
                equipment = l.Equipment.Name,
                l.EventType,
                oldState = l.OldState == null ? null : l.OldState.Name,
                newState = l.NewState == null ? null : l.NewState.Name,
                l.Description,
                l.CreatedAt,
                l.UserId,
                user = l.User.FullName
            })
            .ToList();
        return Ok(list);
    }
}