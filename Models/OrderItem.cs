using System.ComponentModel.DataAnnotations;

namespace OrdersApi.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Order? Order { get; set; }

    [Required]
    [MaxLength(200)]
    public string Nomenclature { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    [Required]
    [MaxLength(50)]
    public string Unit { get; set; } = string.Empty;
}
