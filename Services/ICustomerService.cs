using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Models;

namespace BankingCustomerManagement.Api.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<List<Customer>> SearchAsync(string keyword);
    Task<Customer> CreateAsync(CustomerCreateDto dto);
    Task<bool> UpdateAsync(int id, CustomerUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
