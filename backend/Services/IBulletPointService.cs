using BulletPointManager.Models;

namespace BulletPointManager.Services;

public interface IBulletPointService
{
    Task<List<BulletPoint>> SearchAsync(string searchTerm, int page = 1, int pageSize = 10);
    Task<List<BulletPoint>> SearchRankedAsync(string? searchTerm, int page = 1, int pageSize = 10);
    Task<List<BulletPoint>> GetAll();
    Task Create(BulletPoint bp);
    Task Update(BulletPoint bp);
    Task Delete(int id);
}