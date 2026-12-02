using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SurveyBasket.Api.Contracts.Polls;
using System.IO.Pipes;


namespace SurveyBasket.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PollsController(IPollService pollService) : ControllerBase
{
    private readonly IPollService _pollService = pollService;

    [HttpGet("")]
    [Authorize]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var polls = await _pollService.GetAllAsync(cancellationToken);

        var response = polls.Adapt<IEnumerable<PollResponse>>();

        return Ok(response);
    }

    [HttpGet("{id}")] // api/Polls/id 
    public async Task<IActionResult> Get([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var poll = await _pollService.GetAsync(id, cancellationToken);
        if (poll is null)
        {
            return NotFound();
        }

        var response = poll.Adapt<PollResponse>();

        return Ok(response);
    }

    [HttpPost("")]
    public async Task<IActionResult> Add([FromBody] PollRequest request,
        CancellationToken cancellationToken)
    {
        var poll = request.Adapt<Poll>();

        var newPoll = await _pollService.AddAsync(poll, cancellationToken);

        var response = newPoll.Adapt<PollResponse>();

        return CreatedAtAction(nameof(Get),
            new { id = newPoll.Id },
            newPoll);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id,
        [FromBody] PollRequest request,
        CancellationToken cancellationToken)
    {
        var poll = request.Adapt<Poll>();

        var isUpdated = await _pollService.UpdateAsync(id, poll, cancellationToken);
        if (!isUpdated) { return NotFound(); }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var isDeleted = await _pollService.DeleteAsync(id, cancellationToken);
        if (!isDeleted) return NotFound();
        return NoContent();
    }

    [HttpPut("{id}/togglePublish")]
    public async Task<IActionResult> TogglePublishStatus([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var isUpdated = await _pollService.TogglePublishStatusAsync(id, cancellationToken);
        
        if (!isUpdated) { return NotFound(); }

        return NoContent();
    }
}
