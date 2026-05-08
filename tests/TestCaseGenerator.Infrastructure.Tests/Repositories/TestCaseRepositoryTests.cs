using FluentAssertions;
using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;
using TestCaseGenerator.Infrastructure.Repositories;
using Xunit;

namespace TestCaseGenerator.Infrastructure.Tests.Repositories;

public class TestCaseRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;
    private readonly TestCaseRepository _repo;
    private readonly UserStoryRepository _storyRepo;

    public TestCaseRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _repo = new TestCaseRepository(fixture.Context);
        _storyRepo = new UserStoryRepository(fixture.Context);
    }

    [Fact]
    public async Task SaveRangeAsync_PersistsAllTestCases()
    {
        var story = await _storyRepo.CreateAsync(BuildStory());
        var testCases = BuildTestCases(story.Id, 3);

        await _repo.SaveRangeAsync(testCases);

        var fetched = await _repo.GetByStoryIdAsync(story.Id);
        fetched.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetByStoryIdAsync_FiltersbyType()
    {
        var story = await _storyRepo.CreateAsync(BuildStory());
        var testCases = new List<Domain.Entities.TestCase>
        {
            BuildTestCase(story.Id, "TC-001", TestCaseType.Positive),
            BuildTestCase(story.Id, "TC-002", TestCaseType.Negative),
            BuildTestCase(story.Id, "TC-003", TestCaseType.Positive),
        };
        await _repo.SaveRangeAsync(testCases);

        var positives = await _repo.GetByStoryIdAsync(story.Id, TestCaseType.Positive);
        positives.Should().HaveCount(2);
        positives.Should().OnlyContain(tc => tc.Type == TestCaseType.Positive);
    }

    [Fact]
    public async Task DeleteByStoryIdAsync_RemovesAllTestCasesForStory()
    {
        var story = await _storyRepo.CreateAsync(BuildStory());
        await _repo.SaveRangeAsync(BuildTestCases(story.Id, 2));

        await _repo.DeleteByStoryIdAsync(story.Id);

        var remaining = await _repo.GetByStoryIdAsync(story.Id);
        remaining.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_SetsIsManuallyEditedAndPersists()
    {
        var story = await _storyRepo.CreateAsync(BuildStory());
        var tc = BuildTestCase(story.Id, "TC-UPDATE", TestCaseType.Positive);
        await _repo.SaveRangeAsync(new[] { tc });

        var fetched = (await _repo.GetByStoryIdAsync(story.Id)).First();
        fetched.Update("Updated title", null, new List<string> { "new step" }, "new expected", Priority.Low);
        await _repo.UpdateAsync(fetched);

        var updated = await _repo.GetByIdAsync(fetched.Id);
        updated!.IsManuallyEdited.Should().BeTrue();
        updated.Title.Should().Be("Updated title");
    }

    [Fact]
    public async Task CascadeDelete_WhenStoryDeleted_RemovesTestCases()
    {
        var story = await _storyRepo.CreateAsync(BuildStory());
        var tc = BuildTestCase(story.Id, "TC-CASCADE", TestCaseType.Negative);
        await _repo.SaveRangeAsync(new[] { tc });

        await _storyRepo.DeleteAsync(story.Id);

        var orphans = await _repo.GetByStoryIdAsync(story.Id);
        orphans.Should().BeEmpty();
    }

    private static UserStory BuildStory() =>
        UserStory.Create($"user-{Guid.NewGuid():N}", "role", "feature", "benefit",
            "given", "when", "then", "acceptance criteria");

    private static List<Domain.Entities.TestCase> BuildTestCases(Guid storyId, int count) =>
        Enumerable.Range(1, count)
            .Select(i => BuildTestCase(storyId, $"TC-{i:D3}", TestCaseType.Positive))
            .ToList();

    private static Domain.Entities.TestCase BuildTestCase(Guid storyId, string tcId, TestCaseType type) =>
        Domain.Entities.TestCase.Create(storyId, tcId, $"Test {tcId}",
            type, "precondition", new List<string> { "step 1" }, "expected", Priority.High);
}
