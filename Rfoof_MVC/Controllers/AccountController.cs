using Microsoft.AspNetCore.Mvc;
using Rfoof_MVC.Models;
using System.Text;
using System.Text.Json;

namespace Rfoof_MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient("RfoofApi");
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/account/login", content);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<NewUserResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (user != null && !string.IsNullOrEmpty(user.Token))
                {
                    HttpContext.Session.SetString("JWToken", user.Token);
                    HttpContext.Session.SetString("UserName", user.UserName);
                    return RedirectToAction("Index", "Books");
                }
            }

            ViewBag.Error = "اسم المستخدم أو كلمة المرور غير صحيحة";
            return View(model);
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient("RfoofApi");
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/account/register", content);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<NewUserResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (user != null && !string.IsNullOrEmpty(user.Token))
                {
                    HttpContext.Session.SetString("JWToken", user.Token);
                    HttpContext.Session.SetString("UserName", user.UserName);
                    return RedirectToAction("Index", "Books");
                }
            }

            ViewBag.Error = "فشل إنشاء الحساب (تأكدي أن كلمة المرور تحتوي على حرف كبير وصغير ورقم ورمز)";
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}