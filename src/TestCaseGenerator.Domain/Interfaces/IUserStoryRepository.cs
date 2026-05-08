using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;

namespace TestCaseGenerator.Domain.Interfaces;

public interface IUserStoryRepository
{
    Task<UserStory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<UserStory> Items, int TotalCount)> GetByUserIdAsync(
        string userId, int page, int pageSize,
        StoryStatus? statusFilter = null,
        CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<UserStory> Items, int TotalCount)> GetAllAsync(
        int page, int pageSize,
        StoryStatus? statusFilter = null,
        CancellationToken cancellationToken = default);
    Task<UserStory> CreateAsync(UserStory story, CancellationToken cancellationToken = default);
    Task<UserStory> UpdateAsync(UserStory story, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
