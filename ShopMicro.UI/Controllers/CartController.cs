using Microsoft.AspNetCore.Mvc;
using ShopMicro.WebUI.Services;
using static ShopMicro.UI.Models.CartModels;

namespace ShopMicro.WebUI.Controllers;

public class CartController : Controller
{
    private readonly GatewayApiService _api;

    public CartController(GatewayApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        if (Request.Cookies["jwt_token"] == null)
            return RedirectToAction("Login", "Account");

        var cart = await _api.GetAsync<CartSummaryViewModel>("/api/cart") ?? new();
        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddToCartViewModel model)
    {
        if (Request.Cookies["jwt_token"] == null)
            return RedirectToAction("Login", "Account");

        await _api.PostAsync<object>("/api/cart/items", new
        {
            productId = model.ProductId,
            productName = model.ProductName,
            productPrice = model.ProductPrice,
            productImageUrl = model.ProductImageUrl,
            quantity = model.Quantity
        });

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int itemId, int quantity)
    {
        if (quantity <= 0)
            await _api.DeleteAsync($"/api/cart/items/{itemId}");
        else
            await _api.PutAsync($"/api/cart/items/{itemId}", new { quantity });

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> RemoveItem(int itemId)
    {
        await _api.DeleteAsync($"/api/cart/items/{itemId}");
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Clear()
    {
        await _api.DeleteAsync("/api/cart");
        return RedirectToAction("Index");
    }
}