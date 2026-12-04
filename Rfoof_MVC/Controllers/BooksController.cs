using Microsoft.AspNetCore.Mvc;
using Rfoof_MVC.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Rfoof_MVC.Controllers
{
    public class BooksController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public BooksController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CreateAuthorizedClient()
        {
            var client = _httpClientFactory.CreateClient("RfoofApi");
            var token = HttpContext.Session.GetString("JWToken");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        // عرض كل الكتب (GET)
        public async Task<IActionResult> Index()
        {
            var client = CreateAuthorizedClient();
            var response = await client.GetAsync("api/Books");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "تعذر تحميل الكتب من الـ API.";
                return View(new List<BookViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var books = JsonSerializer.Deserialize<List<BookViewModel>>(json, _jsonOptions) ?? new List<BookViewModel>();
            return View(books);
        }

        // صفحة إضافة كتاب جديد
        [HttpGet]
        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken")))
                return RedirectToAction("Login", "Account");

            return View(new BookRequestViewModel());
        }

        // تنفيذ إضافة كتاب (POST + JWT Token)
        [HttpPost]
        public async Task<IActionResult> Create(BookRequestViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = CreateAuthorizedClient();
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/Books", content);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Account");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var errorDetails = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"فشل إضافة الكتاب: {errorDetails}";
            return View(model);
        }

        // صفحة تعديل كتاب
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken")))
                return RedirectToAction("Login", "Account");

            var client = CreateAuthorizedClient();
            var response = await client.GetAsync($"api/Books/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var book = JsonSerializer.Deserialize<BookViewModel>(json, _jsonOptions);
            if (book == null) return NotFound();

            var editModel = new BookRequestViewModel
            {
                Title = book.Title,
                Description = book.Description,
                Price = book.Price,
                AuthorId = book.AuthorId,
                CategoryId = book.CategoryId
            };

            ViewBag.BookId = id;
            return View(editModel);
        }

        // تنفيذ تعديل كتاب (PUT + JWT Token)
        [HttpPost]
        public async Task<IActionResult> Edit(int id, BookRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.BookId = id;
                return View(model);
            }

            var client = CreateAuthorizedClient();
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"api/Books/{id}", content);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Account");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var errorDetails = await response.Content.ReadAsStringAsync();
            ViewBag.BookId = id;
            ViewBag.Error = $"فشل تعديل الكتاب: {errorDetails}";
            return View(model);
        }

        // حذف كتاب (DELETE + JWT Token)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = CreateAuthorizedClient();
            var response = await client.DeleteAsync($"api/Books/{id}");

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return RedirectToAction("Login", "Account");

            return RedirectToAction(nameof(Index));
        }
    }
}