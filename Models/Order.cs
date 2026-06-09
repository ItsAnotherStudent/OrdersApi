using System.ComponentModel.DataAnnotations;

namespace OrdersApi.Models;

public class Order
{
    public int Id { get; set; }

    public DateOnly OrderDate { get; set; }

    [Required]
    [MaxLength(200)]
    public string Department { get; set; } = string.Empty;

    public List<OrderItem> Items { get; set; } = [];
}
