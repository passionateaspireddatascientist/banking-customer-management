using System.ComponentModel.DataAnnotations;

namespace BankingCustomerManagement.Api.Models;

public class Account
{
    public int AccountId { get; set; }

    public int CustomerId { get; set; }

    [Required]
    [MaxLength(30)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string AccountType { get; set; } = "Savings";

    public decimal Balance { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Active";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public Customer? Customer { get; set; }

    public ICollection<BankTransaction> Transactions { get; set; } = new List<BankTransaction>();
}
