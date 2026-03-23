using Microsoft.AspNetCore.Mvc;
using Infrastructure;
using Domain.Entities;

namespace Api.Controllers;

[ApiController]
[Route("properties")]
public class PropertiesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PropertiesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Property property)
    {
        _context.Properties.Add(property);
        await _context.SaveChangesAsync();

        return Ok(property);
    }

    [HttpGet]
    public IActionResult Get()
    {
        var properties = _context.Properties.ToList();
        return Ok(properties);
    }
}