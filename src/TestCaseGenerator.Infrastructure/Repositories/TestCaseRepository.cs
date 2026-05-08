using Microsoft.EntityFrameworkCore;
using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;
using TestCaseGenerator.Domain.Interfaces;
using TestCaseGenerator.Infrastructure.Persistence;

namespace TestCaseGenerator.Infrastructure.Repositories;

public class TestCaseRepository : ITestCaseRepository
{
    private readonly AppDbContext _context;

    public TestCaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Entities.TestCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.TestCases.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IReadOnlyList<Domain.Entities.TestCase>> GetByStoryIdAsync(
        Guid storyId,
        TestCaseType? typeFilter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.TestCases.Where(tc => tc.UserStoryId == storyId);

        if (typeFilter.HasValue)
            query = query.Where(tc => tc.Type == typeFilter.Value);

        return await query.OrderBy(tc => tc.Type).ThenBy(tc => tc.TestCaseId).ToListAsync(cancellationToken);
    }

    public async Task SaveRangeAsync(IEnumerable<Domain.Entities.TestCase> testCases, CancellationToken cancellationToken = default)
    {
        _context.TestCases.AddRange(testCases);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Domain.Entities.TestCase> UpdateAsync(Domain.Entities.TestCase testCase, CancellationToken cancellationToken = default)
    {
        _context.TestCases.Update(testCase);
        await _context.SaveChangesAsync(cancellationToken);
        return testCase;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tc = await _context.TestCases.FindAsync(new object[] { id }, cancellationToken);
        if (tc is not null)
        {
            _context.TestCases.Remove(tc);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task DeleteByStoryIdAsync(Guid storyId, CancellationToken cancellationToken = default)
    {
        var testCases = await _context.TestCases
            .Where(tc => tc.UserStoryId == storyId)
            .ToListAsync(cancellationToken);
        _context.TestCases.RemoveRange(testCases);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
