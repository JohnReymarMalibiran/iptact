using System;

namespace IPT101_Activity
{
    public class EmployeeRecord
    {
        // Encapsulation: Properties to store record info
        public string EmployeeNumber { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string OfficeLocation { get; set; } = string.Empty;
        
        // Time details
        public DateTime TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }
        
        public double TotalHours { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}