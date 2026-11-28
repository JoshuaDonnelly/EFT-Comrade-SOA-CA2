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
 
        // GET: api/me/quests/0
        [HttpGet("{questId:int}")]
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
        // GET (all) : api/me/quests
        [HttpGet]
        public async Task<IActionResult> GetAllProgress()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (userId is null)
                return Unauthorized();
            
            // Ask service to retrieve all records for a user
            var progress =  await progressService.GetAllAsync(userId);
            
            return Ok(progress);
        }
       
        // POST: api/Quests/Progress
        // Method to read quests and retrieve player progress
        [HttpPost("{questId:int}")]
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
        
        // HTTP PUT: api/me/quests/0
        [HttpPut("{questId:int}")]
        
        // From body converts the request to convert to our DTO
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
        
        // HTTP DELETE: api/me/quests/0
        [HttpDelete("{questId:int}")]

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
