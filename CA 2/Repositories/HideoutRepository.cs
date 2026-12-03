using CA_2.Data;
using CA_2.Models;
using Microsoft.EntityFrameworkCore;

namespace CA_2.Repositories;

// Ef core implementation of the hideout interface
public class HideoutRepository(EftContext context) : IHideoutRepository
{
    public async Task<List<HideoutStation>> GetStationsAsync()
    {
        return await context.HideoutStations
            
            .AsNoTracking()
            
            // Load stations upgrade collection
            .Include(s => s.Upgrades)
            
            // Load belonging requirements
            .ThenInclude(u => u.Requirements)
            
            .OrderBy(s => s.Name)
            
            // Execute SQL query
            .ToListAsync();
    }

    // Get station by Id
    public async Task<HideoutStation?> GetStationAsync(int stationId)
    {
        return await context.HideoutStations
            .AsNoTracking()
            .Include(s => s.Upgrades)
            .ThenInclude(u => u.Requirements)
            .FirstOrDefaultAsync(s => s.Id == stationId);
    }
    // All progress for a player
    public async Task<List<PlayerHideoutProgress>> GetAllProgressAsync(string userId)
    {
        return await context.PlayerHideoutProgress
            .AsNoTracking()
            .Include(p => p.Station)
            .ThenInclude(s => s.Upgrades)
            
            // Only return player's records
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.Station.Name)
            .ToListAsync();
    }
    
    // One progress for a player
    public async Task<PlayerHideoutProgress?> GetProgressAsync(string userId, int stationId)
    {
        return await context.PlayerHideoutProgress
            .Include(p => p.Station)
            .ThenInclude(s => s.Upgrades)
            // Filter on player and station
            .FirstOrDefaultAsync(p => p.UserId == userId && p.StationId == stationId);
    }
    
    // Insert player progress
    public async Task AddProgressAsync(PlayerHideoutProgress progress)
    {
        // Mark new record for insertion
        await context.PlayerHideoutProgress.AddAsync(progress);
        // Insert into DB
        await context.SaveChangesAsync();
    }
    
    // Update progress for a tracked record
    public async Task UpdateProgressAsync(PlayerHideoutProgress progress)
    {
        await context.SaveChangesAsync();
    }
    
    // Delete a progress record
    public async Task DeleteProgressAsync(PlayerHideoutProgress progress)
    {
        context.PlayerHideoutProgress.Remove(progress);
        await context.SaveChangesAsync();
    }
    
    
}