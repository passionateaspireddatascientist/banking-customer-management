using BankingCustomerManagement.Api.Data;
using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingCustomerManagement.Api.Services;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _context;

    public CustomerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .OrderByDescending(c => c.CustomerId)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(c => c.Accounts)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == id);
    }

    public async Task<List<Customer>> SearchAsync(string keyword)
    {
        keyword = keyword.Trim().ToLower();

        return await _context.Customers
            .AsNoTracking()
            .Where(c =>
                c.FullName.ToLower().Contains(keyword) ||
                c.Email.ToLower().Contains(keyword) ||
                c.PhoneNumber.Contains(keyword))
            .ToListAsync();
    }

    public async Task<Customer> CreateAsync(CustomerCreateDto dto)
    {
        var emailExists = await _context.Customers.AnyAsync(c => c.Email == dto.Email);
        if (emailExists)
        {
            throw new InvalidOperationException("A customer with this email already exists.");
        }

        var customer = new Customer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return customer;
    }

    public async Task<bool> UpdateAsync(int id, CustomerUpdateDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
        {
            return false;
        }

        customer.FullName = dto.FullName;
        customer.PhoneNumber = dto.PhoneNumber;
        customer.Address = dto.Address;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
        {
            return false;
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return true;
    }
}
