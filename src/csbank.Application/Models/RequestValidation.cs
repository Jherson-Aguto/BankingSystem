using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CSBank.Application.Models;

public sealed class MoneyAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is decimal amount && amount is > 0 and < 100000000 && decimal.Round(amount, 4) == amount;
}

public sealed class AdultAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is null ||
        value is DateTime date && date != default && date.Date <= DateTime.Today.AddYears(-18);
}

public sealed class PasswordLengthAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is string password && Encoding.UTF8.GetByteCount(password) <= 72;
}
