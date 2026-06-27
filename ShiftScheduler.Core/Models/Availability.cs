using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shift_Scheduler.Models
{
    // dostępność pracownika w konkretnym dniu
    public class Availability
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }

        // Konkretny dzień
        public DateTime Date { get; set; }

        // Czy pracownik jest dostępny
        public bool IsAvailable { get; set; }

        // Godzina rozpoczęcia dostępności (np. 08:00)
        public TimeSpan StartTime { get; set; }

        // Godzina zakończenia dostępności (np. 16:00)
        public TimeSpan EndTime { get; set; }
    }
}