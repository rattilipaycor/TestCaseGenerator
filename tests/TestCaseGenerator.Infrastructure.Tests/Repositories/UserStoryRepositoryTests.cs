using FluentAssertions;
using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;
using TestCaseGenerator.Infrastructure.Repositories;
using Xunit;

namespace TestCaseGenerator.Infrastructure.Tests.Repositories;

public class UserStoryRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;
    private readonly UserStoryRepository _repo;

    public UserStoryRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _repo = new UserStoryRepository(fixture.Context);
    }

    [Fact]
    public async Task CreateAsync_PersistsStory()
    {
        var story = BuildStory("user-persist");
        var created = await _repo.CreateAsync(story);

        created.Id.Should().NotBe(Guid.Empty);
        var fetched = await _repo.GetByIdAsync(created.Id);
        fetched.Should().NotBeNull();
        fetched!.Role.Should().Be(story.Role);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsOnlyOwnersStories()
    {
        var userId = $"scoped-user-{Guid.NewGuid()}";
        await _repo.CreateAsync(BuildStory(userId));
        await _repo.CreateAsync(BuildStory(userId));
        await _repo.CreateAsync(BuildStory("other-user"));

        var (items, total) = await _repo.GetByUserIdAsync(userId, page: 1, pageSize: 10);

        items.Should().HaveCountGreaterThanOrEqualTo(2);
        items.Should().OnlyContain(s => s.UserId == userId);
    }

    [Fact]
    public async Task GetByUserIdAsync_FiltersByStatus()
    {
        var userId = $"status-user-{Guid.NewGuid()}";
        var s1 = await _repo.CreateAsync(BuildStory(userId));
        s1.MarkAsGenerated();
        await _repo.UpdateAsync(s1);
        await _repo.CreateAsync(BuildStory(userId)); // stays Pending

        var (items, _) = await _repo.GetByUserIdAsync(userId, 1, 10, StoryStatus.Generated);
        items.Should().OnlyContain(s => s.Status == StoryStatus.Generated);
    }

    [Fact]
    public async Task DeleteAsync_RemovesStory()
    {
        var story = await _repo.CreateAsync(BuildStory("delete-user"));
        await _repo.DeleteAsync(story.Id);

        var fetched = await _repo.GetByIdAsync(story.Id);
        fetched.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_PersistsChanges()
    {
        var story = await _repo.CreateAsync(BuildStory("update-user"));
        story.MarkAsGenerated();
        var updated = await _repo.UpdateAsync(story);

        updated.Status.Should().Be(StoryStatus.Generated);
    }

    private static UserStory BuildStory(string userId) =>
        UserStory.Create(userId, "QA Engineer", "do something", "benefit",
            "given", "when", "then", "acceptance criteria");
}
