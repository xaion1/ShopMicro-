using Microsoft.AspNetCore.Mvc;
using ShopMicro.WebUI.Services;
using static ShopMicro.UI.Models.ProductModels;

namespace ShopMicro.WebUI.Controllers;

public class HomeController : Controller
{
    private readonly GatewayApiService _api;

    public HomeController(GatewayApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(int? categoryId)
    {
        var endpoint = categoryId.HasValue
            ? $"/api/products?categoryId={categoryId}"
            : "/api/products";

        var products = await _api.GetAsync<List<ProductViewModel>>(endpoint) ?? new();
        var categories = await _api.GetAsync<List<CategoryViewModel>>("/api/categories") ?? new();

        ViewBag.Categories = categories;
        ViewBag.SelectedCategoryId = categoryId;

        return View(products);
    }
}