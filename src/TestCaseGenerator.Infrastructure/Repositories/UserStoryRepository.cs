using Microsoft.EntityFrameworkCore;
using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;
using TestCaseGenerator.Domain.Interfaces;
using TestCaseGenerator.Infrastructure.Persistence;

namespace TestCaseGenerator.Infrastructure.Repositories;

public class UserStoryRepository : IUserStoryRepository
{
    private readonly AppDbContext _context;

    public UserStoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserStory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.UserStories
            .Include(s => s.TestCases)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<UserStory> Items, int TotalCount)> GetByUserIdAsync(
        string userId, int page, int pageSize,
        StoryStatus? statusFilter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.UserStories
            .Where(s => s.UserId == userId);

        if (statusFilter.HasValue)
            query = query.Where(s => s.Status == statusFilter.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(s => s.TestCases)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<(IReadOnlyList<UserStory> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize,
        StoryStatus? statusFilter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.UserStories.AsQueryable();

        if (statusFilter.HasValue)
            query = query.Where(s => s.Status == statusFilter.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(s => s.TestCases)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<UserStory> CreateAsync(UserStory story, CancellationToken cancellationToken = default)
    {
        _context.UserStories.Add(story);
        await _context.SaveChangesAsync(cancellationToken);
        return story;
    }

    public async Task<UserStory> UpdateAsync(UserStory story, CancellationToken cancellationToken = default)
    {
        _context.UserStories.Update(story);
        await _context.SaveChangesAsync(cancellationToken);
        return story;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var story = await _context.UserStories.FindAsync(new object[] { id }, cancellationToken);
        if (story is not null)
        {
            _context.UserStories.Remove(story);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
