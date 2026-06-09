using System.ComponentModel.DataAnnotations;

namespace OrdersApi.Dtos;

public record OrderSummaryDto(
    int Id,
    DateOnly OrderDate,
    string Department,
    int ItemsCount);

public record OrderDto(
    int Id,
    DateOnly OrderDate,
    string Department,
    IReadOnlyCollection<OrderItemDto> Items);

public record CreateOrderDto(
    DateOnly OrderDate,
    [Required, MaxLength(200)] string Department,
    [Required, MinLength(1)] List<CreateOrderItemDto> Items);
