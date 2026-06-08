using BankingCustomerManagement.Api.Data;
using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingCustomerManagement.Api.Services;

public class AccountService : IAccountService
{
    private readonly ApplicationDbContext _context;

    public AccountService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(int id)
    {
        return await _context.Accounts
            .Include(a => a.Customer)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AccountId == id);
    }

    public async Task<List<Account>> GetByCustomerIdAsync(int customerId)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .ToListAsync();
    }

    public async Task<Account> CreateAsync(AccountCreateDto dto)
    {
        var customerExists = await _context.Customers.AnyAsync(c => c.CustomerId == dto.CustomerId);
        if (!customerExists)
        {
            throw new KeyNotFoundException("Customer not found.");
        }

        var accountExists = await _context.Accounts.AnyAsync(a => a.AccountNumber == dto.AccountNumber);
        if (accountExists)
        {
            throw new InvalidOperationException("Account number already exists.");
        }

        if (dto.OpeningBalance < 0)
        {
            throw new InvalidOperationException("Opening balance cannot be negative.");
        }

        var account = new Account
        {
            CustomerId = dto.CustomerId,
            AccountNumber = dto.AccountNumber,
            AccountType = dto.AccountType,
            Balance = dto.OpeningBalance,
            Status = "Active"
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        return account;
    }

    public async Task<bool> UpdateStatusAsync(int id, AccountStatusUpdateDto dto)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account is null)
        {
            return false;
        }

        account.Status = dto.Status;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<decimal?> GetBalanceAsync(int id)
    {
        var account = await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AccountId == id);

        return account?.Balance;
    }
}
