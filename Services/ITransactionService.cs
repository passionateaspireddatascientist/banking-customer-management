using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Models;

namespace BankingCustomerManagement.Api.Services;

public interface ITransactionService
{
    Task<BankTransaction?> GetByIdAsync(int id);
    Task<List<BankTransaction>> GetByAccountIdAsync(int accountId);
    Task<List<BankTransaction>> FilterByDateAsync(int accountId, DateTime fromDate, DateTime toDate);
    Task<BankTransaction> CreateAsync(TransactionCreateDto dto);
}
