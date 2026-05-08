using TestCaseGenerator.Domain.Entities;

namespace TestCaseGenerator.Domain.Interfaces;

public interface IAITestCaseGenerator
{
    /// <summary>
    /// Generates a structured list of test cases for the given user story.
    /// Implementations may call Claude API, a mock, or any other provider
    /// without requiring any changes to the Application layer.
    /// </summary>
    Task<List<TestCase>> GenerateAsync(UserStory story, CancellationToken cancellationToken = default);
}
