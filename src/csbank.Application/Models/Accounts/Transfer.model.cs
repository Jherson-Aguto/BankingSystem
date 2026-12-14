using System.ComponentModel.DataAnnotations;

namespace CSBank.Application.Models;

public record RequestTransferDto(
    [Required, RegularExpression("[A-Z]{2}[0-9]{14}")] string AccountNumber,
    [Money] decimal TransferFundValue,
    [Required, RegularExpression("[A-Z]{2}[0-9]{14}")] string RecipientAccountNumber,
    [MaxLength(500)] string? Description
);

public record RequestParameterDto(
    [Required, RegularExpression("[A-Z]{2}[0-9]{14}")] string AccountNumber,
    [Money] decimal TransferFundValue,
    [Required, RegularExpression("[A-Z]{2}[0-9]{14}")] string RecipientAccountNumber,
    [Required, MaxLength(100)] string ReferenceNumber,
    [MaxLength(500)] string? Description
);
