using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Models;

namespace BankingCustomerManagement.Api.Services;

public interface IAccountService
{
    Task<Account?> GetByIdAsync(int id);
    Task<List<Account>> GetByCustomerIdAsync(int customerId);
    Task<Account> CreateAsync(AccountCreateDto dto);
    Task<bool> UpdateStatusAsync(int id, AccountStatusUpdateDto dto);
    Task<decimal?> GetBalanceAsync(int id);
}
