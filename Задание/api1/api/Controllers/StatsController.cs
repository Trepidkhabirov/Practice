using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api")]
public class StatsController : ControllerBase
{
    [HttpGet("stats/get")]
    public IActionResult stats()
    {
        var byState = db.dispatchContext.States
            .OrderBy(s => s.Id)
            .Select(s => new { stateId = s.Id, state = s.Name, count = s.Equipment.Count() })
            .ToList();

        int total = db.dispatchContext.Equipment.Count();
        int openTotal = db.dispatchContext.Accidents.Count(a => a.Status != "Устранена");

        var openBySeverity = db.dispatchContext.Accidents
            .Where(a => a.Status != "Устранена")
            .GroupBy(a => a.Severity)
            .Select(g => new { severity = g.Key, count = g.Count() })
            .ToList();

        var lastEvents = db.dispatchContext.EventLogs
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