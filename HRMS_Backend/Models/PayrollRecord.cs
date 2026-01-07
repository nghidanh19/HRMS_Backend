// File: Models/PayrollRecord.cs
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HRMS_Backend.Models
{
    public class PayrollRecord
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public int Month { get; set; }
        public int Year { get; set; }
        public double FinalSalary { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = "Paid";
    }

    public class PaymentRequest
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public double FinalSalary { get; set; }
    }
}