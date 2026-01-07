using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace HRMS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IMongoCollection<Employee> _employees;
        private readonly IMongoCollection<Project> _projects;

        public ReportController(IOptions<HRMSDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DatabaseName);
            _employees = db.GetCollection<Employee>("Employees");
            _projects = db.GetCollection<Project>("Projects");
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {

            var employees = await _employees.Find(_ => true).ToListAsync();
            double totalSalary = employees.Sum(x => x.BaseSalary);

            var deptStats = employees
                .GroupBy(x => x.Department)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .ToList();

            var projects = await _projects.Find(_ => true).ToListAsync();
            var projectStats = new
            {
                InProgress = projects.Count(x => x.Status == "In Progress"),
                Completed = projects.Count(x => x.Status == "Completed"),
                Planning = projects.Count(x => x.Status == "Planning"),
                OnHold = projects.Count(x => x.Status == "On Hold")
            };

            return Ok(new
            {
                TotalSalary = totalSalary,
                Departments = deptStats,
                Projects = projectStats
            });
        }
    }
}