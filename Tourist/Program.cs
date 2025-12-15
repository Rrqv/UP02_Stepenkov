using System;
using System.Collections.Generic;

public class Tourist
{
    // Свойства класса
    public string FullName { get; set; }
    public string PassportNumber { get; set; }
    public string Destination { get; set; }
    public DateTime DepartureDate { get; set; }
    public int TripDuration { get; set; } // в днях
    public decimal TripCost { get; set; }

    // Конструктор
    public Tourist(string fullName, string passportNumber, string destination,
                  DateTime departureDate, int tripDuration, decimal tripCost)
    {
        FullName = fullName;
        PassportNumber = passportNumber;
        Destination = destination;
        DepartureDate = departureDate;
        TripDuration = tripDuration;
        TripCost = tripCost;
    }

    // Метод для вывода информации
    public void DisplayInfo()
    {
        Console.WriteLine($"Турист: {FullName}");
        Console.WriteLine($"Паспорт: {PassportNumber}");
        Console.WriteLine($"Направление: {Destination}");
        Console.WriteLine($"Дата вылета: {DepartureDate:dd.MM.yyyy}");
        Console.WriteLine($"Длительность: {TripDuration} дней");
        Console.WriteLine($"Стоимость: {TripCost} руб.");
        Console.WriteLine("----------------------------");
    }
}

// Класс для работы со списком туристов
public class TravelAgency
{
    private List<Tourist> tourists;

    public TravelAgency()
    {
        tourists = new List<Tourist>();
    }

    // Добавление туриста
    public void AddTourist(Tourist tourist)
    {
        tourists.Add(tourist);
        Console.WriteLine($"Турист {tourist.FullName} добавлен в систему.");
    }

    // Вывод всех туристов
    public void DisplayAllTourists()
    {
        Console.WriteLine("\n=== СПИСОК ВСЕХ ТУРИСТОВ ===");
        foreach (var tourist in tourists)
        {
            tourist.DisplayInfo();
        }
    }

    // Поиск по направлению
    public void FindByDestination(string destination)
    {
        var found = tourists.FindAll(t => t.Destination.ToLower() == destination.ToLower());
        if (found.Count > 0)
        {
            Console.WriteLine($"\nТуристы, летящие в {destination}:");
            foreach (var tourist in found)
            {
                tourist.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine($"Туристов, летящих в {destination}, не найдено.");
        }
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        TravelAgency agency = new TravelAgency();

        // Создание туристов
        Tourist tourist1 = new Tourist("Иванов Иван Иванович", "123456789",
                                      "Турция", new DateTime(2024, 7, 15), 14, 85000);
        Tourist tourist2 = new Tourist("Петрова Анна Сергеевна", "987654321",
                                      "Египет", new DateTime(2024, 8, 1), 10, 75000);

        // Добавление в систему
        agency.AddTourist(tourist1);
        agency.AddTourist(tourist2);

        // Вывод всех туристов
        agency.DisplayAllTourists();

        // Поиск по направлению
        agency.FindByDestination("Турция");
    }
}