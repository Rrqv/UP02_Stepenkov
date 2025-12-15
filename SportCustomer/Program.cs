using System;
using System.Collections.Generic;
using System.Linq;

public class SportCustomer
{
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Product { get; set; }     // кроссовки, футболка, шорты
    public string Size { get; set; }        // размер одежды/обуви
    public decimal Price { get; set; }
    public string PaymentMethod { get; set; } // наличные, карта

    public SportCustomer(string fullName, int age, string product,
                        string size, decimal price, string paymentMethod)
    {
        FullName = fullName;
        Age = age;
        Product = product;
        Size = size;
        Price = price;
        PaymentMethod = paymentMethod;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Покупатель: {FullName}");
        Console.WriteLine($"Возраст: {Age} лет");
        Console.WriteLine($"Товар: {Product} (размер: {Size})");
        Console.WriteLine($"Цена: {Price} руб.");
        Console.WriteLine($"Способ оплаты: {PaymentMethod}");
        Console.WriteLine("----------------------------");
    }
}

public class SportStore
{
    private List<SportCustomer> customers;

    public SportStore()
    {
        customers = new List<SportCustomer>();
    }

    // Добавление покупателя
    public void AddCustomer(SportCustomer customer)
    {
        customers.Add(customer);
        Console.WriteLine($"Покупатель {customer.FullName} добавлен.");
    }

    // Поиск по возрасту
    public void FindByAge(int minAge, int maxAge)
    {
        var found = customers.FindAll(c => c.Age >= minAge && c.Age <= maxAge);
        if (found.Count > 0)
        {
            Console.WriteLine($"\nПокупатели в возрасте от {minAge} до {maxAge} лет:");
            foreach (var customer in found)
            {
                customer.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine($"Покупателей в возрасте от {minAge} до {maxAge} лет не найдено.");
        }
    }

    // Сортировка по стоимости покупки
    public void SortByPrice()
    {
        var sorted = customers.OrderBy(c => c.Price).ToList();
        Console.WriteLine("\n=== ПОКУПАТЕЛИ ОТСОРТИРОВАНЫ ПО СТОИМОСТИ ===");
        foreach (var customer in sorted)
        {
            customer.DisplayInfo();
        }
    }

    // Вывод всех покупателей
    public void DisplayAllCustomers()
    {
        Console.WriteLine("\n=== ВСЕ ПОКУПАТЕЛИ ===");
        foreach (var customer in customers)
        {
            customer.DisplayInfo();
        }
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        SportStore store = new SportStore();

        store.AddCustomer(new SportCustomer("Иванов Алексей", 25, "Кроссовки", "42", 5000, "Карта"));
        store.AddCustomer(new SportCustomer("Петрова Мария", 30, "Футболка", "M", 1500, "Наличные"));
        store.AddCustomer(new SportCustomer("Сидоров Петр", 18, "Шорты", "L", 2000, "Карта"));

        store.DisplayAllCustomers();
        store.FindByAge(20, 35);
        store.SortByPrice();
    }
}