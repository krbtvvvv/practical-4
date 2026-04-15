using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

class Author
{
    public string Name { get; set; }
    public List<Book> Books { get; set; }
}

class Book
{
    public string Title { get; set; }

    [JsonIgnore] // фикс
    public Author Author { get; set; }
}

class Program
{
    static void Main()
    {
        var author = new Author { Name = "Автор" };

        var book1 = new Book { Title = "Книга 1", Author = author };
        var book2 = new Book { Title = "Книга 2", Author = author };

        author.Books = new List<Book> { book1, book2 };

        string json = JsonSerializer.Serialize(author, new JsonSerializerOptions { WriteIndented = true });

        Console.WriteLine(json);
    }
}