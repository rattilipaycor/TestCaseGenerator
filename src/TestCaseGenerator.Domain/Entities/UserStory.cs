using TestCaseGenerator.Domain.Enums;

namespace TestCaseGenerator.Domain.Entities;

public class UserStory
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public string Feature { get; private set; } = string.Empty;
    public string Benefit { get; private set; } = string.Empty;
    public string GivenCondition { get; private set; } = string.Empty;
    public string WhenEvent { get; private set; } = string.Empty;
    public string ThenAction { get; private set; } = string.Empty;
    public string AcceptanceCriteria { get; private set; } = string.Empty;
    public StoryStatus Status { get; private set; } = StoryStatus.Pending;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private readonly List<TestCase> _testCases = new();
    public IReadOnlyCollection<TestCase> TestCases => _testCases.AsReadOnly();

    // EF Core constructor
    private UserStory() { }

    public static UserStory Create(
        string userId,
        string role,
        string feature,
        string benefit,
        string givenCondition,
        string whenEvent,
        string thenAction,
        string acceptanceCriteria)
    {
        if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("UserId is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(role)) throw new ArgumentException("Role is required.", nameof(role));
        if (string.IsNullOrWhiteSpace(feature)) throw new ArgumentException("Feature is required.", nameof(feature));
        if (string.IsNullOrWhiteSpace(benefit)) throw new ArgumentException("Benefit is required.", nameof(benefit));
        if (string.IsNullOrWhiteSpace(givenCondition)) throw new ArgumentException("GivenCondition is required.", nameof(givenCondition));
        if (string.IsNullOrWhiteSpace(whenEvent)) throw new ArgumentException("WhenEvent is required.", nameof(whenEvent));
        if (string.IsNullOrWhiteSpace(thenAction)) throw new ArgumentException("ThenAction is required.", nameof(thenAction));
        if (string.IsNullOrWhiteSpace(acceptanceCriteria)) throw new ArgumentException("AcceptanceCriteria is required.", nameof(acceptanceCriteria));

        var now = DateTimeOffset.UtcNow;
        return new UserStory
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Role = role,
            Feature = feature,
            Benefit = benefit,
            GivenCondition = givenCondition,
            WhenEvent = whenEvent,
            ThenAction = thenAction,
            AcceptanceCriteria = acceptanceCriteria,
            Title = $"As a {role}, I want to {feature}, so that {benefit}",
            Status = StoryStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void Update(
        string role,
        string feature,
        string benefit,
        string givenCondition,
        string whenEvent,
        string thenAction,
        string acceptanceCriteria)
    {
        if (string.IsNullOrWhiteSpace(role)) throw new ArgumentException("Role is required.", nameof(role));
        if (string.IsNullOrWhiteSpace(feature)) throw new ArgumentException("Feature is required.", nameof(feature));
        if (string.IsNullOrWhiteSpace(benefit)) throw new ArgumentException("Benefit is required.", nameof(benefit));
        if (string.IsNullOrWhiteSpace(givenCondition)) throw new ArgumentException("GivenCondition is required.", nameof(givenCondition));
        if (string.IsNullOrWhiteSpace(whenEvent)) throw new ArgumentException("WhenEvent is required.", nameof(whenEvent));
        if (string.IsNullOrWhiteSpace(thenAction)) throw new ArgumentException("ThenAction is required.", nameof(thenAction));
        if (string.IsNullOrWhiteSpace(acceptanceCriteria)) throw new ArgumentException("AcceptanceCriteria is required.", nameof(acceptanceCriteria));

        // Modified by AI on 05/08/2026. Edit #1.
        Role = role;
        Feature = feature;
        Benefit = benefit;
        GivenCondition = givenCondition;
        WhenEvent = whenEvent;
        ThenAction = thenAction;
        AcceptanceCriteria = acceptanceCriteria;
        Title = $"As a {role}, I want to {feature}, so that {benefit}";
        Status = StoryStatus.Pending;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsGenerated()
    {
        Status = StoryStatus.Generated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsFailed()
    {
        Status = StoryStatus.Failed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
