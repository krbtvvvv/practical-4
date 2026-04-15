using System;
using System.IO;
using System.Text.Json;

class Player
{
    public string Name { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            string json = File.ReadAllText("data.json");
            var obj = JsonSerializer.Deserialize<Player>(json);
        }
        catch (JsonException)
        {
            Console.WriteLine("Помилка JSON! Файл пошкоджений.");
        }
        catch (Exception)
        {
            Console.WriteLine("Інша помилка.");
        }
    }
}