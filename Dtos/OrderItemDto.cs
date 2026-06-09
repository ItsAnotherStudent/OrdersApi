using System.ComponentModel.DataAnnotations;

namespace OrdersApi.Dtos;

public record OrderItemDto(
    int Id,
    string Nomenclature,
    decimal Quantity,
    string Unit);

public record CreateOrderItemDto(
    [Required, MaxLength(200)] string Nomenclature,
    [Range(0.01, double.MaxValue)] decimal Quantity,
    [Required, MaxLength(50)] string Unit);
