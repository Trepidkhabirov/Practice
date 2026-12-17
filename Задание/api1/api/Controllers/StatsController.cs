using api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api")]
public class StatsController : ControllerBase
{
    private readonly EquipmentDispatchContext context;

    public StatsController(EquipmentDispatchContext context)
    {
        this.context = context;
    }

    [HttpGet("stats/get")]
    public IActionResult stats()
    {
        var byState = context.States
            .OrderBy(s => s.Id)
            .Select(s => new { stateId = s.Id, state = s.Name, count = s.Equipment.Count() })
            .ToList();

        int total = context.Equipment.Count();
        int openTotal = context.Accidents.Count(a => a.Status != "Устранена");

        var openBySeverity = context.Accidents
            .Where(a => a.Status != "Устранена")
            .GroupBy(a => a.Severity)
            .Select(g => new { severity = g.Key, count = g.Count() })
            .ToList();

        var lastEvents = context.EventLogs
            .OrderByDescending(l => l.CreatedAt)
            .Take(5)
            .Select(l => new
            {
                l.Id,
                equipment = l.Equipment.Name,
                l.EventType,
                l.CreatedAt,
                user = l.User.FullName
            })
            .ToList();

        return Ok(new
        {
            totalEquipment = total,
            byState = byState,
            openAccidentsTotal = openTotal,
            openAccidentsBySeverity = openBySeverity,
            lastEvents = lastEvents
        });
    }
}