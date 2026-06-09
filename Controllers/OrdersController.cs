using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersApi.Data;
using OrdersApi.Dtos;
using OrdersApi.Models;

namespace OrdersApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderSummaryDto>>> GetOrders()
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.OrderDate)
            .Select(order => new OrderSummaryDto(
                order.Id,
                order.OrderDate,
                order.Department,
                order.Items.Count))
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await dbContext.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        return Ok(ToDto(order));
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto request)
    {
        if (!IsRequestValid(request))
        {
            return ValidationProblem(ModelState);
        }

        var order = new Order
        {
            OrderDate = request.OrderDate,
            Department = request.Department.Trim(),
            Items = request.Items.Select(item => new OrderItem
            {
                Nomenclature = item.Nomenclature.Trim(),
                Quantity = item.Quantity,
                Unit = item.Unit.Trim()
            }).ToList()
        };

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, ToDto(order));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await dbContext.Orders.FindAsync(id);

        if (order is null)
        {
            return NotFound();
        }

        dbContext.Orders.Remove(order);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    private bool IsRequestValid(CreateOrderDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Department))
        {
            ModelState.AddModelError(nameof(request.Department), "Department не должен быть пустым.");
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            ModelState.AddModelError(nameof(request.Items), "Заказ должен содержать хотя бы одну строку.");
            return false;
        }

        for (var i = 0; i < request.Items.Count; i++)
        {
            var item = request.Items[i];
            if (string.IsNullOrWhiteSpace(item.Nomenclature))
            {
                ModelState.AddModelError($"Items[{i}].Nomenclature", "Nomenclature не должен быть пустым.");
            }

            if (item.Quantity <= 0)
            {
                ModelState.AddModelError($"Items[{i}].Quantity", "Quantity должен быть больше 0.");
            }

            if (string.IsNullOrWhiteSpace(item.Unit))
            {
                ModelState.AddModelError($"Items[{i}].Unit", "Unit не должен быть пустым.");
            }
        }

        return ModelState.IsValid;
    }

    private static OrderDto ToDto(Order order) =>
        new(
            order.Id,
            order.OrderDate,
            order.Department,
            order.Items.Select(item => new OrderItemDto(
                item.Id,
                item.Nomenclature,
                item.Quantity,
                item.Unit)).ToList());
}
