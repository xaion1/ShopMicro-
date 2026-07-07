using Microsoft.AspNetCore.Mvc;
using ShopMicro.UI.Models;
using ShopMicro.WebUI.Services;
using static ShopMicro.UI.Models.AuthModels;


namespace ShopMicro.WebUI.Controllers;

public class AccountController : Controller
{
    private readonly GatewayApiService _api;

    public AccountController(GatewayApiService api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [ActionName("Login")]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var (success, data, error) = await _api.PostAsync<AuthResponse>("/api/auth/login", new
        {
            email = model.Email,
            password = model.Password
        });

        if (!success || data == null)
        {
            ViewBag.Error = "Email veya şifre hatalı.";
            return View(model);
        }

        SetAuthCookies(data);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [ActionName("Register")]
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        var (success, data, error) = await _api.PostAsync<AuthResponse>("/api/auth/register", new
        {
            fullName = model.FullName,
            email = model.Email,
            password = model.Password
        });

        if (!success || data == null)
        {
            ViewBag.Error = "Kayıt başarısız. Email zaten kayıtlı olabilir.";
            return View(model);
        }

        SetAuthCookies(data);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        Response.Cookies.Delete("jwt_token");
        Response.Cookies.Delete("user_name");
        return RedirectToAction("Index", "Home");
    }

    private void SetAuthCookies(AuthResponse data)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddHours(1)
        };

        Response.Cookies.Append("jwt_token", data.Token, cookieOptions);

 
        Response.Cookies.Append("user_name", data.FullName, new CookieOptions
        {
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddHours(1)
        });
    }
}