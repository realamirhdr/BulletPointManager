using BulletPointManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BulletPointManager.Services;

public class BulletPointService(AppDbContext context) : IBulletPointService
{
    public async Task<List<BulletPoint>> SearchAsync(
        string searchTerm,
        int page = 1,
        int pageSize = 10)
    {
        IQueryable<BulletPoint> query = context.BulletPoints;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = TechTermNormalizer.Normalize(searchTerm);

            var prefixTerm = string.Join(" & ",
                searchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(word => word + ":*"));

            var tsQuery = EF.Functions.ToTsQuery("english", prefixTerm);

            query = query
                .Where(a => a.SearchVector.Matches(tsQuery))
                .OrderByDescending(a => a.SearchVector.Rank(tsQuery));
        }
        else
        {
            // Optional: define a default ordering when no search is applied
            query = query.OrderByDescending(a => a.Id);
        }

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<BulletPoint>> SearchRankedAsync(
        string? searchTerm,
        int page = 1,
        int pageSize = 10)
    {
        IQueryable<BulletPoint> query = context.BulletPoints;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = TechTermNormalizer.Normalize(searchTerm);

            var prefixTerm = string.Join(" & ",
                searchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(word => word + "*:*"));

            query = query
                .Where(a => a.SearchVector.Matches(EF.Functions.ToTsQuery("simple", prefixTerm)))
                .OrderByDescending(a => a.SearchVector.Rank(EF.Functions.ToTsQuery("simple", prefixTerm)));
        }
        else
        {
            // Optional: define a default ordering when no search is applied
            query = query.OrderByDescending(a => a.Id);
        }

        var res = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return res;
    }

    public async Task<List<BulletPoint>> GetAll()
    {
        return await context.BulletPoints.ToListAsync();
    }

    public async Task Create(BulletPoint bp)
    {
        var existing = await context.BulletPoints.FirstOrDefaultAsync(x => x.Statement == bp.Statement);

        if (existing is not null)
        {
            return;
        }

        bp.NormalizedStatement = TechTermNormalizer.Normalize(bp.Statement);

        await context.BulletPoints.AddAsync(bp);
        await context.SaveChangesAsync();
    }

    public async Task Update(BulletPoint bp)
    {
        var existing = await context.BulletPoints.FirstOrDefaultAsync(x => x.Id == bp.Id);

        if (existing == null)
        {
            return;
        }

        existing.Statement = bp.Statement;
        existing.NormalizedStatement = TechTermNormalizer.Normalize(bp.Statement);

        await context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var existing = await context.BulletPoints.FirstOrDefaultAsync(x => x.Id == id);

        if (existing == null)
        {
            throw new Exception("Does not exist");
        }

        context.Remove(existing);
        await context.SaveChangesAsync();
    }
}