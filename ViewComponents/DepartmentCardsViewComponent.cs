using CampusLib.Data;
using CampusLib.Models;
using CampusLib.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CampusLib.ViewComponents;

public class DepartmentCardsViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly ILogger<DepartmentCardsViewComponent> _logger;

    public DepartmentCardsViewComponent(ApplicationDbContext db, IMemoryCache cache, ILogger<DepartmentCardsViewComponent> logger)
    {
        _db = db;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (_cache.TryGetValue(CatalogCacheKeys.Departments, out List<Department>? cachedDepartments))
        {
            _logger.LogInformation("Cache HIT: {CacheKey}", CatalogCacheKeys.Departments);
            return View(cachedDepartments ?? new List<Department>());
        }

        _logger.LogInformation("Cache MISS: {CacheKey}", CatalogCacheKeys.Departments);
        var departments = await _cache.GetOrCreateAsync(CatalogCacheKeys.Departments, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(12);
            return await _db.Departments.AsNoTracking().OrderBy(d => d.Code).ToListAsync();
        });
        return View(departments ?? new List<Department>());
    }
}
