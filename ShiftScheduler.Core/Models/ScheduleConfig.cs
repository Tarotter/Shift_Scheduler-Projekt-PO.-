using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shift_Scheduler.Models
{

    // parametry ustalanego grafiku
    public class ScheduleConfig
    {
        // zakres dat grafikku
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // godziny zmainy
        public TimeSpan CompanyStartTime { get; set; }
        public TimeSpan CompanyEndTime { get; set; }

        // długosć zmiany
        public int ShiftLengthHours { get; set; }

        // min . pracowników
        public int RequiredEmployeesPerShift { get; set; }

        // identyfikator grupoy
        public int TargetGroupId { get; set; }
    }
}