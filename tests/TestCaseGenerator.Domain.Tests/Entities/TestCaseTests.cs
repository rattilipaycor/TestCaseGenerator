using FluentAssertions;
using TestCaseGenerator.Domain.Entities;
using TestCaseGenerator.Domain.Enums;
using Xunit;

namespace TestCaseGenerator.Domain.Tests.Entities;

public class TestCaseTests
{
    [Fact]
    public void Create_WithValidInputs_SetsAllProperties()
    {
        var storyId = Guid.NewGuid();
        var steps = new List<string> { "Step 1: Open browser", "Step 2: Click button" };

        var tc = TestCase.Create(
            userStoryId: storyId,
            testCaseId: "TC-001",
            title: "Verify successful generation",
            type: TestCaseType.Positive,
            preconditions: "User is logged in",
            testSteps: steps,
            expectedResult: "Test cases are displayed",
            priority: Priority.High);

        tc.Id.Should().NotBe(Guid.Empty);
        tc.UserStoryId.Should().Be(storyId);
        tc.TestCaseId.Should().Be("TC-001");
        tc.Title.Should().Be("Verify successful generation");
        tc.Type.Should().Be(TestCaseType.Positive);
        tc.Preconditions.Should().Be("User is logged in");
        tc.TestSteps.Should().BeEquivalentTo(steps);
        tc.ExpectedResult.Should().Be("Test cases are displayed");
        tc.Priority.Should().Be(Priority.High);
        tc.IsManuallyEdited.Should().BeFalse();
        tc.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void Create_WithEmptyUserStoryId_ThrowsArgumentException()
    {
        var act = () => TestCase.Create(Guid.Empty, "TC-001", "title",
            TestCaseType.Positive, null,
            new List<string> { "step" }, "expected", Priority.High);
        act.Should().Throw<ArgumentException>().WithMessage("*UserStoryId*");
    }

    [Fact]
    public void Create_WithEmptySteps_ThrowsArgumentException()
    {
        var act = () => TestCase.Create(Guid.NewGuid(), "TC-001", "title",
            TestCaseType.Positive, null,
            new List<string>(), "expected", Priority.High);
        act.Should().Throw<ArgumentException>().WithMessage("*TestSteps*");
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsArgumentException()
    {
        var act = () => TestCase.Create(Guid.NewGuid(), "TC-001", "",
            TestCaseType.Positive, null,
            new List<string> { "step" }, "expected", Priority.High);
        act.Should().Throw<ArgumentException>().WithMessage("*Title*");
    }

    [Fact]
    public void Update_SetsIsManuallyEditedTrue()
    {
        var tc = BuildValidTestCase();
        tc.Update("New title", "New preconditions", new List<string> { "new step" }, "new expected", Priority.Low);

        tc.IsManuallyEdited.Should().BeTrue();
        tc.Title.Should().Be("New title");
        tc.Priority.Should().Be(Priority.Low);
        tc.UpdatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void AllTenTestCaseTypes_AreDefinedInEnum()
    {
        var values = Enum.GetValues<TestCaseType>();
        values.Should().HaveCount(10);
        values.Should().Contain(TestCaseType.Positive);
        values.Should().Contain(TestCaseType.Negative);
        values.Should().Contain(TestCaseType.BlackBox);
        values.Should().Contain(TestCaseType.WhiteBox);
        values.Should().Contain(TestCaseType.GrayBox);
        values.Should().Contain(TestCaseType.Regression);
        values.Should().Contain(TestCaseType.EdgeCase);
        values.Should().Contain(TestCaseType.Security);
        values.Should().Contain(TestCaseType.Accessibility);
        values.Should().Contain(TestCaseType.Performance);
    }

    [Fact]
    public void PriorityEnum_HasThreeLevels()
    {
        var values = Enum.GetValues<Priority>();
        values.Should().HaveCount(3);
        values.Should().Contain(Priority.High);
        values.Should().Contain(Priority.Medium);
        values.Should().Contain(Priority.Low);
    }

    private static TestCase BuildValidTestCase() =>
        TestCase.Create(Guid.NewGuid(), "TC-001", "title",
            TestCaseType.Positive, null,
            new List<string> { "step" }, "expected", Priority.High);
}
