using System;
using System.Text.Json;

class Player
{
    public string Name { get; set; }
    public int Level { get; set; } = 1;
}

class Program
{
    static void Main()
    {
        // старый JSON
        string oldJson = "{\"Name\":\"Hero\"}";

        var player = JsonSerializer.Deserialize<Player>(oldJson);

        Console.WriteLine($"{player.Name} Level: {player.Level}");
    }
}