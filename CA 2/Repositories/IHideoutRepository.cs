using CA_2.Models;
namespace CA_2.Repositories;

public interface IHideoutRepository
{
    Task<List<HideoutStation>> GetStationsAsync();
    
    Task<HideoutStation?> GetStationAsync(int stationId);

    Task<List<PlayerHideoutProgress>> GetAllProgressAsync(string userId);
    
    Task<PlayerHideoutProgress?> GetProgressAsync(string userId, int stationId);
    
    Task AddProgressAsync(PlayerHideoutProgress progress);
    
    Task UpdateProgressAsync(PlayerHideoutProgress progress);
    
    Task DeleteProgressAsync(PlayerHideoutProgress progress);
}