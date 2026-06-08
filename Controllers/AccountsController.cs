using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingCustomerManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _service;

    public AccountsController(IAccountService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var account = await _service.GetByIdAsync(id);
        return account is null ? NotFound("Account not found.") : Ok(account);
    }

    [HttpGet("customer/{customerId:int}")]
    public async Task<IActionResult> GetByCustomerId(int customerId)
    {
        var accounts = await _service.GetByCustomerIdAsync(customerId);
        return Ok(accounts);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AccountCreateDto dto)
    {
        try
        {
            var account = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = account.AccountId }, account);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, AccountStatusUpdateDto dto)
    {
        var updated = await _service.UpdateStatusAsync(id, dto);
        return updated ? NoContent() : NotFound("Account not found.");
    }

    [HttpGet("{id:int}/balance")]
    public async Task<IActionResult> GetBalance(int id)
    {
        var balance = await _service.GetBalanceAsync(id);
        return balance is null ? NotFound("Account not found.") : Ok(new { AccountId = id, Balance = balance });
    }
}
