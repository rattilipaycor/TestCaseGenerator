using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;

namespace TestCaseGenerator.Domain.Interfaces;

public interface ITestCaseRepository
{
    Task<TestCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TestCase>> GetByStoryIdAsync(
        Guid storyId,
        TestCaseType? typeFilter = null,
        CancellationToken cancellationToken = default);
    Task SaveRangeAsync(IEnumerable<TestCase> testCases, CancellationToken cancellationToken = default);
    Task<TestCase> UpdateAsync(TestCase testCase, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeleteByStoryIdAsync(Guid storyId, CancellationToken cancellationToken = default);
}
