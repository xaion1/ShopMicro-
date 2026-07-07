using Microsoft.AspNetCore.Mvc;
using ShopMicro.WebUI.Services;
using static ShopMicro.UI.Models.CartModels;
using static ShopMicro.UI.Models.OrderModels;

namespace ShopMicro.WebUI.Controllers;

public class OrderController : Controller
{
    private readonly GatewayApiService _api;

    public OrderController(GatewayApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        if (Request.Cookies["jwt_token"] == null)
            return RedirectToAction("Login", "Account");

        var orders = await _api.GetAsync<List<OrderViewModel>>("/api/orders/my") ?? new();
        return View(orders);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string shippingAddress)
    {
        if (string.IsNullOrEmpty(shippingAddress))
            return RedirectToAction("Index", "Cart");

        var cart = await _api.GetAsync<CartSummaryViewModel>("/api/cart");
        if (cart == null || cart.Items.Count == 0)
            return RedirectToAction("Index", "Cart");

        var orderRequest = new
        {
            shippingAddress,
            items = cart.Items.Select(i => new
            {
                productId = i.ProductId,
                productName = i.ProductName,
                unitPrice = i.ProductPrice,
                quantity = i.Quantity
            })
        };

        var (success, _, error) = await _api.PostAsync<object>("/api/orders", orderRequest);

        if (success)
        {
            await _api.DeleteAsync("/api/cart");
            return RedirectToAction("Index", "Order");
        }

      
        return RedirectToAction("Index", "Cart");
    }
}