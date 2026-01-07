using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace HRMS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IMongoCollection<Employee> _employees;

        public EmployeeController(IOptions<HRMSDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DatabaseName);
            string collectionName = settings.Value.CollectionName ?? "Employees";
            _employees = db.GetCollection<Employee>(collectionName);
        }

        // 1. Take list
        [HttpGet]
        public async Task<List<Employee>> Get([FromQuery] string? search, [FromQuery] string? department)
        {
            var builder = Builders<Employee>.Filter;
            var filter = builder.Empty;

            if (!string.IsNullOrEmpty(search))
                filter &= builder.Regex("FullName", new BsonRegularExpression(search, "i"));

            if (!string.IsNullOrEmpty(department))
                filter &= builder.Eq("Department", department);

            return await _employees.Find(filter).ToListAsync();
        }

        // 2. Take 1
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> Get(string id)
        {
            var emp = await _employees.Find(x => x.Id == id).FirstOrDefaultAsync();
            return emp is null ? NotFound() : emp;
        }

        // 3. Add
        [HttpPost]
        public async Task<IActionResult> Create(Employee newEmployee)
        {
            await _employees.InsertOneAsync(newEmployee);
            return CreatedAtAction(nameof(Get), new { id = newEmployee.Id }, newEmployee);
        }

        // 4. Update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Employee updatedEmployee)
        {
            updatedEmployee.Id = id;
            await _employees.ReplaceOneAsync(x => x.Id == id, updatedEmployee);
            return NoContent();
        }

        // 5. Xóa
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _employees.DeleteOneAsync(x => x.Id == id);
            return NoContent();
        }
    }
}