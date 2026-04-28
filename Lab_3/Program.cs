using System;
using System.Collections.Generic;
using System.Linq;

public static class MedicineExtensions
{
    public static decimal TotalValue(this IEnumerable<Medicine> meds)
    {
        return meds.Sum(m => (decimal)m.price * m.quantity);
    }
}

public class MedicineQuantityComparer : IComparer<Medicine>
{
    public int Compare(Medicine x, Medicine y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x == null) return -1;
        if (y == null) return 1;
        
        return x.quantity.CompareTo(y.quantity);
    }
}


class Program
{
    static void Main()
    {
        ModelTests data = new ModelTests();
        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine(String.Format("| {0,-15} | {1,-12} | {2,-7} | {3,-10} |", "Назва", "Категорія ID", "Ціна", "Кількість"));
        Console.WriteLine("---------------------------------------------------------");

        foreach (var m in data.Medicines)
        {
            string info = String.Format("| {0,-15} | {1,-12} | {2,-7} | {3,-10} |", 
                                        m.name, 
                                        m.CategoryId, 
                                        m.price, 
                                        m.quantity);
            Console.WriteLine(info);
        }
        Console.WriteLine("---------------------------------------------------------");

        // А. Створення словника для швидкого доступу до медикаментів за назвою (ToDictionary)
        Dictionary<string, Medicine> medicineLookup = data.Medicines
            .ToDictionary(m => m.name, m => m);

        // В. Створення словника категорій з медикаментами (ToDictionary)
        Dictionary<Guid, List<Medicine>> categoriesDict = data.Categories
            .ToDictionary(
                c => Guid.NewGuid(), 
                c => data.Medicines.Where(m => m.CategoryId == c.ID).ToList()
            );

        // 1. Queue
        Queue<Medicine> medicineQueue = new Queue<Medicine>(data.Medicines);
        Console.WriteLine($"\nЧерга: додано {medicineQueue.Count} товарів.");
        var processedMed = medicineQueue.Dequeue(); // Витягуємо перший елемент
        Console.WriteLine(String.Format("Обслуговується перший товар з черги: {0}", processedMed.name));

        // 2. Stack 
        Stack<Medicine> medicineStack = new Stack<Medicine>();
        medicineStack.Push(data.Medicines.First());
        medicineStack.Push(data.Medicines.Last());
        var lastIn = medicineStack.Pop(); // Витягуємо останній доданий елемент
        Console.WriteLine(String.Format("Витягнуто зі стеку (останній доданий): {0}", lastIn.name));

        // 3. HashSet 
        HashSet<int> uniqueCategoryIds = new HashSet<int>();
        foreach(var m in data.Medicines) 
        {
            uniqueCategoryIds.Add(m.CategoryId);
        }
        Console.WriteLine(String.Format("Унікальних ID категорій у HashSet: {0}", uniqueCategoryIds.Count));

        // 4. SortedList
        SortedList<string, int> sortedCategories = new SortedList<string, int>();
        foreach (var cat in data.Categories)
        {
            sortedCategories.Add(cat.Name, cat.ID);
        }
        Console.WriteLine("Категорії в SortedList (відсортовані за назвою):");
        foreach (var kvp in sortedCategories)
        {
            Console.WriteLine(String.Format("- {0} (ID: {1})", kvp.Key, kvp.Value));
        }




        // Вибірка членів елементів котрі відповідають умові (Where, Select)
        var lowStockNames = data.Medicines
            .Where(m => m.quantity < 25)
            .Select(m => m.name);
     
        Console.WriteLine("Медикаменти яких залишився менше 25 одиниць:");
        foreach (var name in lowStockNames) 
            Console.WriteLine(String.Format("- {0}", name));

        // Поєднання медикаментів з їх категоріями за ID (Join)
        var medWithCategory = data.Medicines.Join(
            data.Categories, 
            m => m.CategoryId, 
            c => c.ID, 
            (m, c) => new { Medicine = m.name, Category = c.Name }
        );

        // Вивід перших 5-ти (Take) медикаментів з їх категоріями
        Console.WriteLine("\nМедикаменти та їх категорії:");
        foreach (var item in medWithCategory.Take(5))
            Console.WriteLine(String.Format("{0} знаходиться в категорії {1}", item.Medicine, item.Category));


        // Підрахунок спільних значень для медикаментів (Sum, Average, Max, Aggregate)
        int totalQuantity = data.Medicines.Sum(m => m.quantity);
        double avgPrice = data.Medicines.Average(m => m.price);
        decimal maxPrice = data.Medicines.Max(m => m.price);
        
        // Розрахунок загальної вартість складу (Aggregate)
        decimal inventoryValue = data.Medicines.Aggregate(0m, (total, m) => total + (m.price * m.quantity));
        
        decimal CategoryLowPrice = data.Medicines.GroupBy(m => m.CategoryId)
            .Select(g => new { CategoryId = g.Key, MinPrice = g.Min(m => m.price) })
            .Min(g => g.MinPrice);
        Console.WriteLine("\nДані складу:");
        Console.WriteLine(String.Format("Загальна кількість: {0}, Середня ціна: {1:F2}, Максимальна ціна: {2}", totalQuantity, avgPrice, maxPrice));
        Console.WriteLine(String.Format("Загальна вартість медикаментів: {0}", inventoryValue));


        // Групування категорій та списків ліків у кожній категорії (GroupBy)
        var categoriesWithMedicines = data.Categories.GroupJoin(
            data.Medicines,
            category => category.ID,
            medicine => medicine.CategoryId,
            (category, medsGroup) => new 
            { 
                CategoryName = category.Name, 
                MedsCount = medsGroup.Count(),
                AveragePrice = medsGroup.Any() ? medsGroup.Average(m => m.price) : 0
            }
        );

        Console.WriteLine("\nРезультат групування категорій з медикаментами:");
        foreach (var item in categoriesWithMedicines)
        {
            Console.WriteLine(String.Format("Категорія: {0} | Товарів: {1} | Сер. ціна: {2:F2}", 
                item.CategoryName, item.MedsCount, item.AveragePrice));
        }

        // Сортування категорій за кількістю медикаментів у кожній категорії (OrderBy, ThenBy)
        var categoriesSortedByMedCount = data.Categories
            .OrderByDescending(cat => data.Medicines.Count(m => m.CategoryId == cat.ID))
            .ThenBy(cat => cat.Name) // якщо кількість однакова — сортуємо за назвою
            .ToList();

        Console.WriteLine("\nКатегорії, відсортовані за кількістю ліків:");
        foreach (var cat in categoriesSortedByMedCount)
        {
            int count = data.Medicines.Count(m => m.CategoryId == cat.ID);
            // Використовуємо String.Format згідно з пунктом 3 завдання
            Console.WriteLine(String.Format("Категорія: {0,-15} | Кількість ліків у базі: {1}", cat.Name, count));
        }

        // Перевірки (Any, All, Contains)
        // Чи є медикаменти з ціною більше 100? 
        bool hasExpensiveMeds = data.Medicines.Any(m => m.price > 100);
        // Чи всі медикаменти в наявності?
        bool allInStock = data.Medicines.All(m => m.quantity > 0);
        
        Console.WriteLine(String.Format("\nЧи є ліки дорожче 100: {0}", hasExpensiveMeds ? "Так" : "Ні"));
        Console.WriteLine(String.Format("Чи все є в наявності: {0}", allInStock ? "Так" : "Ні"));


        // Доступання до медикаментів за порядком списку та умовою (First, Single, ElementAt)
        try 
        {
            var firstMed = data.Medicines.FirstOrDefault(m => m.name.StartsWith("A"));
            var specificMed = data.Medicines.ElementAt(2); // Елемент за індексом
            Console.WriteLine(String.Format("\nПерший медикамент на 'A': {0}", firstMed?.name));
            Console.WriteLine(String.Format("Елемент за індексом 2: {0}", specificMed.name));
        }
        catch (Exception ex) { Console.WriteLine(String.Format("Помилка: {0}", ex.Message)); }


        // Перевірка на дублікати (Distinct, Except, Intersect)
        var categoriesWithMeds = data.Medicines.Select(m => m.CategoryId).Distinct().ToArray();
        
        var expensivePart = data.Medicines.OrderBy(m => m.price).Except(data.Medicines.Where(m => m.price < 50)).ToArray();

        Console.WriteLine("\nСловник створений через LINQ:");
        Console.WriteLine(String.Format("Всього категорій у словнику: {0}", categoriesDict.Count));

        var sortedByComparer = data.Medicines
            .OrderBy(m => m, new MedicineQuantityComparer())
            .ToArray();

        Console.WriteLine("\nСортування через IComparer (за кількістю):");
        foreach (var med in sortedByComparer)
        {
            Console.WriteLine(String.Format("{0} - Кількість: {1}", med.name, med.quantity));
        }
    }
}

