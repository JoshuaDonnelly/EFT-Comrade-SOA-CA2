using CA_2.DTOs;
using CA_2.Models;
using CA_2.Repositories;

namespace CA_2.Services;

// Implements methods from IQuestProgressService, primary constructor recieves an IQuestProgressRepository
public class QuestProgressService(IQuestProgressRepository repository) : IQuestProgressService
{
    // Convert db entitiy to DTO
    private static QuestProgressDto ToDto(PlayerQuestProgress progress)
    {
        return new QuestProgressDto(
            progress.QuestId,
            progress.Quest.Title,
            progress.Status,
            progress.CompletedAt
        );
    }
    // Retrieve progress for one quest
    public async Task<QuestProgressDto?> GetAsync(string userId, int questId)
    {
        var progress = await repository.GetAsync(userId, questId);

        return progress is null ? null : ToDto(progress);
        
    }
    // Retrieve every quest for a player
    public async Task<List<QuestProgressDto>> GetAllAsync(string userId)
    {
        var progress = await repository.GetAllAsync(userId);
        
        // Convert the entities to Dto then a list
        return progress.Select(p => ToDto(p)).ToList();
    }
    // Start tracking
    public async Task<ProgressOperationResult> StartAsync(string userId, int questId)
    {
        // Check if quest exists in quests table
        if (!await repository.QuestExistsAsync(questId))
        {
            return new ProgressOperationResult(ProgressOperationStatus.QuestNotFound);
        }
        
        var existing = await repository.GetAsync(userId, questId);

        if (existing is not null)
        {
            return new ProgressOperationResult(ProgressOperationStatus.AlreadyTracked);
        }
        
        // Create a new db entry with progress
        var progress = new PlayerQuestProgress
        {
            UserId = userId,
            QuestId = questId,
            Status = "NotStarted",
            CompletedAt = null
        };
        // Save to db
        await repository.AddAsync(progress);
        
        // Retrieve saved record with its quest
        var saved = await repository.GetAsync(userId, questId);
        
        if (saved is null)
        {
            throw new InvalidOperationException(
                "Saved quest progress could not be retrieved.");
        }
        
        // Tell the controller the creation was successful
        return new ProgressOperationResult(
            ProgressOperationStatus.Success,
            ToDto(saved));
    }
    // Change the status of an existing tracked quest
    public async Task<ProgressOperationResult> UpdateAsync(string userId, int questId, string? status)
    {
        // Reject any status outside our values.

        if (status is not ("NotStarted" or "InProgress" or "Completed"))
        {
            return new ProgressOperationResult(
                ProgressOperationStatus.InvalidStatus);
        }
        
        var progress = await repository.GetAsync(userId, questId);

        // The player must start tracking the quest before updating it
        if (progress is null)
        {
            return new ProgressOperationResult(
                ProgressOperationStatus.ProgressNotFound);
        }

        // Manage the completion timestamp.
        if (status == "Completed")
        {
            // This preserves the original completion timestamp if the player submits Completed more than once
            progress.CompletedAt ??= DateTime.UtcNow;
        }
        else
        {
            // Clear the completion timestamp when the quest is moved out of the Completed status
            progress.CompletedAt = null;
        }

        // Update the status on the tracked entity
        progress.Status = status;


        await repository.UpdateAsync(progress);

        // Return the updated DTO
        return new ProgressOperationResult(
            ProgressOperationStatus.Success,
            ToDto(progress)
        );
    }

    // Stop tracking a quest
    public async Task<bool> DeleteAsync(string userId, int questId)
    {
        var progress = await repository.GetAsync(userId, questId);

        if (progress is null)
            return false;

        await repository.DeleteAsync(progress);

        return true;
    }
}