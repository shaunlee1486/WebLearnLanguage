namespace YK.SharedKernel;

/// <summary>
/// Lightweight guard clauses to validate method arguments.
/// Throws <see cref="ArgumentException"/> / <see cref="ArgumentNullException"/> for invalid input.
/// </summary>
public static class Guard
{
    public static T NotNull<T>(T? value, string paramName) where T : class
    {
        if (value is null) throw new ArgumentNullException(paramName);
        return value;
    }

    public static string NotNullOrWhiteSpace(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"'{paramName}' must not be null or whitespace.", paramName);
        return value;
    }

    public static Guid NotEmpty(Guid value, string paramName)
    {
        if (value == Guid.Empty)
            throw new ArgumentException($"'{paramName}' must not be an empty GUID.", paramName);
        return value;
    }

    public static int Positive(int value, string paramName)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(paramName, value, $"'{paramName}' must be positive.");
        return value;
    }

    public static int Range(int value, int min, int max, string paramName)
    {
        if (value < min || value > max)
            throw new ArgumentOutOfRangeException(paramName, value, $"'{paramName}' must be between {min} and {max}.");
        return value;
    }
}
