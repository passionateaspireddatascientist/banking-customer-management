using System.ComponentModel.DataAnnotations;

namespace BankingCustomerManagement.Api.DTOs;

public record CustomerCreateDto(
    [Required, MaxLength(120)] string FullName,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Required, MaxLength(20)] string PhoneNumber,
    [MaxLength(250)] string? Address
);

public record CustomerUpdateDto(
    [Required, MaxLength(120)] string FullName,
    [Required, MaxLength(20)] string PhoneNumber,
    [MaxLength(250)] string? Address
);
