using CA_2.DTOs;

namespace CA_2.Services;

// Defines what operations the service must implement, the WHAT no HOW
public interface IQuestProgressService
{
    // One quest progress for a given player
    Task<QuestProgressDto?> GetAsync (string userId,  int questId);
    
    Task<List<QuestProgressDto>> GetAllAsync(string userId);
    
    Task<ProgressOperationResult> StartAsync(string userId,  int questId);
    
    Task<ProgressOperationResult> UpdateAsync(string userId,  int questId,  string? status);
    
    // Returns true if deletion is successful
    Task<bool> DeleteAsync(string userId,  int questId);
}