using CampusLib.Models.Interfaces;
using CampusLib.ViewModels;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace CampusLib.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepository _books;
        private readonly ICategoryRepository _categories;

        public BooksController(IBookRepository books, ICategoryRepository categories)
        {
            _books = books;
            _categories = categories;
        }

        public async Task<IActionResult> Index(string? q, int? categoryId, bool availableOnly = false)
        {
            var vm = new CatalogViewModel
            {
                Books = await _books.GetAllAsync(q, categoryId, availableOnly),
                Categories = await _categories.GetAllWithBookCountAsync(),
                SearchQuery = q,
                SelectedCategoryId = categoryId,
                AvailableOnly = availableOnly
            };
            return View(vm);
        }

        // AJAX endpoint returning partial HTML cards for live filtering
        [HttpGet]
        public async Task<IActionResult> SearchPartial(string? q, int? categoryId, bool availableOnly = false)
        {
            var results = await _books.GetAllAsync(q, categoryId, availableOnly);
            return PartialView("_BookGridPartial", results);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _books.GetByIdAsync(id);
            if (book is null) return NotFound();

            var recentlyViewed = HttpContext.Session.GetString("RecentlyViewedBooks");
            var ids = string.IsNullOrWhiteSpace(recentlyViewed)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(recentlyViewed) ?? new List<int>();
            ids.Remove(id);
            ids.Insert(0, id);
            HttpContext.Session.SetString("RecentlyViewedBooks", JsonSerializer.Serialize(ids.Take(5)));

            return View(book);
        }
    }
}
