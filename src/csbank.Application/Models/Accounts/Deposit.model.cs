using System.ComponentModel.DataAnnotations;

namespace CSBank.Application.Models;

public record RequestDepositDto(
    [Required, RegularExpression("[A-Z]{2}[0-9]{14}")] string AccountNumber,
    [Money] decimal DepositValue,
    [MaxLength(500)] string? Description,
    [MaxLength(100)] string? ReferenceNumber
);

public record RequestDepositUpperDto(
    [Required, RegularExpression("[A-Z]{2}[0-9]{14}")] string AccountNumber,
    [Money] decimal DepositValue,
    [MaxLength(500)] string? Description
);
