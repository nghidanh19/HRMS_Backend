using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace HRMS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalendarController : ControllerBase
    {
        private readonly IMongoCollection<Project> _projects;

        public CalendarController(IOptions<HRMSDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DatabaseName);
            _projects = db.GetCollection<Project>("Projects");
        }

        // GET: api/calendar/events
        [HttpGet("events")]
        public async Task<IActionResult> GetEvents()
        {
            var events = new List<object>();

            var projects = await _projects.Find(_ => true).ToListAsync();

            foreach (var p in projects)
            {
                if (p.EndDate == DateTime.MinValue) continue;

                var color = "#ffc107";
                if (p.Status == "Completed") color = "#198754"; 
                else if (p.Status == "Planning") color = "#0dcaf0"; 
                else if (p.Status == "On Hold") color = "#6c757d"; 

                events.Add(new
                {
                    id = p.Id,
                    title = $"Deadline: {p.Name}",
                    start = p.EndDate.ToString("yyyy-MM-dd"),
                    backgroundColor = color,
                    borderColor = color,
                    allDay = true,
                    url = "projects.html"
                });
            }


            events.Add(new { title = "New Year 2025", start = "2025-01-01", backgroundColor = "#dc3545", allDay = true });
            events.Add(new { title = "Tet Holiday", start = "2025-01-29", backgroundColor = "#dc3545", allDay = true });
            events.Add(new { title = "Reunification Day", start = "2025-04-30", backgroundColor = "#dc3545", allDay = true });
            events.Add(new { title = "National Day", start = "2025-09-02", backgroundColor = "#dc3545", allDay = true });

            events.Add(new { title = "Christmas Day", start = "2025-12-25", backgroundColor = "#dc3545", allDay = true });

            events.Add(new { title = "New Year 2026", start = "2026-01-01", backgroundColor = "#dc3545", allDay = true });
            events.Add(new { title = "Tet Holiday 2026", start = "2026-02-17", backgroundColor = "#dc3545", allDay = true });

            return Ok(events);
        }
    }
}