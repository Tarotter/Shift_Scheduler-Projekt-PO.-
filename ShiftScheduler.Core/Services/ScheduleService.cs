using Shift_Scheduler.Models;
using ShiftScheduler.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShiftScheduler.Core.Services
{
    // klasa do generowania gotowego grafiku 

    public class ScheduleService
    {
        public List<Shift> GenerateSchedule(ScheduleConfig config, List<Employee> employees, List<Availability> availabilities)
        {
            // pustą listę, do której beda wrzucane gotowe zmiany
            List<Shift> generatedShifts = new List<Shift>();

            // licznik ,(ile godzin każdy już przepracował w tym miesiącu)
            Dictionary<int, double> workedHours = new Dictionary<int, double>();

            foreach (var emp in employees)
            {
                workedHours[emp.Id] = 0; //zero godzin na start(może potem dodam jakieś uwzględnianie nagdgodzin czy coś)
            }

            // wybieraym tylko dany dział
            var groupEmployees = employees.Where(e => e.GroupId == config.TargetGroupId).ToList();

            // Pętla: dzień po dniu (od daty startu do daty końca)
            for (DateTime currentDate = config.StartDate; currentDate <= config.EndDate; currentDate = currentDate.AddDays(1))
            {
                // Wyciągamy tylko te osoby które tego konkretnego dnia sa dostępne
                var availableToday = availabilities
                    .Where(a => a.Date.Date == currentDate.Date && a.IsAvailable)
                    .ToList();

                List<Employee> candidates = new List<Employee>();

                // peta - sprawdzamy każdego chętnego na dany dzień
                foreach (var availability in availableToday)
                {
                    // sprawdzamy dział
                    var employee = groupEmployees.FirstOrDefault(e => e.Id == availability.EmployeeId);

                    if (employee != null)
                    {
 
                        // godzinę rozpoczęcia - bierzemy tę późniejszą (albo start zmiany, albo przyjście pracownika)
                        TimeSpan actualStart = availability.StartTime > config.CompanyStartTime ? availability.StartTime : config.CompanyStartTime;

                        // godzinę zakończenia - bierzemy tę wcześniejszą (albo zkoneic zmiany, albo wyjście pracownika)
                        TimeSpan actualEnd = availability.EndTime < config.CompanyEndTime ? availability.EndTime : config.CompanyEndTime;

                        // Liczymy ile z tego wyjdzie łącznie godzin
                        double shiftHours = (actualEnd - actualStart).TotalHours;

                        // Akceptujemy pracownika tylko jeśli w ogóle może pracować (> 0 h) 
                        // i jeśli ta zmiana nie sprawi że przekroczy swój etat
                        if (shiftHours > 0)
                        {
                            double currentHours = workedHours[employee.Id];
                            if (currentHours + shiftHours <= employee.MaxHoursPerMonth)
                            {
                                candidates.Add(employee); // dodanie do listy "kandydatów" na ten dzień
                            }
                        }
                    }
                }

                // segregacja kandydatów: ci co mają najmniej przepracowanych godzin idą na początek
                candidates = candidates.OrderBy(e => workedHours[e.Id]).ToList();

                // rzodawanie zmian zmiany wybranym kandydatom
                int assignedToday = 0;
                foreach (var candidate in candidates)
                {
                    // Jeśli dość pracowników - dalej
                    if (assignedToday >= config.RequiredEmployeesPerShift) break;


                    var empAvail = availableToday.First(a => a.EmployeeId == candidate.Id);

                    TimeSpan actualStart = empAvail.StartTime > config.CompanyStartTime ? empAvail.StartTime : config.CompanyStartTime;
                    TimeSpan actualEnd = empAvail.EndTime < config.CompanyEndTime ? empAvail.EndTime : config.CompanyEndTime;
                    double shiftHours = (actualEnd - actualStart).TotalHours;

                    // tworzenie gotowej zmiany + zapisanie jej
                    Shift newShift = new Shift
                    {
                        EmployeeId = candidate.Id,
                        EmployeeName = candidate.FullName,
                        Date = currentDate,
                        StartTime = actualStart, // start 
                        EndTime = actualEnd      //  koniec 
                    };

                    generatedShifts.Add(newShift); // dodanie do grafiku
                    workedHours[candidate.Id] += shiftHours; // aktluaziacj aprzprawcowawnych godzin
                    assignedToday++; // lciznik pracowników na dnay dzien
                }
            }

            
            return generatedShifts;
        }
    }
}