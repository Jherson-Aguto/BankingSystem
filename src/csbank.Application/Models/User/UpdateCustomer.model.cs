using System.ComponentModel.DataAnnotations;

namespace CSBank.Application.Models;

public record UpdateUserRequest(
    Guid? Id,
    [StringLength(100, MinimumLength = 2)] string? FirstName,
    [StringLength(100, MinimumLength = 2)] string? LastName,
    [MaxLength(100)] string? Suffix,
    char? MiddleInitial,
    [EmailAddress, MaxLength(254)] string? Email,
    [Phone, MaxLength(100)] string? PhoneNumber,
    [MaxLength(100)] string? City,
    [MaxLength(100)] string? Province,
    [MaxLength(100)] string? Country,
    [MaxLength(100)] string? Nationality,
    [Adult] DateTime? BirthDate
);
