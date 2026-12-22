using CampusLib.Models.Interfaces;
using CampusLib.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace CampusLib.ViewComponents;

public class FeaturedBooksViewComponent : ViewComponent
{
    private readonly IBookRepository _books;
    private readonly IMemoryCache _cache;
    private readonly ILogger<FeaturedBooksViewComponent> _logger;

    public FeaturedBooksViewComponent(IBookRepository books, IMemoryCache cache, ILogger<FeaturedBooksViewComponent> logger)
    {
        _books = books;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (_cache.TryGetValue(CatalogCacheKeys.FeaturedBooks, out List<CampusLib.Models.Book>? cachedBooks))
        {
            _logger.LogInformation("Cache HIT: {CacheKey}", CatalogCacheKeys.FeaturedBooks);
            return View(cachedBooks ?? new());
        }

        _logger.LogInformation("Cache MISS: {CacheKey}", CatalogCacheKeys.FeaturedBooks);
        var books = await _cache.GetOrCreateAsync(CatalogCacheKeys.FeaturedBooks, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _books.GetFeaturedAsync(8);
        });
        return View(books ?? new());
    }
}
