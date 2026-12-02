using System.Text.RegularExpressions;
using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Exceptions;

namespace CinemaBooking.ValueObjects.Validators;

public partial class EmailValidator : IValidator<string>
{
    public static int MAX_LENGTH => 100;
    public static int MIN_LENGTH => 5;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(value));

        if (value.Length > MAX_LENGTH)
            throw new ArgumentLongValueException(nameof(value), value, MAX_LENGTH);

        if (value.Length < MIN_LENGTH)
            throw new ArgumentShortValueException(nameof(value), value, MIN_LENGTH);

        if (!EmailRegex().IsMatch(value))
            throw new FormatException($"Email \"{value}\" has invalid format.");
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
