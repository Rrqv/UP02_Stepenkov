using System;
using System.Collections.Generic;
using System.Linq;

public class BuildingItem
{
    public string Name { get; set; }
    public string Category { get; set; }    // инструмент, отделка, сантехника
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; }    // минимальный остаток для уведомления

    public BuildingItem(string name, string category, decimal price, int quantity, int minQuantity)
    {
        Name = name;
        Category = category;
        Price = price;
        Quantity = quantity;
        MinQuantity = minQuantity;
    }

    // Вывод информации о товаре
    public void DisplayInfo()
    {
        Console.WriteLine($"Товар: {Name}");
        Console.WriteLine($"Категория: {Category}");
        Console.WriteLine($"Цена: {Price} руб.");
        Console.WriteLine($"Количество: {Quantity} шт.");
        Console.WriteLine($"Минимальный остаток: {MinQuantity} шт.");
        Console.WriteLine("----------------------------");
    }

    // Уменьшение количества после покупки
    public void ReduceQuantity(int amount)
    {
        if (amount <= Quantity)
        {
            Quantity -= amount;
            Console.WriteLine($"Продано {amount} шт. товара '{Name}'. Остаток: {Quantity} шт.");
            CheckStock();
        }
        else
        {
            Console.WriteLine($"Недостаточно товара '{Name}' на складе. Требуется: {amount}, доступно: {Quantity}");
        }
    }

    // Проверка остатков
    public void CheckStock()
    {
        if (Quantity < MinQuantity)
        {
            Console.WriteLine($"ВНИМАНИЕ! Товар '{Name}' почти закончился! Осталось: {Quantity} шт.");
        }
    }
}

public class BuildingStore
{
    private List<BuildingItem> items;

    public BuildingStore()
    {
        items = new List<BuildingItem>();
    }

    // Добавление товара
    public void AddItem(BuildingItem item)
    {
        items.Add(item);
        Console.WriteLine($"Товар '{item.Name}' добавлен в магазин.");
    }

    // Удаление товара
    public void RemoveItem(string itemName)
    {
        var item = items.Find(i => i.Name.ToLower() == itemName.ToLower());
        if (item != null)
        {
            items.Remove(item);
            Console.WriteLine($"Товар '{itemName}' удален из магазина.");
        }
        else
        {
            Console.WriteLine($"Товар '{itemName}' не найден.");
        }
    }

    // Просмотр всех товаров
    public void DisplayAllItems()
    {
        Console.WriteLine("\n=== ВСЕ ТОВАРЫ ===");
        foreach (var item in items)
        {
            item.DisplayInfo();
        }
    }

    // Поиск по названию
    public void FindByName(string name)
    {
        var found = items.FindAll(i => i.Name.ToLower().Contains(name.ToLower()));
        if (found.Count > 0)
        {
            Console.WriteLine($"\nНайдены товары с названием '{name}':");
            foreach (var item in found)
            {
                item.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine($"Товары с названием '{name}' не найдены.");
        }
    }

    // Проверка всех остатков
    public void CheckAllStock()
    {
        Console.WriteLine("\n=== ПРОВЕРКА ОСТАТКОВ ===");
        foreach (var item in items)
        {
            item.CheckStock();
        }
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        BuildingStore store = new BuildingStore();

        // Добавление товаров
        store.AddItem(new BuildingItem("Молоток", "Инструмент", 500, 15, 5));
        store.AddItem(new BuildingItem("Краска белая", "Отделка", 1200, 3, 10));
        store.AddItem(new BuildingItem("Труба ПВХ", "Сантехника", 800, 25, 8));

        store.DisplayAllItems();

        // Симуляция продажи
        var hammer = new BuildingItem("Молоток", "Инструмент", 500, 15, 5);
        hammer.ReduceQuantity(12); // Вызовет предупреждение

        store.FindByName("краска");
        store.CheckAllStock();
    }
}