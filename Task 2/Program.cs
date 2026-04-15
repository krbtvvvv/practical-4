using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double AverageScore { get; set; }
}

class Program
{
    static void Main()
    {
        var students = new List<Student>
        {
            new Student { Name = "Борис", Age = 20, AverageScore = 85 },
            new Student { Name = "Михайло", Age = 21, AverageScore = 90 },
            new Student { Name = "Ірина", Age = 19, AverageScore = 88 },
            new Student { Name = "Валерія", Age = 22, AverageScore = 91 },
            new Student { Name = "Лілія", Age = 20, AverageScore = 77 }
        };

        string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("students.json", json);

        string read = File.ReadAllText("students.json");
        var loaded = JsonSerializer.Deserialize<List<Student>>(read);

        foreach (var s in loaded)
        {
            Console.WriteLine($"{s.Name} {s.Age} {s.AverageScore}");
        }
    }
}