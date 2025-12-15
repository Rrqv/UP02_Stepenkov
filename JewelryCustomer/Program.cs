using System;
using System.Collections.Generic;
using System.Linq;

public class JewelryCustomer
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string JewelryType { get; set; } // кольцо, браслет, серьги
    public string Material { get; set; }    // золото, серебро, платина
    public decimal Price { get; set; }
    public decimal DiscountPercent { get; set; }

    // Конструктор
    public JewelryCustomer(string fullName, string phoneNumber, string jewelryType,
                          string material, decimal price, decimal discountPercent)
    {
        FullName = fullName;
        PhoneNumber = phoneNumber;
        JewelryType = jewelryType;
        Material = material;
        Price = price;
        DiscountPercent = discountPercent;
    }

    // Расчет итоговой стоимости
    public decimal CalculateFinalPrice()
    {
        decimal discountAmount = Price * (DiscountPercent / 100);
        return Price - discountAmount;
    }

    // Вывод информации
    public void DisplayInfo()
    {
        Console.WriteLine($"Покупатель: {FullName}");
        Console.WriteLine($"Телефон: {PhoneNumber}");
        Console.WriteLine($"Украшение: {JewelryType} ({Material})");
        Console.WriteLine($"Цена: {Price} руб.");
        Console.WriteLine($"Скидка: {DiscountPercent}%");
        Console.WriteLine($"Итоговая стоимость: {CalculateFinalPrice()} руб.");
        Console.WriteLine("----------------------------");
    }
}

public class JewelryStore
{
    private List<JewelryCustomer> customers;

    public JewelryStore()
    {
        customers = new List<JewelryCustomer>();
    }

    // Добавление покупателя
    public void AddCustomer(JewelryCustomer customer)
    {
        customers.Add(customer);
        Console.WriteLine($"Покупатель {customer.FullName} добавлен.");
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

    // Поиск по номеру телефона
    public void FindByPhone(string phoneNumber)
    {
        var found = customers.FindAll(c => c.PhoneNumber == phoneNumber);
        if (found.Count > 0)
        {
            Console.WriteLine($"\nНайдены покупатели с номером {phoneNumber}:");
            foreach (var customer in found)
            {
                customer.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine($"Покупателей с номером {phoneNumber} не найдено.");
        }
    }

    // Вычисление общей прибыли
    public decimal CalculateTotalProfit()
    {
        return customers.Sum(c => c.CalculateFinalPrice());
    }

    // Вывод общей прибыли
    public void DisplayTotalProfit()
    {
        Console.WriteLine($"\nОбщая прибыль магазина: {CalculateTotalProfit()} руб.");
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        JewelryStore store = new JewelryStore();

        // Создание покупателей
        JewelryCustomer customer1 = new JewelryCustomer("Смирнова Ольга Петровна",
                                                       "+79161234567", "Кольцо",
                                                       "Золото", 25000, 10);
        JewelryCustomer customer2 = new JewelryCustomer("Козлов Дмитрий Иванович",
                                                       "+79167654321", "Серьги",
                                                       "Серебро", 15000, 5);

        store.AddCustomer(customer1);
        store.AddCustomer(customer2);

        store.DisplayAllCustomers();
        store.FindByPhone("+79161234567");
        store.DisplayTotalProfit();
    }
}