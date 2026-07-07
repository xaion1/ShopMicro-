using Microsoft.AspNetCore.Mvc;
using ShopMicro.Product.API.Services;

namespace ShopMicro.Product.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ProductService _productService;

    public CategoriesController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _productService.GetCategoriesAsync());
}