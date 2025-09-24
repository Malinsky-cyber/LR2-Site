using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;

/// <summary>
/// Інтерфейс для всіх рухів.
/// </summary>
interface IPerformable
{
    void Perform();
    void Animate();
}

/// <summary>
/// Базовий абстрактний клас для будь-якого танцювального руху.
/// Демонструє НАСЛІДУВАННЯ.
/// </summary>
abstract class DanceMove : IPerformable
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string[] AsciiArt { get; set; }

    protected DanceMove(string name, string description, string[] asciiArt)
    {
        Name = name;
        Description = description;
        AsciiArt = asciiArt;
    }

    public virtual void Perform()
    {
        Console.WriteLine($"{Name}: {Description}");
    }

    public virtual void Animate()
    {
        Console.Clear();
        Console.WriteLine($"--- {Name} ---\n");
        foreach (var line in AsciiArt)
            Console.WriteLine(line);
        Thread.Sleep(1000); // 1 секунда пауза для ефекту анімації
    }
}

/// <summary>
/// Рухи ніг
/// </summary>
class FootMove : DanceMove
{
    public FootMove(string name, string description, string[] asciiArt) : base(name, description, asciiArt) { }
}

/// <summary>
/// Стрибки
/// </summary>
class JumpMove : DanceMove
{
    public JumpMove(string name, string description, string[] asciiArt) : base(name, description, asciiArt) { }
}

/// <summary>
/// Пози та обертання
/// </summary>
class PoseMove : DanceMove
{
    public PoseMove(string name, string description, string[] asciiArt) : base(name, description, asciiArt) { }
}

/// <summary>
/// Клас бібліотеки танцювальних рухів.
/// Використовує ДЕРЕВО категорій.
/// </summary>
class DanceLibrary
{
    public List<FootMove> FootMoves { get; set; } = new();
    public List<JumpMove> JumpMoves { get; set; } = new();
    public List<PoseMove> PoseMoves { get; set; } = new();

    public Random random = new();

    public List<DanceMove> GenerateDance(int length = 7)
    {
        List<DanceMove> dance = new();
        if (length >= 7)
        {
            // Стандартний порядок 7 рухів: 3 ноги, 2 стрибки, 2 пози
            for (int i = 0; i < 3; i++) dance.Add(FootMoves[random.Next(FootMoves.Count)]);
            for (int i = 0; i < 2; i++) dance.Add(JumpMoves[random.Next(JumpMoves.Count)]);
            for (int i = 0; i < 2; i++) dance.Add(PoseMoves[random.Next(PoseMoves.Count)]);
        }
        else
        {
            // Якщо користувач задає довільну довжину <7
            for (int i = 0; i < length; i++)
            {
                int cat = random.Next(3);
                switch (cat)
                {
                    case 0: dance.Add(FootMoves[random.Next(FootMoves.Count)]); break;
                    case 1: dance.Add(JumpMoves[random.Next(JumpMoves.Count)]); break;
                    case 2: dance.Add(PoseMoves[random.Next(PoseMoves.Count)]); break;
                }
            }
        }
        return dance;
    }

    public void AddMove(string category, string name, string description, string[] asciiArt)
    {
        switch (category.ToLower())
        {
            case "foot": FootMoves.Add(new FootMove(name, description, asciiArt)); break;
            case "jump": JumpMoves.Add(new JumpMove(name, description, asciiArt)); break;
            case "pose": PoseMoves.Add(new PoseMove(name, description, asciiArt)); break;
            default: Console.WriteLine("Невідома категорія."); break;
        }
    }

    public void RemoveMove(string category, string name)
    {
        switch (category.ToLower())
        {
            case "foot": FootMoves.RemoveAll(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); break;
            case "jump": JumpMoves.RemoveAll(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); break;
            case "pose": PoseMoves.RemoveAll(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)); break;
        }
    }

    public void ShowAllMoves()
    {
        Console.WriteLine("\n--- Foot Moves ---");
        foreach (var m in FootMoves) m.Perform();

        Console.WriteLine("\n--- Jump Moves ---");
        foreach (var m in JumpMoves) m.Perform();

        Console.WriteLine("\n--- Pose Moves ---");
        foreach (var m in PoseMoves) m.Perform();
    }

    public void SaveToFile(string path)
    {
        var data = new
        {
            Foot = FootMoves,
            Jump = JumpMoves,
            Pose = PoseMoves
        };
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
        Console.WriteLine("✅ Рухи збережено у файл!");
    }

    public void LoadFromFile(string path)
    {
        if (!File.Exists(path)) { Console.WriteLine("Файл не знайдено."); return; }
        string json = File.ReadAllText(path);
        var data = JsonSerializer.Deserialize<Dictionary<string, List<JsonElement>>>(json);

        FootMoves.Clear();
        JumpMoves.Clear();
        PoseMoves.Clear();

        if (data.ContainsKey("Foot"))
        {
            foreach (var elem in data["Foot"])
                FootMoves.Add(new FootMove(elem.GetProperty("Name").GetString(), elem.GetProperty("Description").GetString(),
                    Array.Empty<string>()));
        }

        if (data.ContainsKey("Jump"))
        {
            foreach (var elem in data["Jump"])
                JumpMoves.Add(new JumpMove(elem.GetProperty("Name").GetString(), elem.GetProperty("Description").GetString(),
                    Array.Empty<string>()));
        }

        if (data.ContainsKey("Pose"))
        {
            foreach (var elem in data["Pose"])
                PoseMoves.Add(new PoseMove(elem.GetProperty("Name").GetString(), elem.GetProperty("Description").GetString(),
                    Array.Empty<string>()));
        }

        Console.WriteLine("✅ Рухи завантажено з файлу!");
    }
}

