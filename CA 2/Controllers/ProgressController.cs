using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CA_2.Data;
using CA_2.DTOs;
using CA_2.Models;
using CA_2.Repositories;
using CA_2.Services;
using Microsoft.AspNetCore.Authorization;
using NuGet.Protocol.Core.Types;

namespace CA_2.Controllers
{
    [Authorize]
    [Route("api/me/quests")]
    [ApiController]
    public class ProgressController(IQuestProgressService progressService) : ControllerBase
    {
 
        /// <summary>
        /// Get one quest progress for a given player
        /// </summary>
        /// <remarks>
        /// The player must be authenticated and must already
        /// be tracking the selected quest. A successful request
        /// will return 200
        /// </remarks>
        /// <param name="questId">
        /// The unique ID of the Quest.
        /// </param>
        /// <response code="200">
        /// Successfully return the tracked quest
        /// </response>
        /// <response code="401">
        /// The player is not authenticated.
        /// </response>
        /// <response code="404">
        /// The quest is not found.
        /// </response>
        [HttpGet("{questId:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetProgress(int questId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var progress = await progressService.GetAsync(userId, questId);
            
            if (progress is null)
                return NotFound("Quest progress does not exist.");
            
            return Ok();
        }
        /// <summary>
        /// Get all quests that are tracked by a player.
        /// </summary>
        /// <remarks>
        /// The player must be authenticated and must already
        /// be tracking Quests. A successful request
        /// will return a list of QuestProgressDtos
        /// </remarks>
        /// <response code="200">
        /// Returns a List of all QuestProgressDTOs tracked by the player
        /// </response>
        /// <response code="401">
        /// The player is not authenticated.
        /// </response>
        /// <response code="404">
        /// The Quest progresses are not found.
        /// </response>
        [HttpGet]
        [ProducesResponseType(typeof(QuestProgressDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetAllProgress()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (userId is null)
                return Unauthorized();
            
            // Ask service to retrieve all records for a user
            var progress =  await progressService.GetAllAsync(userId);
            
            return Ok(progress);
        }
       
        /// <summary>
        /// Start tracking a given Quest for a given Player
        /// </summary>
        /// <remarks>
        /// The player must be authenticated and must not already
        /// be tracking the selected Quest. A successful request
        /// will track the given Quest, and return the tracked Quest
        /// </remarks>
        /// <param name="questId">
        /// The unique ID of the Quest.
        /// </param>
        /// <response code="200">
        /// The quest is successfully tracked and returned
        /// </response>
        /// <response code="401">
        /// The player is not authenticated.
        /// </response>
        /// <response code="404">
        /// The quest is not found.
        /// </response>
        /// <response code="409">
        /// The Quest is already being tracked
        /// </response>
        [HttpPost("{questId:int}")]
        [ProducesResponseType(typeof(QuestProgressDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> StartQuest(int questId)
        {
            // Get the authenticated User's ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();
            
            var result = await progressService.StartAsync(userId, questId);

            if(result.Status == ProgressOperationStatus.QuestNotFound)
                return NotFound("Quest does not exist.");
            
            if(result.Status == ProgressOperationStatus.AlreadyTracked)
                return Conflict("Quest already tracked.");

            return CreatedAtAction(nameof(GetProgress), new { questId }, result.Progress);

        }
        
        /// <summary>
        /// Update a tracked quest with a new status
        /// </summary>
        /// <remarks>
        /// The player must be authenticated and must already
        /// be tracking the selected Quest. The user can update
        /// the Quest status to "NotStarted", "In Progress" and "Completed"
        /// </remarks>
        /// <param name="questId">
        /// The unique ID of the Quest.
        /// </param>
        /// <param name="dto">
        /// The dto of the Quest, taken from the requests body
        /// </param>
        /// <response code="200">
        /// The quest is successfully updated with a new status and returned
        /// </response>
        /// <response code="401">
        /// The player is not authenticated.
        /// </response>
        /// <response code="404">
        /// The quest is not found.
        /// </response>
        /// <response code="400">
        /// The requested update involved an invalid status (Accepted statuses found in HideoutOperationResult's enum)
        /// </response>
        [HttpPut("{questId:int}")]
        
        // From body converts the request to a DTO
        public async Task<IActionResult> UpdateProgress(int questId, [FromBody] UpdateQuestProgressDto dto)
        {
            // Get the user's id from identity claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (userId is null)
                return Unauthorized();
            
            var result = await progressService.UpdateAsync(
                userId,
                questId,
                dto.Status
            );
            
            if (result.Status == ProgressOperationStatus.InvalidStatus)
                return BadRequest("Invalid quest status.");
            
            if (result.Status == ProgressOperationStatus.ProgressNotFound)
                return NotFound("Quest progress not found.");

            // Return HTTP 200 with the updated progress DTO.
            return Ok(result.Progress);

        }
        
        /// <summary>
        /// Delete a tracked Quest from the player's progress
        /// </summary>
        /// <remarks>
        /// The player must be authenticated and must already
        /// be tracking the selected Quest. A successful request
        /// will delete the Quest progress for this player
        /// and return an empty 204
        /// </remarks>
        /// <param name="questId">
        /// The unique ID of the Quest.
        /// </param>
        /// <response code="204">
        /// The quest progress is successfully and NoContent is returned
        /// </response>
        /// <response code="401">
        /// The player is not authenticated.
        /// </response>
        /// <response code="404">
        /// The quest is not found.
        /// </response>
        [HttpDelete("{questId:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]

        public async Task<IActionResult> DeleteProgress(int questId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (userId is null)
                return Unauthorized();

            // The service returns true if it deleted a record.
            var deleted = await progressService.DeleteAsync(userId, questId);

            if (!deleted)
                return NotFound("Quest progress not found.");
            
            return NoContent();
        }
        

        
    }
}
