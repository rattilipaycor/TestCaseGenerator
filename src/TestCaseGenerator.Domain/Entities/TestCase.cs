using TestCaseGenerator.Domain.Enums;

namespace TestCaseGenerator.Domain.Entities;

public class TestCase
{
    public Guid Id { get; private set; }
    public Guid UserStoryId { get; private set; }
    public string TestCaseId { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public TestCaseType Type { get; private set; }
    public string? Preconditions { get; private set; }
    public List<string> TestSteps { get; private set; } = new();
    public string ExpectedResult { get; private set; } = string.Empty;
    public Priority Priority { get; private set; }
    public bool IsManuallyEdited { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    // Navigation
    public UserStory? UserStory { get; private set; }

    // EF Core constructor
    private TestCase() { }

    public static TestCase Create(
        Guid userStoryId,
        string testCaseId,
        string title,
        TestCaseType type,
        string? preconditions,
        List<string> testSteps,
        string expectedResult,
        Priority priority)
    {
        if (userStoryId == Guid.Empty) throw new ArgumentException("UserStoryId is required.", nameof(userStoryId));
        if (string.IsNullOrWhiteSpace(testCaseId)) throw new ArgumentException("TestCaseId is required.", nameof(testCaseId));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        if (testSteps == null || testSteps.Count == 0) throw new ArgumentException("TestSteps must not be empty.", nameof(testSteps));
        if (string.IsNullOrWhiteSpace(expectedResult)) throw new ArgumentException("ExpectedResult is required.", nameof(expectedResult));

        var now = DateTimeOffset.UtcNow;
        return new TestCase
        {
            Id = Guid.NewGuid(),
            UserStoryId = userStoryId,
            TestCaseId = testCaseId,
            Title = title,
            Type = type,
            Preconditions = preconditions,
            TestSteps = testSteps,
            ExpectedResult = expectedResult,
            Priority = priority,
            IsManuallyEdited = false,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void Update(
        string title,
        string? preconditions,
        List<string> testSteps,
        string expectedResult,
        Priority priority)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        if (testSteps == null || testSteps.Count == 0) throw new ArgumentException("TestSteps must not be empty.", nameof(testSteps));
        if (string.IsNullOrWhiteSpace(expectedResult)) throw new ArgumentException("ExpectedResult is required.", nameof(expectedResult));

        Title = title;
        Preconditions = preconditions;
        TestSteps = testSteps;
        ExpectedResult = expectedResult;
        Priority = priority;
        IsManuallyEdited = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
