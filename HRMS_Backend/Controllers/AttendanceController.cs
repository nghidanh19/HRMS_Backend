using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace HRMS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IMongoCollection<AttendanceLog> _logs;

        public AttendanceController(IOptions<HRMSDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DatabaseName);
            _logs = db.GetCollection<AttendanceLog>("Attendance");
        }

        // 1. Get attendance logs
        // GET /api/attendance?date=2025-12-20
        [HttpGet]
        public async Task<List<AttendanceLog>> GetLogsByDate([FromQuery] string? date)
        {
            DateTime targetDate;
            if (string.IsNullOrEmpty(date))
            {
                targetDate = DateTime.UtcNow.Date;
            }
            else
            {
                if (!DateTime.TryParse(date, out targetDate))
                {
                    targetDate = DateTime.UtcNow.Date;
                }
            }
            var nextDay = targetDate.AddDays(1);
            return await _logs.Find(x => x.CheckInTime >= targetDate && x.CheckInTime < nextDay)
                              .SortByDescending(x => x.CheckInTime)
                              .ToListAsync();
        }

        // 2. Handle CHECK-IN
        [HttpPost("checkin")]
        public async Task<IActionResult> CheckIn([FromBody] CheckInRequest req)
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);
            var exists = await _logs.Find(x =>
                x.EmployeeId == req.EmployeeId &&
                x.CheckInTime >= today &&
                x.CheckInTime < tomorrow).AnyAsync();

            if (exists) return BadRequest("❌ This employee has already checked in today!");

            var log = new AttendanceLog
            {
                EmployeeId = req.EmployeeId,
                EmployeeName = req.EmployeeName,
                CheckInTime = DateTime.UtcNow
            };

            await _logs.InsertOneAsync(log);
            return Ok(new { message = "Check-in successful!" });
        }

        // 3. Handle CHECK-OUT 
        [HttpPost("checkout")]
        public async Task<IActionResult> CheckOut([FromBody] string employeeId)
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);
            var log = await _logs.Find(x =>
                x.EmployeeId == employeeId &&
                x.CheckInTime >= today &&
                x.CheckInTime < tomorrow &&
                x.CheckOutTime == null
            ).FirstOrDefaultAsync();

            if (log == null)
            {
                return BadRequest("❌ Error: Employee has NOT checked in or already checked out!");
            }

            log.CheckOutTime = DateTime.UtcNow;

            TimeSpan duration = log.CheckOutTime.Value - log.CheckInTime;
            log.WorkingHours = Math.Round(duration.TotalHours, 2);

            await _logs.ReplaceOneAsync(x => x.Id == log.Id, log);

            return Ok(new { message = "Check-out successful!", worked = log.WorkingHours });
        }
    }

    public class CheckInRequest
    {
        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
    }
}