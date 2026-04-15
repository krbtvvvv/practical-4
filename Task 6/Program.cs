using System;
using System.Collections.Generic;
using System.Text.Json;

class Player
{
    public string Name { get; set; }
    public Inventory Inventory { get; set; }
}

class Inventory
{
    public List<string> Items { get; set; }
}

class Program
{
    static void Main()
    {
        var player = new Player
        {
            Name = "Hero",
            Inventory = new Inventory { Items = new List<string> { "Sword", "Shield" } }
        };

        string json = JsonSerializer.Serialize(player, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);

        // Представим, что Inventory удалили вручную
        string brokenJson = "{\"Name\":\"Hero\"}";

        var loaded = JsonSerializer.Deserialize<Player>(brokenJson);

        // фикс
        loaded.Inventory ??= new Inventory();

        Console.WriteLine("Inventory исправлен");
    }
}