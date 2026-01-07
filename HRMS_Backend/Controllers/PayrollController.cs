using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace HRMS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PayrollController : ControllerBase
    {
        private readonly IMongoCollection<AttendanceLog> _attendance;
        private readonly IMongoCollection<Employee> _employees;
        private readonly IMongoCollection<PayrollRecord> _payrollHistory;

        public PayrollController(IOptions<HRMSDatabaseSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var db = client.GetDatabase(settings.Value.DatabaseName);

            _attendance = db.GetCollection<AttendanceLog>("Attendance");
            _employees = db.GetCollection<Employee>("Employees");
            _payrollHistory = db.GetCollection<PayrollRecord>("PayrollHistory");
        }

        [HttpGet("calculate/{month}/{year}")]
        public async Task<IActionResult> CalculatePayroll(int month, int year)
        {

            var employees = await _employees.Find(_ => true).ToListAsync();

            var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1);

            var logs = await _attendance.Find(x => x.CheckInTime >= startDate && x.CheckInTime < endDate).ToListAsync();

            var paidRecords = await _payrollHistory.Find(x => x.Month == month && x.Year == year).ToListAsync();

            var payrollList = new List<object>();

            foreach (var emp in employees)
            {

                var empLogs = logs.Where(x => x.EmployeeId == emp.Id).ToList();


                double totalWorkDays = empLogs.Select(x => x.CheckInTime.Date).Distinct().Count();

                double dailyWage = emp.BaseSalary / 22;
                double actualSalary = dailyWage * totalWorkDays;

                double deduction = totalWorkDays < 10 && totalWorkDays > 0 ? 50 : 0;

                double finalSalary = Math.Round(Math.Max(0, actualSalary - deduction), 2);

                var isPaid = paidRecords.Any(p => p.EmployeeId == emp.Id);
                string status = isPaid ? "Paid" : "Pending";

                payrollList.Add(new
                {
                    EmployeeId = emp.Id,
                    Name = emp.FullName,
                    Department = emp.Department ?? "Unassigned",
                    BaseSalary = emp.BaseSalary,
                    WorkDays = totalWorkDays,
                    LeaveDays = 0,
                    Deduction = deduction,
                    FinalSalary = finalSalary,
                    Status = status
                });
            }

            return Ok(payrollList);
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmPayment([FromBody] PaymentRequest req)
        {

            var existingRecord = await _payrollHistory.Find(x =>
                x.EmployeeId == req.EmployeeId &&
                x.Month == req.Month &&
                x.Year == req.Year
            ).FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                return BadRequest(new { message = "Employee already paid for this month." });
            }

            var record = new PayrollRecord
            {
                EmployeeId = req.EmployeeId,
                EmployeeName = req.EmployeeName,
                Month = req.Month,
                Year = req.Year,
                FinalSalary = req.FinalSalary,
                PaymentDate = DateTime.UtcNow,
                Status = "Paid"
            };

            await _payrollHistory.InsertOneAsync(record);

            return Ok(new { message = "Payment confirmed successfully" });
        }
    }
}