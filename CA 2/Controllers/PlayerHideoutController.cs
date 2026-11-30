using System.Security.Claims;
using CA_2.DTOs;
using CA_2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CA_2.Controllers;

[Authorize]
[ApiController]
[Route("api/me/hideout")]
public class PlayerHideoutController (IHideoutService hideoutService) : ControllerBase
{
    // GET /api/me/hideout
    [HttpGet]
    public async Task<ActionResult<List<HideoutProgressDto>>> GetAll()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();
        
        // Retrieve player's progress
        var result = await hideoutService.GetAllProgressAsync(userId);
        
        return Ok(result);
    }
    // GET api/me/hideout/1
    [HttpGet("{stationId:int}")]
    public async Task<ActionResult<List<HideoutProgressDto>>> GetById(int stationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();
        
        var result = await hideoutService.GetProgressAsync(userId, stationId);
        
        if (result is null)
            return NotFound("Station progress not found");
        
        return Ok(result);
    }
    // POST /api/me/hideout/1
    [HttpPost("{stationId:int}")]
    public async Task<IActionResult> StartTracking(int stationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();
        
        var result = await hideoutService.StartTrackingAsync(userId, stationId);

        return result.Status switch
        {
            HideoutOperationStatus.StationNotFound => NotFound("Hideout station does not exist"),
            HideoutOperationStatus.StationDisabled => Conflict("This station is disabled"),
            HideoutOperationStatus.AlreadyTracked => Conflict("This station is already tracked"),
            HideoutOperationStatus.Success => CreatedAtAction(nameof(GetById), new { stationId }, result.Progress),
            // Essentially an else statement
            _ => StatusCode(500, "Unexpected error within Hideout")
        };
    }
    // PUT /api/me/hideout/1
    [HttpPut("{stationId:int}")]
    public async Task<IActionResult> UpdateProgress(int stationId, [FromBody] UpdateHideoutProgressDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();
        
        var result = await hideoutService.UpdateProgressAsync(userId, stationId, dto.CurrentLevel);
        
        return result.Status switch
        {
            HideoutOperationStatus.ProgressNotFound => NotFound("Station progress not found"),
            HideoutOperationStatus.InvalidLevel => BadRequest("Invalid level for this station"),
            HideoutOperationStatus.ConcurrentModification =>Conflict("Station progress changed during the request"),
            HideoutOperationStatus.Success => Ok(result.Progress),

            _ => StatusCode(500, "Unexpected hideout operation")
        };
    }
    // DELETE /api/me/hideout/1
    [HttpDelete("{stationId:int}")]
    public async Task<IActionResult> DeleteProgress(int stationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();

        var result = await hideoutService.DeleteProgressAsync(userId, stationId);

        return result.Status switch
        {
            HideoutOperationStatus.ProgressNotFound => NotFound("Station progress not found"),
            HideoutOperationStatus.ConcurrentModification => Conflict("Station progress changed during the request"),
            HideoutOperationStatus.Success => NoContent(),
            _ => StatusCode(500, "Unexpected error within Hideout")
        };

    }
    
}