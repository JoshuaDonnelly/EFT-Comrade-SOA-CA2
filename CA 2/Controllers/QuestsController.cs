using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CA_2.Data;
using CA_2.DTOs;
using CA_2.Models;

namespace CA_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestsController(EftContext context) : ControllerBase
    {
        // GET: api/Quests
        [HttpGet]
        public async Task<ActionResult<List<QuestDto>>> GetQuests()
        {
            // retrieve quests from the DB
            var quests = await context.Quests
                    
                // Disable tracking as this endpoint is readonly
                .AsNoTracking()
                
                // Convert quest entities to QuestDto
                .Select(q => new QuestDto(
                    q.Id,
                    q.Title,
                    q.RequiredLevel,
                    q.Experience))
                
                .ToListAsync();
            
            return Ok(quests);
        }

        // GET: api/Quests/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<QuestDto>> GetQuest(int id)
        {
            // Find quests with matching ID
            var quest = await context.Quests
                .AsNoTracking()
                .Where(q => q.Id == id)
                .Select(q => new QuestDto(
                    q.Id,
                    q.Title,
                    q.RequiredLevel,
                    q.Experience
                    ))
                .FirstOrDefaultAsync();

            if (quest is null)
            {
                return NotFound("Quest not found");
            }

            return Ok(quest);
        }
    }
}
