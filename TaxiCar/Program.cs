using System;
using System.Collections.Generic;
using System.Linq;

public class TaxiCar
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }        // пробег в км
    public bool IsWorking { get; set; }     // true - в работе, false - на ремонте
    public string Driver { get; set; }

    public TaxiCar(string brand, string model, int year, int mileage, string driver)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Mileage = mileage;
        Driver = driver;
        IsWorking = true; // по умолчанию автомобиль в работе
    }

    // Вывод информации об автомобиле
    public void DisplayInfo()
    {
        string status = IsWorking ? "В работе" : "На ремонте";

        Console.WriteLine($"Автомобиль: {Brand} {Model}");
        Console.WriteLine($"Год выпуска: {Year}");
        Console.WriteLine($"Пробег: {Mileage} км");
        Console.WriteLine($"Состояние: {status}");
        Console.WriteLine($"Водитель: {Driver}");
        Console.WriteLine("----------------------------");
    }

    // Установка состояния
    public void SetStatus(bool isWorking)
    {
        IsWorking = isWorking;
        string status = isWorking ? "в работу" : "на ремонт";
        Console.WriteLine($"Автомобиль {Brand} {Model} переведен {status}.");
    }

    // Обновление пробега
    public void UpdateMileage(int newMileage)
    {
        if (newMileage >= Mileage)
        {
            Mileage = newMileage;
            Console.WriteLine($"Пробег автомобиля {Brand} {Model} обновлен: {Mileage} км");
        }
        else
        {
            Console.WriteLine("Новый пробег не может быть меньше текущего!");
        }
    }
}

public class TaxiPark
{
    private List<TaxiCar> cars;

    public TaxiPark()
    {
        cars = new List<TaxiCar>();
    }

    // Добавление автомобиля
    public void AddCar(TaxiCar car)
    {
        cars.Add(car);
        Console.WriteLine($"Автомобиль {car.Brand} {car.Model} добавлен в таксопарк.");
    }

    // Вывод всех автомобилей
    public void DisplayAllCars()
    {
        Console.WriteLine("\n=== ВЕСЬ АВТОПАРК ===");
        foreach (var car in cars)
        {
            car.DisplayInfo();
        }
    }

    // Поиск по водителю
    public void FindByDriver(string driverName)
    {
        var found = cars.FindAll(c => c.Driver.ToLower().Contains(driverName.ToLower()));
        if (found.Count > 0)
        {
            Console.WriteLine($"\nАвтомобили водителя '{driverName}':");
            foreach (var car in found)
            {
                car.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine($"Автомобили водителя '{driverName}' не найдены.");
        }
    }

    // Вывод автомобилей в работе
    public void DisplayWorkingCars()
    {
        var working = cars.Where(c => c.IsWorking).ToList();
        Console.WriteLine("\n=== АВТОМОБИЛИ В РАБОТЕ ===");
        foreach (var car in working)
        {
            car.DisplayInfo();
        }
    }

    // Вывод автомобилей на ремонте
    public void DisplayCarsUnderRepair()
    {
        var repairing = cars.Where(c => !c.IsWorking).ToList();
        Console.WriteLine("\n=== АВТОМОБИЛИ НА РЕМОНТЕ ===");
        foreach (var car in repairing)
        {
            car.DisplayInfo();
        }
    }

    // Общий пробег всех автомобилей
    public void DisplayTotalMileage()
    {
        int totalMileage = cars.Sum(c => c.Mileage);
        Console.WriteLine($"\nОбщий пробег всех автомобилей: {totalMileage} км");
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        TaxiPark park = new TaxiPark();

        park.AddCar(new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов И.И."));
        park.AddCar(new TaxiCar("Hyundai", "Solaris", 2021, 30000, "Петров П.П."));
        park.AddCar(new TaxiCar("Kia", "Rio", 2019, 75000, "Сидоров С.С."));

        park.DisplayAllCars();
        park.FindByDriver("Иванов");

        // Симуляция работы с автомобилем
        var firstCar = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов И.И.");
        firstCar.SetStatus(false); // отправляем на ремонт
        firstCar.UpdateMileage(52000);

        park.DisplayWorkingCars();
        park.DisplayCarsUnderRepair();
        park.DisplayTotalMileage();
    }
}