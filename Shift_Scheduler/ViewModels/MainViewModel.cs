using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.UI.Xaml;
using Shift_Scheduler.Models;
using ShiftScheduler.Core.Models;
using ShiftScheduler.Core.Services;
using ShiftScheduler.Helpers;

namespace ShiftScheduler.ViewModels
{
    // Tu będzie wszytko (ola boga) Więc opisujemy ładnie!!!!

    public class DailySchedule
    {
        public DateTime Date { get; set; }
        public string DateText => Date.ToString("dd.MM.yyyy"); // Ładnie sformatowana data
        public string InfoText { get; set; } // np. "2 osoby"
        public string EmployeesText { get; set; } // Zlepiony tekst z imionami i godzinami
        public string DisplayText => $"{DateText} - {InfoText} -> {EmployeesText}"; // Całość do wyświetlenia w jednym wierszu
    }


    // Dziedziczy po ViewModelBase, żeby móc automatycznie odświeżać ekran.
    public class MainViewModel : ViewModelBase
    {
        private readonly DataService _dataService;
        private readonly ScheduleService _scheduleService;

        // Główne listy danych podpięte pod ekrany aplikacji
        public ObservableCollection<Employee> Employees { get; set; }
        public ObservableCollection<Availability> AllAvailabilities { get; set; }
        public ObservableCollection<Availability> CurrentUserAvailabilities { get; set; }
        public ObservableCollection<DailySchedule> GroupedSchedule { get; set; }
        public ObservableCollection<Group> Groups { get; set; }

        // ====================================================================
        //  LOGOWANIe I WIDOCZNOŚCI PANELI
        // ====================================================================

