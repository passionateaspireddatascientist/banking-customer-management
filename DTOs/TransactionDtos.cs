using System.ComponentModel.DataAnnotations;

namespace BankingCustomerManagement.Api.DTOs;

public record TransactionCreateDto(
    [Required] int AccountId,
    [Required, MaxLength(20)] string TransactionType,
    decimal Amount,
    [MaxLength(250)] string? Description
);
