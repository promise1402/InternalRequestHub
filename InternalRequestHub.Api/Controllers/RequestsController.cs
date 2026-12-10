using InternalRequestHub.Api.Data;
using InternalRequestHub.Api.DTOs.Requests;
using InternalRequestHub.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternalRequestHub.Api.Controllers;

[ApiController]
[Route("api/requests")]
public sealed class RequestsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public RequestsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Request>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Request>>> GetAll(CancellationToken cancellationToken)
    {
        var requests = await _dbContext.Requests.ToListAsync(cancellationToken);

        return Ok(requests);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Request), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Request>> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);

        if (request is null)
        {
            return NotFound();
        }

        return Ok(request);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateRequestDto dto,
        CancellationToken cancellationToken)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);

        if (request is null)
        {
            return NotFound();
        }

        request.Title = dto.Title;
        request.Description = dto.Description;
        request.Priority = dto.Priority;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var request = await _dbContext.Requests
            .FindAsync(new object?[] { id }, cancellationToken);

        if (request is null)
        {
            return NotFound();
        }

        _dbContext.Requests.Remove(request);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpPost]
    [ProducesResponseType(typeof(Request), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Request>> Create(
        [FromBody] CreateRequestDto dto,
        CancellationToken cancellationToken)
    {
        var request = new Request
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Requests.Add(request);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Created($"/api/requests/{request.Id}", request);
    }
}
