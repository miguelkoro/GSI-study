namespace GSI.Domain.Common;
//Para no repetir las mismas comprobaciones en todos los constructores
public static class Guard
{
    public static string AgainstNullOrWhiteSpace(
        string? value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(
                $"'{parameterName}' cannot be empty.");
        }

        return value.Trim();
    }

    public static int AgainstNegative(
        int value,
        string parameterName)
    {
        if (value < 0)
        {
            throw new DomainException(
                $"'{parameterName}' cannot be negative.");
        }

        return value;
    }

    public static decimal AgainstNonPositive(
        decimal value,
        string parameterName)
    {
        if (value <= 0)
        {
            throw new DomainException(
                $"'{parameterName}' must be greater than zero.");
        }

        return value;
    }

    public static T AgainstInvalidEnum<T>(
        T value,
        string parameterName)
        where T : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new DomainException(
                $"'{parameterName}' has an invalid value.");
        }

        return value;
    }

    public static Guid AgainstEmptyGuid(
        Guid value,
        string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException(
                $"'{parameterName}' cannot be an empty identifier.");
        }

        return value;
    }
}