using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Shift_Scheduler.Models;
using ShiftScheduler.Core.Models;
using ShiftScheduler.Core.Services;

namespace ShiftScheduler.Tests
{
    // Testy!!!!!
    public class ScheduleServiceTests
    {
        // --- TEST 1: Limit etatu ---
        // Sprawdzamy, czy program nie przypisze pracownikowi więcej pracy, niż pozwala mu na to jego miesięczny etat.
        [Fact]
        public void GenerateSchedule_ShouldNotExceedMaxHours()
        {
            // 1. Dane do testu
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 1),
                EndDate = new DateTime(2026, 6, 2),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1,
                TargetGroupId = 1
            };

            var employees = new List<Employee>
            {
                // Dajemy pracownikowi limit tylko 8 godzin (1 dzień)
                new Employee { Id = 1, FirstName = "Jan", LastName = "Kowalski", GroupId = 1, MaxHoursPerMonth = 8 }
            };

            var availabilities = new List<Availability>
            {
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 1), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 2), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) }
            };

            // 2. Odpalamy nasz algorytm układający grafik
            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // 3. Sprawdzamy, czy wynik jest zgodny z oczekiwaniami
            // Powinna powstać tylko 1 zmiana
            Assert.Single(shifts);
            Assert.Equal(1, shifts[0].EmployeeId);
        }

        // --- TEST 2: Docinanie godzin ---
        // Sprawdzamy, czy program potrafi skrócić godziny w grafiku, jeśli pracownik zaznaczył, że przyjdzie na krócej.
        [Fact]
        public void GenerateSchedule_ShouldCutShiftToAvailabilityWindow()
        {
            // 1. Dane do testu
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 25),
                EndDate = new DateTime(2026, 6, 25),
                CompanyStartTime = new TimeSpan(8, 0, 0), // zimana 8:00 - 16:00
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1,
                TargetGroupId = 1
            };

            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "Anna", LastName = "Nowak", GroupId = 1, MaxHoursPerMonth = 160 }
            };

            var availabilities = new List<Availability>
            {
                // Ania wpisuje, że tego dnia może przyjść tylko na 4 godziny (od 10 do 14)
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 25), IsAvailable = true, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0) }
            };

            // 2. Odpalamy algorytm
            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // 3. Sprawdzamy wynik
            Assert.Single(shifts);
            // Program musiał sam dociąć godziny pracy Ani dokładnie do tego okienka
            Assert.Equal(new TimeSpan(10, 0, 0), shifts[0].StartTime);
            Assert.Equal(new TimeSpan(14, 0, 0), shifts[0].EndTime);
            Assert.Equal(4.0, shifts[0].DurationHours);
        }

        // --- TEST 3: Odpowiedni dział ---
        // Upewniamy się, że układając grafik np. dla Magazynu, program nie weźmie kogoś z innego działu.
        [Fact]
        public void GenerateSchedule_ShouldOnlyAssignFromTargetGroup()
        {
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 25),
                EndDate = new DateTime(2026, 6, 25),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 2,
                TargetGroupId = 2 // Generujemy grafik specjalnie tylko dla działu numer 2
            };

            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "Magazynier", LastName = "Testowy", GroupId = 1, MaxHoursPerMonth = 160 },
                new Employee { Id = 2, FirstName = "Frontowiec", LastName = "Testowy", GroupId = 2, MaxHoursPerMonth = 160 }
            };

            var availabilities = new List<Availability>
            {
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 25), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
                new Availability { EmployeeId = 2, Date = new DateTime(2026, 6, 25), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) }
            };

            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // Powinno dobrać tylko jedną osobę, bo ta druga jest z innego działu
            Assert.Single(shifts);
            Assert.Equal(2, shifts[0].EmployeeId);
        }

        // --- TEST 4: Maksymalna obsada ---
        // Sprawdzamy, czy program nie dobierze za dużo ludzi na jedną zmianę (nawet jak jest dużo chętnych).
        [Fact]
        public void GenerateSchedule_ShouldNotExceedRequiredEmployeesPerShift()
        {
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {

                StartDate = new DateTime(2026, 6, 25),
                EndDate = new DateTime(2026, 6, 25),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1, // Chcemy tylko 1 osobę na dany dzień
                TargetGroupId = 1
            };

            var employees = new List<Employee>
            {
                new Employee { Id = 1, GroupId = 1, MaxHoursPerMonth = 160 },
                new Employee { Id = 2, GroupId = 1, MaxHoursPerMonth = 160 }
            };


            var availabilities = new List<Availability>
            {
                // Obie osoby zgłaszają chęć do pracy
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 25), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
                new Availability { EmployeeId = 2, Date = new DateTime(2026, 6, 25), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) }
            };


            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // Program musi wybrać tylko jednego pracownika
            Assert.Single(shifts);
        }

        // --- TEST 5: Puste dane ---
        // Sprawdzamy, czy aplikacja się nie zawiesi (nie wywali błędu), jeśli każemy jej ułożyć grafik bez żadnych pracowników w bazie.
        [Fact]
        public void GenerateSchedule_ShouldReturnEmptyList_WhenInputsAreEmpty()
        {
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 25),
                EndDate = new DateTime(2026, 6, 25),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1,
                TargetGroupId = 1
            };

            // Dajemy całkowicie puste listy z danymi
            var employees = new List<Employee>();
            var availabilities = new List<Availability>();

            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // Program ma po prostu na spokojnie zwrócić pusty wynik, a nie wyrzucać błąd systemowy
            Assert.Empty(shifts);
        }

        // --- TEST 6: Sprawiedliwy podział godzin ---
        // Testujemy, czy algorytm próbuje rozdzielać dniówki po równo na wszystkie dostępne osoby.
        [Fact]
        public void GenerateSchedule_ShouldPrioritizeEmployeeWithFewerWorkedHours()
        {
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 1),
                EndDate = new DateTime(2026, 6, 2),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1, // Jedna osoba na dzień
                TargetGroupId = 1
            };

            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "Pracownik", LastName = "A", GroupId = 1, MaxHoursPerMonth = 160 },
                new Employee { Id = 2, FirstName = "Pracownik", LastName = "B", GroupId = 1, MaxHoursPerMonth = 160 }
            };

            var availabilities = new List<Availability>
            {
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 1), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
                new Availability { EmployeeId = 2, Date = new DateTime(2026, 6, 1), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 2), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
                new Availability { EmployeeId = 2, Date = new DateTime(2026, 6, 2), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) }
            };

            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // Skoro wygenerowaliśmy 2 dni, a każdy chce pracować, to program powinien dać po jednym dniu dla każdego pracownika
            Assert.Equal(2, shifts.Count);
            Assert.Contains(shifts, s => s.EmployeeId == 1);
            Assert.Contains(shifts, s => s.EmployeeId == 2);
        }

        // --- TEST 7: Omijanie osób niedostępnych ---
        // Sprawdzamy, czy program nie wpisze kogoś do grafiku, jeśli ten pracownik wyraźnie zaznaczył, że nie może pracować.
        [Fact]
        public void GenerateSchedule_ShouldNotAssignEmployee_WhenIsAvailableIsFalse()
        {
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 25),
                EndDate = new DateTime(2026, 6, 25),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1,
                TargetGroupId = 1
            };

            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "Jan", LastName = "Kowalski", GroupId = 1, MaxHoursPerMonth = 160 }
            };

            var availabilities = new List<Availability>
            {
                // Pracownik wpisuje, że NIE jest dostępny !!!
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 25), IsAvailable = false, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) }
            };

            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // Wynik musi być pusty, nie wolno mu dodać tej osoby do grafiku
            Assert.Empty(shifts);
        }


        // --- TEST 8: Blokada błędnych dat ---
        // Testujemy "odporność na głupotę" (pozamieniane daty; start z końcem)
        [Fact]
        public void GenerateSchedule_ShouldReturnEmptyList_WhenStartDateIsAfterEndDate()
        {
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 30), // Tu jest błąd - 30 czerwca to później niż 1 czerwca(no ba)
                EndDate = new DateTime(2026, 6, 1),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1,
                TargetGroupId = 1
            };

            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "Jan", LastName = "Kowalski", GroupId = 1, MaxHoursPerMonth = 160 }
            };

            var availabilities = new List<Availability>
            {
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 1), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) }
            };

            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // Program ma po prostu olać temat i zwrócić pusty wynik, a nie się wieszać
            Assert.Empty(shifts);
        }

        // --- TEST 9: Blokada zerowego etatu ---
        // Sprawdzamy, czy aplikacja ignoruje osoby, które mają na umowie 0 godzin.
        [Fact]
        public void GenerateSchedule_ShouldNotAssignEmployee_WhenMaxHoursIsZero()
        {
            var service = new ScheduleService();
            var config = new ScheduleConfig
            {
                StartDate = new DateTime(2026, 6, 25),
                EndDate = new DateTime(2026, 6, 25),
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = 1,
                TargetGroupId = 1
            };

            var employees = new List<Employee>
            {
                // Dajemy pracownikowi zero godzin w miesiącu
                new Employee { Id = 1, FirstName = "Jan", LastName = "Kowalski", GroupId = 1, MaxHoursPerMonth = 0 }
            };

            var availabilities = new List<Availability>
            {
                new Availability { EmployeeId = 1, Date = new DateTime(2026, 6, 25), IsAvailable = true, StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(16, 0, 0) }
            };

            var shifts = service.GenerateSchedule(config, employees, availabilities);

            // Nawet jak Jan ma chęci do pracy, system ma zablokować wygenerowanie zmiany
            Assert.Empty(shifts);
        }
    }
}

//KONEIC!!!!!!!!!!!!!!!!!
