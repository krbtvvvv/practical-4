using System;
using System.Text.Json;
using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
enum OrderStatus
{
    Pending,
    Processing,
    Completed
}

class Order
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
}

class Program
{
    static void Main()
    {
        var order = new Order { Id = 1, Status = OrderStatus.Completed };

        string json = JsonSerializer.Serialize(order, new JsonSerializerOptions { WriteIndented = true });

        Console.WriteLine(json);

        var obj = JsonSerializer.Deserialize<Order>(json);
    }
}