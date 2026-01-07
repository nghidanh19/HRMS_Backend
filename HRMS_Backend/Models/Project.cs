using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HRMS_Backend.Models
{
    public class Project
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "In Progress";

        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }

    public class ProjectTask
    {
        public string TaskId { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = null!;
        public string? AssignedTo { get; set; }
        public bool IsCompleted { get; set; } = false;
    }
}