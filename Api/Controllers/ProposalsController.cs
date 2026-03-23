using Microsoft.AspNetCore.Mvc;
using Application;
using Domain.Enums;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace Api.Controllers;

[ApiController]
[Route("proposals")]
public class ProposalsController : ControllerBase
{
    private readonly ProposalService _service;
    private readonly AppDbContext _context;

    public ProposalsController(ProposalService service, AppDbContext context)
    {
        _service = service;
        _context = context;
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(Guid propertyId, Guid customerId)
    {
        try
        {
            var result = await _service.CreateProposal(propertyId, customerId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, ProposalStatus status)
    {
        try
        {
            var result = await _service.UpdateStatus(id, status);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}/history")]
    public async Task<IActionResult> GetHistory(Guid id)
    {
        var proposal = await _context.Proposals
            .Include(p => p.History)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (proposal == null)
            return NotFound();

        return Ok(proposal.History);
    }
}
