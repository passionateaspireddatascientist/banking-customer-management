using BankingCustomerManagement.Api.Data;
using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingCustomerManagement.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly ApplicationDbContext _context;

    public TransactionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BankTransaction?> GetByIdAsync(int id)
    {
        return await _context.Transactions
            .Include(t => t.Account)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.BankTransactionId == id);
    }

    public async Task<List<BankTransaction>> GetByAccountIdAsync(int accountId)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task<List<BankTransaction>> FilterByDateAsync(int accountId, DateTime fromDate, DateTime toDate)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId &&
                        t.TransactionDate.Date >= fromDate.Date &&
                        t.TransactionDate.Date <= toDate.Date)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task<BankTransaction> CreateAsync(TransactionCreateDto dto)
    {
        if (dto.Amount <= 0)
        {
            throw new InvalidOperationException("Transaction amount must be greater than zero.");
        }

        var account = await _context.Accounts.FindAsync(dto.AccountId);
        if (account is null)
        {
            throw new KeyNotFoundException("Account not found.");
        }

        if (!account.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Transaction is allowed only for active accounts.");
        }

        var transactionType = dto.TransactionType.Trim();

        if (transactionType.Equals("Credit", StringComparison.OrdinalIgnoreCase))
        {
            account.Balance += dto.Amount;
        }
        else if (transactionType.Equals("Debit", StringComparison.OrdinalIgnoreCase))
        {
            if (account.Balance < dto.Amount)
            {
                throw new InvalidOperationException("Insufficient account balance.");
            }

            account.Balance -= dto.Amount;
        }
        else
        {
            throw new InvalidOperationException("Transaction type must be Credit or Debit.");
        }

        var transaction = new BankTransaction
        {
            AccountId = dto.AccountId,
            TransactionType = transactionType,
            Amount = dto.Amount,
            Description = dto.Description
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return transaction;
    }
}
