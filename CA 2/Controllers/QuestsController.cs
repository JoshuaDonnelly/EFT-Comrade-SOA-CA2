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
using CA_2.Services;

namespace CA_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestsController(EftContext context, ItemLookupService itemLookupService) : ControllerBase
    {
        private QuestDto ToDto(Quest quest)
        {
            var unlocks = quest.Unlocks
                .Select(unlock =>
                {
                    var item = itemLookupService.GetItem(unlock.ItemId);

                    return new UnlockedItemDto(unlock.ItemId, item?.Name ?? unlock.ItemId,
                        item?.ShortName ?? unlock.ItemId);
                })
                .ToList();

            var reputation = quest.ReputationRewards
                .Select(reward => new QuestReputationDto(
                    reward.TraderId,
                    reward.ReputationChange
                ))
                .ToList();
            
            var objectives = quest.Objectives
                .OrderBy(o => o.Id)
                .Select(o =>
                {
                    // Keep the original target unless an item is found
                    string target = o.Target;

                    // Only attempt to resolve collect objectives
                    if (string.Equals(
                            o.Type,
                            "collect",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        // Look up the target ID in items.en.json
                        var item = itemLookupService.GetItem(o.Target);

                        // Use the readable item name if found
                        target = item?.Name ?? o.Target;
                    }

                    return new QuestObjectiveDto(
                        o.Type,
                        target,
                        o.RequiredAmount
                    );
                })
                .ToList();

            // Construct the complete QuestDto.
            return new QuestDto(
                quest.Id,
                quest.Title,
                quest.RequiredLevel,
                quest.Experience,
                quest.WikiUrl,
                unlocks,
                reputation,
                objectives
            );
        }

        /// <summary>
        /// Get all Quests
        /// </summary>
        /// <remarks>
        /// The player does not have to be authenticated. A list
        /// of Quest DTO objects will be returned
        /// </remarks>
        /// <response code="200">
        /// All Quests are returned
        /// </response>
        /// <response code="404">
        /// The quests are not found.
        /// </response>
        [HttpGet]
        public async Task<ActionResult<List<QuestDto>>> GetQuests()
        {
            // Retrieve all quests and their related reward data.
            var quests = await context.Quests
                .AsNoTracking()
                .Include(q => q.Unlocks)
                .Include(q => q.ReputationRewards)
                .Include(q => q.Objectives)
                // Avoid multiplying rows 
                .AsSplitQuery()
                .OrderBy(q => q.Id)

                .ToListAsync();

            // Map entities to DTOs
            var questDtos = quests
                .Select(ToDto)
                .ToList();

            return Ok(questDtos);
        }

        /// <summary>
        /// Get an individual Quest using a Quest ID
        /// </summary>
        /// <remarks>
        /// The player does not have to be authenticated. A
        /// Quest DTO will be returned
        /// </remarks>
        /// <response code="200">
        /// The Quest is returned
        /// </response>
        /// <response code="404">
        /// The quest is not found
        /// </response>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<QuestDto>> GetQuest(int id)
        {
            // Retrieve the quest with the ID
            var quest = await context.Quests
                .AsNoTracking()
                .Include(q => q.Unlocks)
                .Include(q => q.ReputationRewards)
                .Include(q => q.Objectives)
                .AsSplitQuery()
                .FirstOrDefaultAsync(q => q.Id == id);
            
            if (quest is null)
                return NotFound("Quest not found");

            // Return the full quest
            return Ok(ToDto(quest));
        }
    }
}
