using BankingCustomerManagement.Api.DTOs;
using BankingCustomerManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingCustomerManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _service;

    public TransactionsController(ITransactionService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var transaction = await _service.GetByIdAsync(id);
        return transaction is null ? NotFound("Transaction not found.") : Ok(transaction);
    }

    [HttpGet("account/{accountId:int}")]
    public async Task<IActionResult> GetByAccountId(int accountId)
    {
        var transactions = await _service.GetByAccountIdAsync(accountId);
        return Ok(transactions);
    }

    [HttpGet("account/{accountId:int}/filter")]
    public async Task<IActionResult> FilterByDate(int accountId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        var transactions = await _service.FilterByDateAsync(accountId, fromDate, toDate);
        return Ok(transactions);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TransactionCreateDto dto)
    {
        try
        {
            var transaction = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = transaction.BankTransactionId }, transaction);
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
}
