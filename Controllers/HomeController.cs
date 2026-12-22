using CampusLib.Models.Interfaces;
using CampusLib.Services;
using CampusLib.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using CampusLib.Models;

namespace CampusLib.Controllers;

public class HomeController : Controller
{
    private readonly IBookRepository _books;
    private readonly ICatalogReadService _catalogRead;

    public HomeController(IBookRepository books, ICatalogReadService catalogRead)
    {
        _books = books;
        _catalogRead = catalogRead;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new CatalogViewModel { Books = await _books.GetFeaturedAsync(8) };
        ViewBag.TotalBookTitles = await _catalogRead.GetTotalBookTitlesAsync();
        ViewBag.AvailableCopies = await _catalogRead.GetAvailableCopiesAsync();
        ViewBag.DepartmentCount = await _catalogRead.GetDepartmentCountAsync();
        return View(vm);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
    });
}
