using CA_2.DTOs;

namespace CA_2.Services;

public interface IHideoutService
{
    // Public hideout operations
    Task<List<HideoutStationDto>> GetStationsAsync();
    
    Task<HideoutStationDto?> GetStationAsync(int stationId);
    
    // Auth player progress operations
    Task<List<HideoutProgressDto>> GetAllProgressAsync(string userId);
    
    Task<HideoutProgressDto?> GetProgressAsync(string userId, int stationId);
    
    Task<HideoutOperationResult> StartTrackingAsync(string userId, int stationId);

    Task<HideoutOperationResult> UpdateProgressAsync(string userId, int stationId, int? currentLevel);

    Task<HideoutOperationResult> DeleteProgressAsync(string userId, int stationId);
    
}