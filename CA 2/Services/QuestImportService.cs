using System.Text.Json;
using CA_2.Data;
using CA_2.Models;
using Microsoft.EntityFrameworkCore;

namespace CA_2.Services;

public class QuestImportService
{
    private readonly EftContext _context;
    public QuestImportService(EftContext context)
    {
        _context = context;
    }

    public async Task ImportQuestsAsync(string path)
    {
        var json = await File.ReadAllTextAsync(path);
        
        using var document = JsonDocument.Parse(json);
        
        var root = document.RootElement;
        
        var existingQuests = await _context.Quests
            .Include(q => q.Unlocks)
            .Include(q => q.ReputationRewards)
            .ToDictionaryAsync(q => q.Id);
        
        var quests = root.ValueKind == JsonValueKind.Array
            ? root 
            : root.GetProperty("quests");

        foreach (var questJson in quests.EnumerateArray())
        {
            int id = questJson.GetProperty("id").GetInt32();
            bool isNew = !existingQuests.TryGetValue(id, out var quest);
            // Duplicate quest check
            if (isNew)
            {

                // Create new quest object, casting to strongly typed variables form the quest json entries
                quest = new Quest
                {
                    Id = id,
                    GameId = questJson.TryGetProperty("gameId", out var gameId)
                             && gameId.ValueKind == JsonValueKind.String
                             && !string.IsNullOrWhiteSpace(gameId.GetString())
                        ? gameId.GetString()
                        : null,
                    Title = questJson.TryGetProperty("title", out var title) ? title.ToString() : "",
                    TraderId = questJson.GetProperty("giver").GetInt32(),
                    Experience = questJson.GetProperty("exp").GetInt32(),
                    RequiredLevel = questJson.TryGetProperty("require", out var require)
                                    && require.ValueKind == JsonValueKind.Object
                                    && require.TryGetProperty("level", out var level)
                                    && level.ValueKind == JsonValueKind.Number
                                    && level.TryGetInt32(out var requiredLevel)
                        ? requiredLevel
                        : 1,

                };
                foreach (var objectiveJson in questJson.GetProperty("objectives").EnumerateArray())
                {
                    quest.Objectives.Add(new QuestObjective
                    {
                        Type = objectiveJson.GetProperty("type").GetString() ?? "",
                        Target = objectiveJson.TryGetProperty("target", out var target)
                            ? target.ToString()
                            : "",
                        RequiredAmount = objectiveJson.TryGetProperty("number", out var number)
                            ? number.GetInt32()
                            : 1
                    });
                }
                _context.Quests.Add(quest);
            }
            quest!.WikiUrl = questJson.TryGetProperty("wiki", out var wiki)
                             && wiki.ValueKind == JsonValueKind.String
                ? wiki.GetString()
                : null;
            
                if (questJson.TryGetProperty("unlocks", out var unlocks) && unlocks.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in unlocks.EnumerateArray())
                    {
                        var itemId = item.GetString();

                        if (string.IsNullOrWhiteSpace(itemId))
                            continue;
                        
                        // Only add the item if this quest doesn't already unlock it
                        if (!quest.Unlocks.Any(u => u.ItemId == itemId))
                        {
                            quest.Unlocks.Add(new QuestUnlock
                            {
                                ItemId = itemId
                            });
                        }
                    }
                }

                if (questJson.TryGetProperty("reputation", out var reputation) &&
                    reputation.ValueKind == JsonValueKind.Array)
                {
                    foreach (var reward in reputation.EnumerateArray())
                    {
                        int traderId = reward.GetProperty("trader").GetInt32();
                        decimal repChange = reward.GetProperty("rep").GetDecimal();

                        // Check if this trader already has a reward for the quest
                        var existingReward = quest.ReputationRewards
                            .FirstOrDefault(r => r.TraderId == traderId);

                        if (existingReward is null)
                        {
                            quest.ReputationRewards.Add(new QuestReputationReward
                            {
                                TraderId = traderId,
                                ReputationChange = repChange
                            });
                        }
                        else
                        {
                            existingReward.ReputationChange = repChange;
                        }
                    }
                }
            }

        await  _context.SaveChangesAsync();
    }
}