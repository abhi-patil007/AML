using Aml.Api.Data;
using Aml.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aml.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertsController : ControllerBase
{
    private readonly AmlDbContext _db;

    public AlertsController(AmlDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AmlAlert>>> GetAlerts()
    {
        var alerts = await _db.AmlAlerts
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(50)
            .ToListAsync();
        return Ok(alerts);
    }
}