using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Dog), "dog")]
[JsonDerivedType(typeof(Cat), "cat")]
abstract class Animal
{
    public string Name { get; set; }
}

class Dog : Animal
{
    public int BarkVolume { get; set; }
}

class Cat : Animal
{
    public int Lives { get; set; }
}

class Program
{
    static void Main()
    {
        var animals = new List<Animal>
        {
            new Dog { Name = "Rex", BarkVolume = 10 },
            new Cat { Name = "Murka", Lives = 9 }
        };

        string json = JsonSerializer.Serialize(animals, new JsonSerializerOptions { WriteIndented = true });

        Console.WriteLine(json);

        var result = JsonSerializer.Deserialize<List<Animal>>(json);
    }
}