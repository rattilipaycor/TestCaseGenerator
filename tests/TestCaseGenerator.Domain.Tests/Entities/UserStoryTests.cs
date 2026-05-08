using FluentAssertions;
using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;
using Xunit;

namespace TestCaseGenerator.Domain.Tests.Entities;

public class UserStoryTests
{
    [Fact]
    public void Create_WithValidInputs_SetsAllProperties()
    {
        var story = UserStory.Create(
            userId: "user-1",
            role: "QA Engineer",
            feature: "generate test cases",
            benefit: "save time",
            givenCondition: "I am logged in",
            whenEvent: "I click Generate",
            thenAction: "test cases are generated",
            acceptanceCriteria: "All fields must be filled");

        story.Id.Should().NotBe(Guid.Empty);
        story.UserId.Should().Be("user-1");
        story.Role.Should().Be("QA Engineer");
        story.Feature.Should().Be("generate test cases");
        story.Benefit.Should().Be("save time");
        story.GivenCondition.Should().Be("I am logged in");
        story.WhenEvent.Should().Be("I click Generate");
        story.ThenAction.Should().Be("test cases are generated");
        story.AcceptanceCriteria.Should().Be("All fields must be filled");
        story.Status.Should().Be(StoryStatus.Pending);
        story.Title.Should().Be("As a QA Engineer, I want to generate test cases, so that save time");
        story.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        story.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
        story.TestCases.Should().BeEmpty();
    }

    [Theory]
    [InlineData("", "feature", "benefit", "given", "when", "then", "ac")]
    [InlineData("user-1", "", "benefit", "given", "when", "then", "ac")]
    [InlineData("user-1", "feature", "", "given", "when", "then", "ac")]
    [InlineData("user-1", "feature", "benefit", "", "when", "then", "ac")]
    [InlineData("user-1", "feature", "benefit", "given", "", "then", "ac")]
    [InlineData("user-1", "feature", "benefit", "given", "when", "", "ac")]
    [InlineData("user-1", "feature", "benefit", "given", "when", "then", "")]
    public void Create_WithMissingRequiredField_ThrowsArgumentException(
        string userId, string feature, string benefit,
        string given, string when, string then, string ac)
    {
        var act = () => UserStory.Create(userId, "role", feature, benefit, given, when, then, ac);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void MarkAsGenerated_SetsStatusToGenerated()
    {
        var story = BuildValidStory();
        story.MarkAsGenerated();
        story.Status.Should().Be(StoryStatus.Generated);
    }

    [Fact]
    public void MarkAsFailed_SetsStatusToFailed()
    {
        var story = BuildValidStory();
        story.MarkAsFailed();
        story.Status.Should().Be(StoryStatus.Failed);
    }

    [Fact]
    public void Update_ResetsStatusToPendingAndClearsTestCases()
    {
        var story = BuildValidStory();
        story.MarkAsGenerated();

        story.Update("NewRole", "new feature", "new benefit", "new given", "new when", "new then", "new ac");

        story.Status.Should().Be(StoryStatus.Pending);
        story.Role.Should().Be("NewRole");
        story.Title.Should().Be("As a NewRole, I want to new feature, so that new benefit");
    }

    private static UserStory BuildValidStory() =>
        UserStory.Create("user-1", "QA Engineer", "generate test cases", "save time",
            "I am logged in", "I click Generate", "test cases are generated", "All fields filled");
}
