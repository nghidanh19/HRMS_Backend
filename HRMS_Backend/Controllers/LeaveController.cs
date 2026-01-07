using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace HRMS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveController : ControllerBase
    {
        private readonly IMongoCollection<LeaveRequest> _leaves;

        public LeaveController(IOptions<HRMSDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DatabaseName);
            _leaves = db.GetCollection<LeaveRequest>("LeaveRequests");
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequest([FromBody] LeaveRequest request)
        {
            request.Status = "Pending";
            await _leaves.InsertOneAsync(request);
            return Ok(new { message = "Leave request submitted!" });
        }

        [HttpGet]
        public async Task<List<LeaveRequest>> GetAll()
        {
            return await _leaves.Find(_ => true).ToListAsync();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] string status)
        {
            var update = Builders<LeaveRequest>.Update.Set(x => x.Status, status);
            await _leaves.UpdateOneAsync(x => x.Id == id, update);
            return Ok(new { message = "Status updated!" });
        }
    }
}