        private Employee _selectedUser;
        public Employee SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (_selectedUser == value) return;
                _selectedUser = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsManagerLoggedIn));
                OnPropertyChanged(nameof(ManagerVisibility));
                OnPropertyChanged(nameof(EmployeeVisibility));
                RefreshUserAvailabilities(); // Odświerzanie tabeli, jak ktoś inny się zaloguje
            }
        }

        // Sprawdzamy, czy zalogował się kierownik
        public bool IsManagerLoggedIn => SelectedUser?.Role == UserRole.Manager;
        public Visibility ManagerVisibility => IsManagerLoggedIn ? Visibility.Visible : Visibility.Collapsed;
        public Visibility EmployeeVisibility => (!IsManagerLoggedIn && SelectedUser != null) ? Visibility.Visible : Visibility.Collapsed;

        // ====================================================================
        // ZMIENNE POŁĄCZONE Z POLAMI TEKSTOWYMI NA EKRANIE
        // ====================================================================



        private string _newFirstName;
        public string NewFirstName { get => _newFirstName; set { if (_newFirstName == value) return; _newFirstName = value; OnPropertyChanged(); } }

        private string _newLastName;
        public string NewLastName { get => _newLastName; set { if (_newLastName == value) return; _newLastName = value; OnPropertyChanged(); } }

        private double _newFTE = 1.0;
        public double NewFTE { get => _newFTE; set { if (_newFTE == value) return; _newFTE = value; OnPropertyChanged(); } }

        private Group _selectedGroupForEmployee;
        public Group SelectedGroupForEmployee { get => _selectedGroupForEmployee; set { if (_selectedGroupForEmployee == value) return; _selectedGroupForEmployee = value; OnPropertyChanged(); } }

        private string _newGroupName;
        public string NewGroupName { get => _newGroupName; set { if (_newGroupName == value) return; _newGroupName = value; OnPropertyChanged(); } }

        private Group _selectedGroupToDelete;
        public Group SelectedGroupToDelete { get => _selectedGroupToDelete; set { if (_selectedGroupToDelete == value) return; _selectedGroupToDelete = value; OnPropertyChanged(); } }

        private Employee _selectedEmployee;
        public Employee SelectedEmployee { get => _selectedEmployee; set { if (_selectedEmployee == value) return; _selectedEmployee = value; OnPropertyChanged(); } }



        // --- Dostępność pracownika ---
        private DateTimeOffset _selectedDate = DateTimeOffset.Now;
        public DateTimeOffset SelectedDate { get => _selectedDate; set { if (_selectedDate == value) return; _selectedDate = value; OnPropertyChanged(); } }

        private DateTimeOffset _availabilityEndDate = DateTimeOffset.Now;
        public DateTimeOffset AvailabilityEndDate { get => _availabilityEndDate; set { if (_availabilityEndDate == value) return; _availabilityEndDate = value; OnPropertyChanged(); } }

        private TimeSpan _startTime = new TimeSpan(8, 0, 0);
        public TimeSpan StartTime { get => _startTime; set { if (_startTime == value) return; _startTime = value; OnPropertyChanged(); } }

        private TimeSpan _endTime = new TimeSpan(16, 0, 0);
        public TimeSpan EndTime { get => _endTime; set { if (_endTime == value) return; _endTime = value; OnPropertyChanged(); } }

        private bool _isAvailable = true;
        public bool IsAvailable { get => _isAvailable; set { if (_isAvailable == value) return; _isAvailable = value; OnPropertyChanged(); } }

        private Availability _selectedAvailability;
        public Availability SelectedAvailability { get => _selectedAvailability; set { if (_selectedAvailability == value) return; _selectedAvailability = value; OnPropertyChanged(); } }



        // Zarządzanie zakładkami miesięcy na ekranie pracownika
        private int _selectedMonthIndex = DateTime.Now.Month - 1;
        public int SelectedMonthIndex
        {
            get => _selectedMonthIndex;
            set
            {
                if (_selectedMonthIndex == value) return;
                _selectedMonthIndex = value;
                OnPropertyChanged();
                RefreshUserAvailabilities();
            }
        }

        // --- Generowanie harmonogramu ---
        private DateTimeOffset _scheduleStartDate = DateTimeOffset.Now;
        public DateTimeOffset ScheduleStartDate { get => _scheduleStartDate; set { if (_scheduleStartDate == value) return; _scheduleStartDate = value; OnPropertyChanged(); } }

        private DateTimeOffset _scheduleEndDate = DateTimeOffset.Now.AddDays(7);
        public DateTimeOffset ScheduleEndDate { get => _scheduleEndDate; set { if (_scheduleEndDate == value) return; _scheduleEndDate = value; OnPropertyChanged(); } }

        private double _requiredEmployees = 1.0;
        public double RequiredEmployees { get => _requiredEmployees; set { if (_requiredEmployees == value) return; _requiredEmployees = value; OnPropertyChanged(); } }

        private Group _selectedGroupForSchedule;
        public Group SelectedGroupForSchedule { get => _selectedGroupForSchedule; set { if (_selectedGroupForSchedule == value) return; _selectedGroupForSchedule = value; OnPropertyChanged(); } }

        // ====================================================================
        // PRZYCISKI 
        // ====================================================================

        public RelayCommand AddEmployeeCommand { get; }
        public RelayCommand DeleteEmployeeCommand { get; }
        public RelayCommand AddGroupCommand { get; }
        public RelayCommand DeleteGroupCommand { get; }
        public RelayCommand AddAvailabilityCommand { get; }
        public RelayCommand DeleteAvailabilityCommand { get; }
        public RelayCommand GenerateScheduleCommand { get; }
        public RelayCommand ClearScheduleCommand { get; }
        public RelayCommand ExportScheduleCommand { get; }

        // Konstruktor - to uruchamia się od razu przy starcie programu
        public MainViewModel()
        {
            _dataService = new DataService();
            _scheduleService = new ScheduleService();

            // wszytanie działów z pliku
            var loadedGroups = _dataService.LoadGroups();
            Groups = new ObservableCollection<Group>(loadedGroups);

            // Zabezpieczenie: spr czy zawsze istnieje "Domyślny" dział
            var defaultGroup = Groups.FirstOrDefault(g => g.Id == 1);
            if (defaultGroup == null)
            {
                Groups.Insert(0, new Group { Id = 1, Name = "Domyślny" });
                _dataService.SaveGroups(new List<Group>(Groups));
            }
            else if (defaultGroup.Name != "Domyślny")
            {
                defaultGroup.Name = "Domyślny";
                _dataService.SaveGroups(new List<Group>(Groups));
            }

            // Wczytujemy pracowników i doklejamy im ładne nazwy działów
            var loadedEmployees = _dataService.LoadEmployees();
            foreach (var emp in loadedEmployees)
            {
                emp.DisplayGroupName = Groups.FirstOrDefault(g => g.Id == emp.GroupId)?.Name ?? "Domyślny";
            }
            Employees = new ObservableCollection<Employee>(loadedEmployees);

            // Zabezpieczenie: jeśli nie ma żadnego pracownika tworzymy Głównego Kierownika
            if (Employees.Count == 0)
            {
                var defaultManager = new Employee { Id = 1, FirstName = "Główny", LastName = "Kierownik", Role = UserRole.Manager, GroupId = 1, DisplayGroupName = "Domyślny" };
                Employees.Add(defaultManager);
                _dataService.SaveEmployees(new List<Employee>(Employees));
            }

            // Wczytywanie reszty danych z plików
            var loadedAvails = _dataService.LoadAvailabilities();
            AllAvailabilities = new ObservableCollection<Availability>(loadedAvails);
            CurrentUserAvailabilities = new ObservableCollection<Availability>();
            GroupedSchedule = new ObservableCollection<DailySchedule>();

            // Łączenie przycisków z naszymi funkcjami na dole pliku
            AddEmployeeCommand = new RelayCommand(AddEmployee);
            DeleteEmployeeCommand = new RelayCommand(DeleteEmployee);
            AddGroupCommand = new RelayCommand(AddGroup);
            DeleteGroupCommand = new RelayCommand(DeleteGroup);
            AddAvailabilityCommand = new RelayCommand(AddAvailability);
            DeleteAvailabilityCommand = new RelayCommand(DeleteAvailability);
            GenerateScheduleCommand = new RelayCommand(GenerateSchedule);
            ClearScheduleCommand = new RelayCommand(ClearSchedule);
            ExportScheduleCommand = new RelayCommand(ExportSchedule);

            // Ustawienie początkowych wartości na listach
            SelectedGroupForEmployee = Groups.FirstOrDefault();
            SelectedGroupForSchedule = Groups.FirstOrDefault();
        }

        // ====================================================================
        // FUNKCJE OBSŁUGUJĄCE PRZYCISKI jeeeej
        // ====================================================================

        // Dodaje nowy dział i zapisuje do pliku
        private void AddGroup(object obj)
        {
            if (string.IsNullOrWhiteSpace(NewGroupName)) return;

            int newId = Groups.Count > 0 ? Groups.Max(g => g.Id) + 1 : 1;
            Groups.Add(new Group { Id = newId, Name = NewGroupName });
            _dataService.SaveGroups(new List<Group>(Groups));

            NewGroupName = string.Empty; // Czyścimy pole po dodaniu
        }

        // Usuwa dział (z zabezpieczeniem pierwszej grupy) + dodane właśnie przenoszenie przacowników do podstawowej grupy
        private void DeleteGroup(object obj)
        {
            if (SelectedGroupToDelete != null && SelectedGroupToDelete.Id != 1)
            {
                var groupToRemove = SelectedGroupToDelete;
                SelectedGroupToDelete = null;

                // Zmieniamy zaznaczenie, żeby interfejs się nie zaciął(niew wiemc czemu trohce)
                if (SelectedGroupForEmployee == groupToRemove) SelectedGroupForEmployee = Groups.FirstOrDefault(g => g.Id == 1);
                if (SelectedGroupForSchedule == groupToRemove) SelectedGroupForSchedule = Groups.FirstOrDefault(g => g.Id == 1);

                bool employeesChanged = false;

                // Ratujemy osieroconych pracowników do grupy Domyślnej :)
                foreach (var emp in Employees.Where(e => e.GroupId == groupToRemove.Id))
                {
                    emp.GroupId = 1;
                    emp.DisplayGroupName = "Domyślny";
                    employeesChanged = true;
                }

                Groups.Remove(groupToRemove);
                _dataService.SaveGroups(new List<Group>(Groups));

                if (employeesChanged)
                {
                    _dataService.SaveEmployees(new List<Employee>(Employees));

                    // odświeżenie widoku tabeli pracowników
                    var tempUser = SelectedUser;
                    SelectedUser = null;
                    SelectedEmployee = null;

                    var tempList = Employees.ToList();
                    Employees.Clear();
                    foreach (var e in tempList) Employees.Add(e);

                    SelectedUser = tempUser;
                }
            }
        }

        // Dodaje pracownika i wylicza mu godziny z etatu
        private void AddEmployee(object obj)
        {
            if (string.IsNullOrWhiteSpace(NewFirstName) || string.IsNullOrWhiteSpace(NewLastName)) return;

            int newId = Employees.Count > 0 ? Employees.Max(e => e.Id) + 1 : 1;

            var newEmployee = new Employee
            {
                Id = newId,
                FirstName = NewFirstName,
                LastName = NewLastName,
                FTE = NewFTE,
                Role = UserRole.Employee,
                GroupId = SelectedGroupForEmployee?.Id ?? 1,
                DisplayGroupName = SelectedGroupForEmployee?.Name ?? "Domyślny"
            };

            newEmployee.CalculateMaxHours(); // Przeliczenie z etatu 

            Employees.Add(newEmployee);
            _dataService.SaveEmployees(new List<Employee>(Employees));

            // Czyszczenie pól
            NewFirstName = string.Empty; NewLastName = string.Empty; NewFTE = 1.0;
        }

        // Zabezpieczone usuwanie pracownika (nie wolno usunąć Głównego Kierownika)
        private void DeleteEmployee(object obj)
        {
            if (SelectedEmployee != null && SelectedEmployee.Id != 1)
            {
                var empToRemove = SelectedEmployee;
                SelectedEmployee = null;

                Employees.Remove(empToRemove);
                _dataService.SaveEmployees(new List<Employee>(Employees));
            }
        }

        // Wpisuje chęci do pracy dzień po dniu dla całego podanego zakresu
        private void AddAvailability(object obj)
        {
            if (SelectedUser == null) return;

            // Zabezpieczenie przed podaniem złych dat 
            if (SelectedDate > AvailabilityEndDate)
            {
                var temp = SelectedDate;
                SelectedDate = AvailabilityEndDate;
                AvailabilityEndDate = temp;
            }

            for (DateTime date = SelectedDate.Date; date <= AvailabilityEndDate.Date; date = date.AddDays(1))
            {
                // sprawdzenie czy w tym dniu pracownik już czegoś nie wpisał, jeśli tak to to nadpisujemy
                var existing = AllAvailabilities.FirstOrDefault(a => a.EmployeeId == SelectedUser.Id && a.Date.Date == date.Date);
                if (existing != null)
                {
                    existing.IsAvailable = IsAvailable;
                    existing.StartTime = StartTime;
                    existing.EndTime = EndTime;
                }
                else
                {
                    int newId = AllAvailabilities.Count > 0 ? AllAvailabilities.Max(a => a.Id) + 1 : 1;
                    var availability = new Availability
                    {
                        Id = newId,
                        EmployeeId = SelectedUser.Id,
                        Date = date,
                        IsAvailable = IsAvailable,
                        StartTime = StartTime,
                        EndTime = EndTime
                    };
                    AllAvailabilities.Add(availability);
                }
            }

            _dataService.SaveAvailabilities(new List<Availability>(AllAvailabilities));
            RefreshUserAvailabilities();
        }

        // Usuwanie konkretnego zgłoszenia dostępności z listy
        private void DeleteAvailability(object obj)
        {
            if (SelectedAvailability != null)
            {
                AllAvailabilities.Remove(SelectedAvailability);
                _dataService.SaveAvailabilities(new List<Availability>(AllAvailabilities));
                RefreshUserAvailabilities();
            }
        }

        // Wyciąga z pełnej bazy dni tylko te dla zalogowanego pracownika i wybranego na zakładce miesiąca
        private void RefreshUserAvailabilities()
        {
            CurrentUserAvailabilities.Clear();
            if (SelectedUser == null) return;

            var userAvails = AllAvailabilities
                .Where(a => a.EmployeeId == SelectedUser.Id && a.Date.Month == (SelectedMonthIndex + 1))
                .OrderBy(a => a.Date)
                .ToList();

            foreach (var a in userAvails) CurrentUserAvailabilities.Add(a);
        }

        // Przekazuje dane do algorytmu z ScheduleService i ubiera je w ładny tekst dla ekranu
        private void GenerateSchedule(object obj)
        {
            int reqCount = (int)RequiredEmployees;
            int targetGroupId = SelectedGroupForSchedule?.Id ?? 1;

            // Pakujemy wymogi w prosty obiekt konfiguracji
            var config = new ScheduleConfig
            {
                StartDate = ScheduleStartDate.Date,
                EndDate = ScheduleEndDate.Date,
                CompanyStartTime = new TimeSpan(8, 0, 0),
                CompanyEndTime = new TimeSpan(16, 0, 0),
                ShiftLengthHours = 8,
                RequiredEmployeesPerShift = reqCount,
                TargetGroupId = targetGroupId
            };

            //  algorytm o wylicza grafik
            var rawShifts = _scheduleService.GenerateSchedule(config, Employees.ToList(), AllAvailabilities.ToList());

            GroupedSchedule.Clear();

            // "ubieranie" suchych danych z algorytmu w ładne teksty na ekran
            for (DateTime currentDate = config.StartDate; currentDate <= config.EndDate; currentDate = currentDate.AddDays(1))
            {
                var shiftsForDay = rawShifts.Where(s => s.Date.Date == currentDate.Date).ToList();

                string textOsoby = "osób";
                if (reqCount == 1) textOsoby = "osoba";
                else if (reqCount >= 2 && reqCount <= 4) textOsoby = "osoby";

                List<string> employeeSegments = new List<string>();
                foreach (var shift in shiftsForDay)
                {
                    employeeSegments.Add($"{shift.EmployeeName} ({shift.StartTime:hh\\:mm} - {shift.EndTime:hh\\:mm})");
                }

                //  ostrzeżenie dla kierownika, jeśli brakuje ludzi na zmianie
                while (employeeSegments.Count < reqCount)
                {
                    employeeSegments.Add("Brak Pracownika!");
                }

                GroupedSchedule.Add(new DailySchedule
                {
                    Date = currentDate,
                    InfoText = $"{reqCount} {textOsoby}",
                    EmployeesText = string.Join(", ", employeeSegments)
                });
            }
        }

        // Przycisk "Wyczyść" przy grafiku
        private void ClearSchedule(object obj) { GroupedSchedule.Clear(); }

        // Tworzy dynamiczny arkusz CSV pod polskiego Excela, z każdym pracownikiem w osobnej kolumnie
        private void ExportSchedule(object obj)
        {
            if (GroupedSchedule.Count == 0) return;

            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = $"Grafik_{SelectedGroupForSchedule?.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                string fullPath = Path.Combine(desktopPath, fileName);

                List<string> csvLines = new List<string>();

                // Rozbijamy wiersze tekstowe na osobnych ludzi
                var parsedDays = GroupedSchedule.Select(day => new
                {
                    Date = day.Date,
                    InfoText = day.InfoText,
                    EmployeesList = day.EmployeesText.Split(new string[] { ", " }, StringSplitOptions.None).ToList()
                }).ToList();

                // Sprawdzamy ile kolumn Excela będziemy musieli stworzyć
                int maxEmployeesInAnyDay = parsedDays.Max(d => d.EmployeesList.Count);

                // Tworzenie nagłówek z odpowiednią ilością numerowanych kolumn Pracowników
                StringBuilder headerBuilder = new StringBuilder();
                headerBuilder.Append("\"Data\";\"Wymagana obsada\"");

                for (int i = 1; i <= maxEmployeesInAnyDay; i++)
                {
                    headerBuilder.Append($";\"Pracownik {i}\"");
                }
                csvLines.Add(headerBuilder.ToString());

                // zapisanie wierszy
                foreach (var day in parsedDays)
                {
                    StringBuilder rowBuilder = new StringBuilder();
                    rowBuilder.Append($"\"{day.Date:yyyy-MM-dd}\";\"{day.InfoText}\"");

                    // Wrzuć pracownika do swojej kolumny
                    foreach (var emp in day.EmployeesList)
                    {
                        rowBuilder.Append($";\"{emp}\"");
                    }

                    // Zostaw puste komórki, jeśli na ten dzień wymagano mniej osób
                    for (int i = day.EmployeesList.Count; i < maxEmployeesInAnyDay; i++)
                    {
                        rowBuilder.Append(";\"\"");
                    }

                    csvLines.Add(rowBuilder.ToString());
                }

                // Zapisz na pulpit z polskim kodowaniem znaków (żeby było widać ś, ć itp.)
                File.WriteAllLines(fullPath, csvLines, new UTF8Encoding(true));
            }
            catch
            {
            }
        }
    }
}