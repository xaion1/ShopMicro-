using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopMicro.Cart.API.DTOs;
using ShopMicro.Cart.API.Services;

namespace ShopMicro.Cart.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]   
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = ClaimsHelper.GetUserId(User);
        return Ok(await _cartService.GetCartAsync(userId));
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(AddToCartRequest request)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var item = await _cartService.AddToCartAsync(userId, request);
        return Ok(item);
    }

    [HttpPut("items/{itemId}")]
    public async Task<IActionResult> UpdateQuantity(int itemId, UpdateCartItemRequest request)
    {
        if (request.Quantity <= 0) return BadRequest("Miktar 0'dan büyük olmalı.");

        var userId = ClaimsHelper.GetUserId(User);
        var success = await _cartService.UpdateQuantityAsync(userId, itemId, request.Quantity);
        return success ? NoContent() : NotFound();
    }

    [HttpDelete("items/{itemId}")]
    public async Task<IActionResult> RemoveItem(int itemId)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var success = await _cartService.RemoveItemAsync(userId, itemId);
        return success ? NoContent() : NotFound();
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var userId = ClaimsHelper.GetUserId(User);
        await _cartService.ClearCartAsync(userId);
        return NoContent();
    }
}