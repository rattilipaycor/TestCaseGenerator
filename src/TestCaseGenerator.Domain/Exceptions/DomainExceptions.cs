namespace TestCaseGenerator.Domain.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entityName, Guid id)
        : base($"{entityName} with id '{id}' was not found.") { }
}

public class ForbiddenException : Exception
{
    public ForbiddenException(string message = "You do not have permission to perform this action.")
        : base(message) { }
}

public class AIServiceException : Exception
{
    public AIServiceException(string message, Exception? inner = null)
        : base(message, inner) { }
}

public class AIRateLimitException : Exception
{
    public int? RetryAfterSeconds { get; }

    public AIRateLimitException(int? retryAfterSeconds = null)
        : base("AI service rate limit exceeded.")
    {
        RetryAfterSeconds = retryAfterSeconds;
    }
}

public class AIResponseParseException : Exception
{
    public AIResponseParseException(string message, Exception? inner = null)
        : base(message, inner) { }
}