/// <summary>
/// Основна програма
/// </summary>
class Program
{
    static void Main()
    {
        DanceLibrary library = new();
        string filePath = "dance_moves.json";

        library.LoadFromFile(filePath);

        // --- Стандартні ASCII рухи для демонстрації (спрощено для прикладу)
        if (library.FootMoves.Count == 0)
        {
            library.FootMoves.AddRange(new List<FootMove>
            {
                new FootMove("Plié","Присідання", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    " / \\ "
                }),
                new FootMove("Relevé","Підйом на півпальці", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    "  |  "
                }),
                new FootMove("Tendu","Витягування ноги", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    " /   "
                }),
                new FootMove("Dégagé","Відрив ноги", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    "   \\ "
                }),
                new FootMove("Rond de jambe","Коло ногою", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    " ~   "
                }),
                new FootMove("Fondu","Опускання на одній нозі", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    "  |  "
                }),
                new FootMove("Frappé","Удар ногою", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    "  >  "
                }),
                new FootMove("Développé","Піднімання ноги", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    "  ^  "
                }),
                new FootMove("Grand battement","Великий мах ногою", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    " /\\  "
                })
            });
        }

        if (library.JumpMoves.Count == 0)
        {
            library.JumpMoves.AddRange(new List<JumpMove>
            {
                new JumpMove("Sauté","Стрибок", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    " / \\ "
                }),
                new JumpMove("Assemblé","Зібраний стрибок", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    " /\\ "
                }),
                new JumpMove("Jeté","Кидок ноги", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    " > \\ "
                })
            });
        }

        if (library.PoseMoves.Count == 0)
        {
            library.PoseMoves.AddRange(new List<PoseMove>
            {
                new PoseMove("Arabesque","Нога назад", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    "   \\ "
                }),
                new PoseMove("Attitude","Нога зігнута", new[]
                {
                    "  O  ",
                    " /|\\ ",
                    "  )  "
                }),
                new PoseMove("Pirouette","Обертання", new[]
                {
                    "  O  ",
                    " -|- ",
                    " / \\ "
                })
            });
        }

        while (true)
        {
            Console.WriteLine("\n=== DANCE APP 3.0 ===");
            Console.WriteLine("1. Згенерувати випадковий танець (7 рухів)");
            Console.WriteLine("2. Згенерувати танець довільної довжини");
            Console.WriteLine("3. Показати всі рухи");
            Console.WriteLine("4. Додати новий рух");
            Console.WriteLine("5. Видалити рух");
            Console.WriteLine("6. Зберегти рухи у файл");
            Console.WriteLine("7. Завантажити рухи з файлу");
            Console.WriteLine("8. Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                var dance = library.GenerateDance();
                foreach (var move in dance)
                    move.Animate();
            }
            else if (choice == "2")
            {
                Console.Write("Введіть кількість рухів: ");
                if (int.TryParse(Console.ReadLine(), out int len))
                {
                    var dance = library.GenerateDance(len);
                    foreach (var move in dance)
                        move.Animate();
                }
            }
            else if (choice == "3")
            {
                library.ShowAllMoves();
            }
            else if (choice == "4")
            {
                Console.Write("Категорія (foot/jump/pose): ");
                string cat = Console.ReadLine() ?? "";
                Console.Write("Назва: "); string name = Console.ReadLine() ?? "";
                Console.Write("Опис: "); string desc = Console.ReadLine() ?? "";
                // Для нових рухів ASCII поки пустий масив
                library.AddMove(cat, name, desc, Array.Empty<string>());
            }
            else if (choice == "5")
            {
                Console.Write("Категорія: "); string cat = Console.ReadLine() ?? "";
                Console.Write("Назва: "); string name = Console.ReadLine() ?? "";
                library.RemoveMove(cat, name);
            }
            else if (choice == "6")
            {
                library.SaveToFile(filePath);
            }
            else if (choice == "7")
            {
                library.LoadFromFile(filePath);
            }
            else if (choice == "8") break;
        }
    }
}
