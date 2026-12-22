namespace CampusLib.Services;

public interface ICatalogReadService
{
    Task<int> GetTotalBookTitlesAsync(CancellationToken cancellationToken = default);
    Task<int> GetAvailableCopiesAsync(CancellationToken cancellationToken = default);
    Task<int> GetDepartmentCountAsync(CancellationToken cancellationToken = default);
}
