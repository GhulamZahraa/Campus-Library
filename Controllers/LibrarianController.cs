using CampusLib.Models;
using CampusLib.Models.Interfaces;
using CampusLib.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using CampusLib.Hubs;
using CampusLib.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using CampusLib.Services;

namespace CampusLib.Controllers
{
    [Authorize(Policy = "CatalogManagement")]
    public class LibrarianController : Controller
    {
        private readonly IBookRepository _books;
        private readonly ICategoryRepository _categories;
        private readonly ICirculationRepository _circulation;
        private readonly ApplicationDbContext _db;
        private readonly IHubContext<NotificationHub> _hub;
        private readonly IMemoryCache _cache;

        public LibrarianController(
            IBookRepository books,
            ICategoryRepository categories,
            ICirculationRepository circulation, ApplicationDbContext db, IHubContext<NotificationHub> hub, IMemoryCache cache)
        {
            _books = books;
            _categories = categories;
            _circulation = circulation;
            _db = db;
            _hub = hub;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _books.GetAllAsync();
            var requests = await _circulation.GetAllRequestsAsync();
            var issues = await _circulation.GetAllIssuesAsync();

            var vm = new LibrarianDashboardViewModel
            {
                TotalCatalogCopies = books.Sum(b => b.TotalCopies),
                PendingRequestsCount = requests.Count(r => r.Status == RequestStatus.Pending),
                ActiveIssuesCount = issues.Count(i => i.Status != IssueStatus.Returned),
                Books = books,
                Categories = await _categories.GetAllWithBookCountAsync(),
                Requests = requests,
                Issues = issues
            };
            return View(vm);
        }
        public async Task<IActionResult> ManageBooks()
        {
            ViewBag.Categories = await _categories.GetAllWithBookCountAsync();
            return View(await _books.GetAllAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(string name, string? description)
        {
            name = name?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["StatusMessage"] = "Category name is required.";
                return RedirectToAction(nameof(ManageBooks));
            }

            var existing = await _categories.GetAllWithBookCountAsync();

            if (existing.Any(c =>
                string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                TempData["StatusMessage"] = "Category already exists.";
                return RedirectToAction(nameof(ManageBooks));
            }

            await _categories.AddAsync(new Category
            {
                Name = name,
                Wing = "Computing Collection",
                Description = description?.Trim() ?? ""
            });

            TempData["StatusMessage"] = "New category added successfully.";

            return RedirectToAction(nameof(ManageBooks));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBook(Book model)
        {
            model.AvailableCopies = model.TotalCopies;
            await _books.AddAsync(model);
            _cache.Remove(CatalogCacheKeys.FeaturedBooks);
            TempData["StatusMessage"] = $"Added \"{model.Title}\" to catalog.";
            return RedirectToAction(nameof(ManageBooks));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBook(int id)
        {
            _cache.Remove(CatalogCacheKeys.FeaturedBooks);
            await _books.DeleteAsync(id);
            TempData["StatusMessage"] = "Volume removed from catalog.";
            return RedirectToAction(nameof(ManageBooks));
        }

        public async Task<IActionResult> IssueRequests()
        {
            return View(await _circulation.GetAllRequestsAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRequest(int requestId)
        {
            var request = await _db.BookRequests.AsNoTracking().FirstOrDefaultAsync(r => r.Id == requestId);
            var (success, message) = await _circulation.ApproveRequestAsync(requestId);
            TempData["StatusMessage"] = message;
            if (success)
            {
                _cache.Remove(CatalogCacheKeys.FeaturedBooks);
                if (request is not null)
                    await _hub.Clients.Group($"user-{request.UserId}").SendAsync("ReceiveNotification",
                        "Your book request has been approved and the book has been issued.");
            }
            return RedirectToAction(nameof(IssueRequests));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRequest(int requestId)
        {
            var request = await _db.BookRequests.AsNoTracking().FirstOrDefaultAsync(r => r.Id == requestId);
            await _circulation.RejectRequestAsync(requestId);
            if (request is not null)
                await _hub.Clients.Group($"user-{request.UserId}").SendAsync("ReceiveNotification",
                    "Your book request was declined by the librarian.");
            TempData["StatusMessage"] = "Request declined.";
            return RedirectToAction(nameof(IssueRequests));
        }

        public async Task<IActionResult> ManageIssues()
        {
            return View(await _circulation.GetAllIssuesAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int issueId)
        {
            var issue = await _db.BookIssues.AsNoTracking().Include(i => i.Book).FirstOrDefaultAsync(i => i.Id == issueId);
            await _circulation.ReturnBookAsync(issueId);
            if (issue is not null)
                await _hub.Clients.Group($"user-{issue.UserId}").SendAsync("ReceiveNotification", $"Your return for '{issue.Book?.Title}' has been recorded. Thank you!");
            _cache.Remove(CatalogCacheKeys.FeaturedBooks);
            TempData["StatusMessage"] = "Book returned to shelf.";
            return RedirectToAction(nameof(ManageIssues));
        }
    }
}
