using System.Text.Json.Serialization;

namespace Shift_Scheduler.Models
{

    // role rpzypsaien na sztywno(bo sie psuło kurdeee)
    public enum UserRole
    {
        Manager = 0,
        Employee = 1
    }

    public class Employee
    {
        //  dane pracownika
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public UserRole Role { get; set; }

        // wymair etatu 
        public double FTE { get; set; }

        // numer ID działu
        public int GroupId { get; set; }

        // limit godzin na miesiąc
        public double MaxHoursPerMonth { get; set; }


        // znacznik [JsonIgnore] - plik sie nie zapisuje na dysku
        // zmienne tymczoasowe

        [JsonIgnore]
        public string FullName => $"{FirstName} {LastName}";

        [JsonIgnore]
        public string DisplayRoleName => $"{FullName} ({Role})";

        // "fancy" nazwa działu np. magazyn
        [JsonIgnore]
        public string DisplayGroupName { get; set; }

        //przlicznanie etatu na godziny(sztyno cały etat - 160h)
        public void CalculateMaxHours()
        {
            MaxHoursPerMonth = FTE * 160;
        }
    }
}