using System;
using System.Collections.Generic;
using System.Linq;

public class ShelterAnimal
{
    public string Name { get; set; }
    public string Species { get; set; }     // кот, собака и др.
    public int Age { get; set; }
    public bool HasVaccinations { get; set; }
    public DateTime AdmissionDate { get; set; }
    public bool IsAdopted { get; set; }     // true - забрали домой, false - в приюте

    public ShelterAnimal(string name, string species, int age,
                        bool hasVaccinations, DateTime admissionDate)
    {
        Name = name;
        Species = species;
        Age = age;
        HasVaccinations = hasVaccinations;
        AdmissionDate = admissionDate;
        IsAdopted = false; // по умолчанию животное в приюте
    }

    public void DisplayInfo()
    {
        string status = IsAdopted ? "Забрали домой" : "В приюте";
        string vaccines = HasVaccinations ? "Да" : "Нет";

        Console.WriteLine($"Кличка: {Name}");
        Console.WriteLine($"Вид: {Species}");
        Console.WriteLine($"Возраст: {Age} лет");
        Console.WriteLine($"Прививки: {vaccines}");
        Console.WriteLine($"Дата поступления: {AdmissionDate:dd.MM.yyyy}");
        Console.WriteLine($"Статус: {status}");
        Console.WriteLine("----------------------------");
    }

    // Изменение статуса
    public void Adopt()
    {
        IsAdopted = true;
        Console.WriteLine($"Животное {Name} забрали домой!");
    }

    public void ReturnToShelter()
    {
        IsAdopted = false;
        Console.WriteLine($"Животное {Name} вернули в приют.");
    }
}

public class AnimalShelter
{
    private List<ShelterAnimal> animals;

    public AnimalShelter()
    {
        animals = new List<ShelterAnimal>();
    }

    // Добавление животного
    public void AddAnimal(ShelterAnimal animal)
    {
        animals.Add(animal);
        Console.WriteLine($"Животное {animal.Name} добавлено в приют.");
    }

    // Фильтрация животных без прививок
    public void ShowUnvaccinatedAnimals()
    {
        var unvaccinated = animals.Where(a => !a.HasVaccinations && !a.IsAdopted).ToList();

        if (unvaccinated.Count > 0)
        {
            Console.WriteLine("\n=== ЖИВОТНЫЕ БЕЗ ПРИВИВОК ===");
            foreach (var animal in unvaccinated)
            {
                animal.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine("Все животные в приюте имеют прививки.");
        }
    }

    // Поиск по кличке
    public void FindByName(string name)
    {
        var found = animals.FindAll(a => a.Name.ToLower().Contains(name.ToLower()));
        if (found.Count > 0)
        {
            Console.WriteLine($"\nНайдены животные с кличкой '{name}':");
            foreach (var animal in found)
            {
                animal.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine($"Животные с кличкой '{name}' не найдены.");
        }
    }

    // Изменение статуса "забрали домой"
    public void AdoptAnimal(string name)
    {
        var animal = animals.Find(a => a.Name.ToLower() == name.ToLower() && !a.IsAdopted);
        if (animal != null)
        {
            animal.Adopt();
        }
        else
        {
            Console.WriteLine($"Животное '{name}' не найдено или уже забрали домой.");
        }
    }

    // Вывод всех животных
    public void DisplayAllAnimals()
    {
        Console.WriteLine("\n=== ВСЕ ЖИВОТНЫЕ ПРИЮТА ===");
        foreach (var animal in animals)
        {
            animal.DisplayInfo();
        }
    }

    // Вывод только животных в приюте
    public void DisplayAvailableAnimals()
    {
        var available = animals.Where(a => !a.IsAdopted).ToList();
        Console.WriteLine("\n=== ЖИВОТНЫЕ, НАХОДЯЩИЕСЯ В ПРИЮТЕ ===");
        foreach (var animal in available)
        {
            animal.DisplayInfo();
        }
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        AnimalShelter shelter = new AnimalShelter();

        shelter.AddAnimal(new ShelterAnimal("Барсик", "Кот", 2, true, new DateTime(2024, 1, 15)));
        shelter.AddAnimal(new ShelterAnimal("Шарик", "Собака", 3, false, new DateTime(2024, 2, 20)));
        shelter.AddAnimal(new ShelterAnimal("Мурка", "Кот", 1, true, new DateTime(2024, 3, 10)));

        shelter.DisplayAllAnimals();
        shelter.ShowUnvaccinatedAnimals();
        shelter.FindByName("барс");
        shelter.AdoptAnimal("Барсик");
        shelter.DisplayAvailableAnimals();
    }
}