using System.ComponentModel.DataAnnotations;

namespace BankingCustomerManagement.Api.DTOs;

public record AccountCreateDto(
    [Required] int CustomerId,
    [Required, MaxLength(30)] string AccountNumber,
    [Required, MaxLength(30)] string AccountType,
    decimal OpeningBalance
);

public record AccountStatusUpdateDto(
    [Required, MaxLength(30)] string Status
);
