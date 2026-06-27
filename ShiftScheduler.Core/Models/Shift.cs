using System;

namespace Shift_Scheduler.Models
{
    public class Shift
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }


        public string EmployeeName { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public double DurationHours => (EndTime - StartTime).TotalHours;
    }
}