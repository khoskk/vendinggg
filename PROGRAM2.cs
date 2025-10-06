using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<Item> items = new List<Item>()
    {
        new Item("Сникерс", 60, 8),
        new Item("Твикс", 55, 7),
        new Item("Какао холодный", 90, 5),
        new Item("Милка", 75, 6),
        new Item("Холодный кофе", 120, 4),
        new Item("М&Ms", 85, 9),
        new Item("Баунти", 65, 6),
        new Item("Орео", 70, 7)
    };

    static int balance = 0;
    static int collectedMoney = 0;
    static List<int> acceptedCoins = new List<int> { 1, 2, 5, 10, 50, 100 };

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nАвтомат сладостей");
            Console.WriteLine("1 Показать товары");
            Console.WriteLine("2 Внести сумму");
            Console.WriteLine("3 Купить сладость");
            
            Console.WriteLine("4 Отмена (вернуть деньги)");
            Console.WriteLine("5 Админ");
            Console.WriteLine("0 Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? string.Empty;
            switch (choice)
            {
                case "1": ShowItems(); break;
                case "2": InsertCoin(); break;
                case "3": BuyItem(); break;
                case "4": Cancel(); break;
                case "5": AdminMode(); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор!"); break;
            }
        }
    }

    static void ShowItems()
    {
        Console.WriteLine("\nСладкие товары:");
        ConsoleColor defaultColor = Console.ForegroundColor;

        // Можно сделать разноцветно, чтобы выглядело ярче
        ConsoleColor[] colors = new ConsoleColor[]
        {
            ConsoleColor.Yellow, ConsoleColor.Cyan, ConsoleColor.Green,
            ConsoleColor.Magenta, ConsoleColor.Blue, ConsoleColor.Red,
            ConsoleColor.White, ConsoleColor.DarkYellow
        };

        for (int i = 0; i < items.Count; i++)
        {
            Console.ForegroundColor = colors[i % colors.Length];
            Console.Write($"{i + 1}. {items[i].Name}");
            Console.ForegroundColor = defaultColor;
            Console.WriteLine($" - {items[i].Price} руб (Штук осталось: {items[i].Quantity})");
        }

        Console.ForegroundColor = defaultColor;
        Console.WriteLine($"Ваш баланс: {balance} руб");
    }

    static void InsertCoin()
    {
        Console.WriteLine("Доступные номиналы: 1, 2, 5, 10, 50, 100");
        Console.Write("Введите номинал : ");
        if (int.TryParse(Console.ReadLine(), out int coin) && acceptedCoins.Contains(coin))
        {
            balance += coin;
            Console.WriteLine($"Баланс: {balance} руб");
        }
        else
        {
            Console.WriteLine("Неверный номинал");
        }
    }

    static void BuyItem()
    {
        ShowItems();
        Console.Write("Введите номер Товара (0 - выйти): ");
        if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 0)
            return;

        if (choice > 0 && choice <= items.Count)
        {
            Item selectedItem = items[choice - 1];

            if (selectedItem.Quantity == 0)
            {
                Console.WriteLine("Товара нет в наличии");
                return;
            }

            if (balance < selectedItem.Price)
            {
                Console.WriteLine("Недостаточно средств");
                return;
            }

            balance -= selectedItem.Price;
            selectedItem.Quantity--;
            collectedMoney += selectedItem.Price;

            Console.WriteLine($"Вы купили {selectedItem.Name}");
            Console.WriteLine($"Остаток на балансе: {balance} руб.");

            if (balance > 0)
            {
                Console.WriteLine("1. Продолжить покупки");
                Console.WriteLine("2. Вернуть сдачу");
                Console.Write("Выберите действие: ");
                string option = Console.ReadLine() ?? string.Empty;

                if (option == "2")
                {
                    Console.WriteLine($"Возвращено {balance} руб");
                    balance = 0;
                }
            }
        }
        else
        {
            Console.WriteLine("Неверный номер товара");
        }
    }

    static void Cancel()
    {
        if (balance > 0)
        {
            Console.WriteLine($"Операция отменена; Возвращено {balance} руб");
            balance = 0;
        }
        else
        {
            Console.WriteLine("Операция отменена; Баланс пуст");
        }
    }

    static void AdminMode()
    {
        Console.Write("Введите пароль админа: ");
        if (Console.ReadLine() != "TomBrady123")
        {
            Console.WriteLine("Неверный пароль");
            return;
        }

        while (true)
        {
            Console.WriteLine("\nПанель Админа:");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Удалить товар");




            
            Console.WriteLine("3. Посмотреть статистику");
            Console.WriteLine("4. Собрать деньги");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? string.Empty;
            switch (choice)
            {
                case "1": AddItem(); break;
                case "2": RemoveItem(); break;
                case "3": ShowStats(); break;
                case "4": CollectMoney(); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор"); break;
            }
        }
    }

    static void AddItem()
    {
        Console.Write("Введите название товара: ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Введите цену: ");
        if (!int.TryParse(Console.ReadLine(), out int price) || price <= 0)
        {
            Console.WriteLine("Некорректная цена");
            return;
        }

        Console.Write("Введите кол-во: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
        {
            Console.WriteLine("Некорректное кол-во");
            return;
        }

        items.Add(new Item(name, price, quantity));
        Console.WriteLine("Товар успешно добавлена");
    }

    static void RemoveItem()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Список товаров пуст");
            return;
        }

        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Name} - {items[i].Price} руб");
        }

        Console.Write("Введите номер сладости для удаления: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= items.Count)
        {
            items.RemoveAt(index - 1);
            Console.WriteLine("Товар удален");
        }
        else
        {
            Console.WriteLine("Неверный номер товара");
        }
    }

    static void ShowStats()
    {
        Console.WriteLine($"Общая выручка: {collectedMoney} руб");
        Console.WriteLine("Остатки товаров:");
        foreach (var item in items)
        {
            Console.WriteLine($"- {item.Name}: {item.Quantity} шт");
        }
    }

    static void CollectMoney()
    {
        Console.WriteLine($"Собрано {collectedMoney} руб");
        collectedMoney = 0;
        Console.WriteLine("Деньги собраны, касса пуста");
    }
}

class Item
{
    public string Name { get; }
    public int Price { get; }
    public int Quantity { get; set; }

    public Item(string name, int price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}
