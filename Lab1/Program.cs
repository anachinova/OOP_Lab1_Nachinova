using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

class Program
{
    static List<GameCharacter> characters = new List<GameCharacter>();
    static int maxCount;

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введіть максимальну кількість персонажів (N > 0): ");
        while (!int.TryParse(Console.ReadLine(), out maxCount) || maxCount <= 0)
            Console.Write("Помилка! Введіть коректне N: ");

        while (true)
        {
            Console.WriteLine("\n1 – Додати об'єкт");
            Console.WriteLine("2 – Переглянути всі об'єкти");
            Console.WriteLine("3 – Знайти об'єкт");
            Console.WriteLine("4 – Продемонструвати поведінку");
            Console.WriteLine("5 – Видалити об'єкт");
            Console.WriteLine("0 – Вийти");

            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddCharacter(); break;
                case "2": ShowAll(); break;
                case "3": FindCharacter(); break;
                case "4": DemonstrateBehavior(); break;
                case "5": DeleteCharacter(); break;
                case "0":
                    Console.WriteLine("Роботу програми завершено.");
                    return;
                default:
                    Console.WriteLine("Невірний пункт меню.");
                    break;
            }
        }
    }

    static void AddCharacter()
    {
        if (characters.Count >= maxCount)
        {
            Console.WriteLine("Досягнуто максимальну кількість об'єктів.");
            return;
        }

        GameCharacter c = new GameCharacter();

        Console.Write("Ім'я: ");
        string name = Console.ReadLine();
        if (string.IsNullOrEmpty(name) || name.Length < 3 || name.Length > 12 || !Regex.IsMatch(name, @"^[A-Za-z]+$"))
        {
            Console.WriteLine("Некоректне ім'я.");
            return;
        }
        c.Name = name;

        Console.Write("Рівень (1–100): ");
        if (!int.TryParse(Console.ReadLine(), out int level) || level < 1 || level > 100)
        {
            Console.WriteLine("Некоректний рівень.");
            return;
        }
        c.Level = level;

        Console.Write("Здоров'я (0–100): ");
        if (!int.TryParse(Console.ReadLine(), out int health) || health < 0 || health > 100)
        {
            Console.WriteLine("Некоректне здоров'я.");
            return;
        }
        c.Health = health;

        Console.WriteLine("Клас персонажа:");
        foreach (var e in Enum.GetValues(typeof(CharacterClass)))
            Console.WriteLine($"{(int)e} – {e}");

        if (!int.TryParse(Console.ReadLine(), out int cls) || !Enum.IsDefined(typeof(CharacterClass), cls))
        {
            Console.WriteLine("Некоректний клас.");
            return;
        }
        c.CharacterClass = (CharacterClass)cls;

        characters.Add(c);
        Console.WriteLine("Персонаж доданий.");
    }

    static void ShowAll()
    {
        if (characters.Count == 0)
        {
            Console.WriteLine("Об'єктів немає.");
            return;
        }

        Console.WriteLine("Name         | Class    | Lvl | HP  | State");
        Console.WriteLine("--------------------------------------------");
        foreach (var c in characters)
            Console.WriteLine(c.GetInfo());
    }

    static void FindCharacter()
    {
        Console.Write("Введіть ім'я для пошуку: ");
        string name = Console.ReadLine();

        var found = characters.FindAll(c => c.Name == name);
        if (found.Count == 0)
        {
            Console.WriteLine("Об'єкт не знайдено.");
            return;
        }

        foreach (var c in found)
            Console.WriteLine(c.GetInfo());
    }

    static void DemonstrateBehavior()
    {
        if (characters.Count == 0)
        {
            Console.WriteLine("Об'єктів немає.");
            return;
        }

        characters[0].Attack();
        characters[0].TakeDamage(20);
        Console.WriteLine("Після атаки:");
        Console.WriteLine(characters[0].GetInfo());
    }

    static void DeleteCharacter()
    {
        Console.Write("Введіть ім'я персонажа для видалення: ");
        string name = Console.ReadLine();

        int removed = characters.RemoveAll(c => c.Name == name);
        Console.WriteLine(removed == 0
            ? "Об'єктів не знайдено."
            : $"Видалено {removed} об'єкт(и).");
    }
}

