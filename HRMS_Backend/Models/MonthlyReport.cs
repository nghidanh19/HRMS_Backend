public class MonthlyReport
{
    public string EmployeeName { get; set; }
    public string Department { get; set; }
    public int StandardDays { get; set; } = 26;
    public int WorkedDays { get; set; }
    public int OffDays { get; set; } 
    public string Note { get; set; }           
}