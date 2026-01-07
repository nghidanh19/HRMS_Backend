using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HRMS_Backend.Models
{
    public class Employee
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Department { get; set; } = null!; 
        public string Position { get; set; } = null!;
        public double BaseSalary { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
    }
}