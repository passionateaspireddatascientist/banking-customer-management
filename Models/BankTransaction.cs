using System.ComponentModel.DataAnnotations;

namespace BankingCustomerManagement.Api.Models;

public class BankTransaction
{
    public int BankTransactionId { get; set; }

    public int AccountId { get; set; }

    [Required]
    [MaxLength(20)]
    public string TransactionType { get; set; } = string.Empty; // Credit / Debit

    public decimal Amount { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    [MaxLength(250)]
    public string? Description { get; set; }

    public Account? Account { get; set; }
}
