using Shift_Scheduler.Models;
using ShiftScheduler.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ShiftScheduler.Core.Services
{
    // Ta klasa odpowiada za zapisywanie i wczytywanie danych 
    public class DataService
    {
        // Zmienne przechowujące ścieżki do  plików
        private readonly string _employeesFilePath;
        private readonly string _availabilitiesFilePath;
        private readonly string _groupsFilePath;

        public DataService()
        {
            // Ustalamy gdzie na dysku powstanie nasz folder z danymi
            // Używamy ukrytego folderu systemowego (Local Application Data), żeby użytkownik przypadkiem czegoś nie usunął(chat mówi że tak trzeba :))
            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ShiftScheduler");
            Directory.CreateDirectory(folderPath);

            // Doklejamy nazwy plików do ścieżki folderu
            _employeesFilePath = Path.Combine(folderPath, "employees.json");
            _availabilitiesFilePath = Path.Combine(folderPath, "availabilities.json");
            _groupsFilePath = Path.Combine(folderPath, "groups.json");
        }

        //  PRACOWNICY 

        // Zamienia listę pracowników na format tekstowy (JSON) i zapisuje do pliku na dysku
        public void SaveEmployees(List<Employee> employees)
        {
            string json = JsonSerializer.Serialize(employees, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_employeesFilePath, json);
        }

        // Sprawdza czy plik istnieje jeśli nie tworzy pustą listę
        // Jeśli plik jest czyta go i odtwarza z niego listę pracowników
        public List<Employee> LoadEmployees()
        {
            if (!File.Exists(_employeesFilePath)) return new List<Employee>();

            string json = File.ReadAllText(_employeesFilePath);
            return JsonSerializer.Deserialize<List<Employee>>(json);
        }

        // DOSTĘPNOŚĆ 

        // Zapisuje wybrane dni i godziny pracy do pliku
        public void SaveAvailabilities(List<Availability> availabilities)
        {
            string json = JsonSerializer.Serialize(availabilities, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_availabilitiesFilePath, json);
        }

        // Wczytuje zapisaną dostępność z pliku
        public List<Availability> LoadAvailabilities()
        {
            if (!File.Exists(_availabilitiesFilePath)) return new List<Availability>();

            string json = File.ReadAllText(_availabilitiesFilePath);
            return JsonSerializer.Deserialize<List<Availability>>(json);
        }

        //  DZIAŁY (GRUPY.)

        // Zapisuje nasze grupy np magazyn do pliku
        public void SaveGroups(List<Group> groups)
        {
            string json = JsonSerializer.Serialize(groups, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_groupsFilePath, json);
        }

        // Wczytuje utworzone działy z pliku
        public List<Group> LoadGroups()
        {
            if (!File.Exists(_groupsFilePath)) return new List<Group>();

            string json = File.ReadAllText(_groupsFilePath);
            return JsonSerializer.Deserialize<List<Group>>(json);
        }
    }
}