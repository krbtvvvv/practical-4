using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class TaskItem
{
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
}

class Program
{
    static void Main()
    {
        List<TaskItem> tasks = new List<TaskItem>();
        string filePath = "tasks.json";

        // Загрузка
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }

        while (true)
        {
            Console.WriteLine("\n1 - Додати");
            Console.WriteLine("2 - Завершити");
            Console.WriteLine("3 - Показати");
            Console.WriteLine("4 - Вийти");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Назва: ");
                string title = Console.ReadLine();

                tasks.Add(new TaskItem { Title = title, IsCompleted = false });
            }
            else if (choice == "2")
            {
                for (int i = 0; i < tasks.Count; i++)
                    Console.WriteLine($"{i}: {tasks[i].Title}");

                int index = int.Parse(Console.ReadLine());
                tasks[index].IsCompleted = true;
            }
            else if (choice == "3")
            {
                foreach (var t in tasks)
                    Console.WriteLine($"{t.Title} - {(t.IsCompleted ? "✔" : "❌")}");
            }
            else if (choice == "4")
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(tasks, options);
                File.WriteAllText(filePath, json);
                break;
            }
        }
    }
}