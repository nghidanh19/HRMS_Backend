using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace HRMS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IMongoCollection<Project> _projects;

        public ProjectController(IOptions<HRMSDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DatabaseName);
            _projects = db.GetCollection<Project>("Projects");
        }

        [HttpGet]
        public async Task<List<Project>> Get() =>
            await _projects.Find(_ => true).SortByDescending(x => x.EndDate).ToListAsync();

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var project = await _projects.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (project == null) return NotFound();
            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Project project)
        {
            project.Id = null;
            if (project.Tasks == null) project.Tasks = new List<ProjectTask>();

            project.Status = "Planning";

            await _projects.InsertOneAsync(project);
            return Ok(project);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Project updatedProject)
        {
            var update = Builders<Project>.Update
                .Set(x => x.Name, updatedProject.Name)
                .Set(x => x.EndDate, updatedProject.EndDate);

            var result = await _projects.UpdateOneAsync(x => x.Id == id, update);

            if (result.MatchedCount == 0) return NotFound();
            return Ok(new { message = "Project updated successfully!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _projects.DeleteOneAsync(x => x.Id == id);
            return NoContent();
        }

        private string CalculateStatus(List<ProjectTask> tasks)
        {
            if (tasks == null || tasks.Count == 0) return "Planning";
            if (tasks.All(t => t.IsCompleted)) return "Completed";   
            return "In Progress";                                     
        }

        [HttpPost("{id}/task")]
        public async Task<IActionResult> AddTask(string id, [FromBody] ProjectTask newTask)
        {
            var project = await _projects.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (project == null) return NotFound();

            if (project.Tasks == null) project.Tasks = new List<ProjectTask>();

            newTask.TaskId = Guid.NewGuid().ToString();
            newTask.IsCompleted = false;
            project.Tasks.Add(newTask);

            project.Status = CalculateStatus(project.Tasks);

            var update = Builders<Project>.Update
                .Set(x => x.Tasks, project.Tasks)
                .Set(x => x.Status, project.Status);

            await _projects.UpdateOneAsync(x => x.Id == id, update);
            return Ok(newTask);
        }

        [HttpPut("{id}/task/{taskId}")]
        public async Task<IActionResult> ToggleTask(string id, string taskId)
        {
            var project = await _projects.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (project == null) return NotFound();

            var task = project.Tasks.FirstOrDefault(t => t.TaskId == taskId);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                project.Status = CalculateStatus(project.Tasks);

                var update = Builders<Project>.Update
                    .Set(x => x.Tasks, project.Tasks)
                    .Set(x => x.Status, project.Status);

                await _projects.UpdateOneAsync(x => x.Id == id, update);
            }
            return Ok();
        }

        [HttpPut("{id}/task/{taskId}/update")]
        public async Task<IActionResult> UpdateTaskDetails(string id, string taskId, [FromBody] ProjectTask updatedInfo)
        {
            var filter = Builders<Project>.Filter.And(
                Builders<Project>.Filter.Eq(x => x.Id, id),
                Builders<Project>.Filter.ElemMatch(x => x.Tasks, t => t.TaskId == taskId)
            );

            var update = Builders<Project>.Update
                .Set("Tasks.$.Title", updatedInfo.Title)
                .Set("Tasks.$.AssignedTo", updatedInfo.AssignedTo);

            var result = await _projects.UpdateOneAsync(filter, update);

            if (result.MatchedCount == 0)
                return NotFound(new { message = "Project or Task not found" });

            return Ok(new { message = "Task details updated!" });
        }
    }
}