public class Medicine
{
    public string name { get; set; }
    public int CategoryId { get; set; }
    public int price { get; set; }
    public int quantity { get; set; }

    public Medicine(string name, int categoryId, int price, int quantity)
    {
        this.name = name;
        this.CategoryId = categoryId;
        this.price = price;
        this.quantity = quantity;
    }
}

public class Category
{
    public string Name { get; set; }
    public int ID { get; set; }

    public Category(int id, string name)
    {
        ID = id;
        Name = name;
    }
}

public class ModelTests
{
    public List<Category> Categories
    {
        get
        {
            return new List<Category>()
            {
                new Category(1, "Antibiotics"),
                new Category(2, "Painkillers"),
                new Category(3, "Vitamins"),
            };
        }
    }

    public List<Medicine> Medicines
    {
        get
        {
            return new List<Medicine>()
            {
                new Medicine("Amoxicillin", 1, 120, 10),
                new Medicine("Ibuprofen", 2, 80, 25),
                new Medicine("Paracetamol", 2, 60, 30),
                new Medicine("Vitamin C", 3, 50, 40),
                new Medicine("Vitamin D", 3, 70, 20),
                new Medicine("Aspirin", 2, 65, 15),
                new Medicine("Azithromycin", 1, 150, 5),
            };
        }
    }
}