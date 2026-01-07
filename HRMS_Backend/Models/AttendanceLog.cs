using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HRMS_Backend.Models
{
    public class AttendanceLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public double WorkingHours { get; set; }
    }
}