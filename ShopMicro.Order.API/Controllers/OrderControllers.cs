using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMicro.Order.API.DTOs;
using ShopMicro.Order.API.Services;


namespace ShopMicro.Order.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var email = ClaimsHelper.GetUserEmail(User);
        var order = await _orderService.CreateOrderAsync(userId, email, request);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = ClaimsHelper.GetUserId(User);
        return Ok(await _orderService.GetMyOrdersAsync(userId));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var order = await _orderService.GetByIdAsync(id, userId);
        return order == null ? NotFound() : Ok(order);
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var success = await _orderService.UpdateStatusAsync(id, status);
        return success ? NoContent() : NotFound();
    }
}