using CA_2.DTOs;
using CA_2.Models;
using CA_2.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CA_2.Services;

public class HideoutService(IHideoutRepository repository, ItemLookupService itemLookupService) : IHideoutService
{
    // Unique index
    private const string ProgressUniqueIndex = "IX_PlayerHideoutProgress_UserId_StationId";

        private HideoutStationDto ToStationDto(HideoutStation station)
        {
            // Convert upgrades and requirements into DTOs
            var upgrades = station.Upgrades
                .OrderBy(u => u.Level)
                .Select(u => new HideoutUpgradeDto(
                    u.Id,
                    u.Level,
                    u.Requirements
                        .OrderBy(r => r.Id)
                        .Select(r => new HideoutRequirementDto(
                            r.Type,
                            r.Type.Equals("item", StringComparison.OrdinalIgnoreCase)
                                ? itemLookupService.GetItem(r.Name)?.Name ?? r.Name
                                : r.Name,
                            r.Quantity
                        ))
                        .ToList()
                ))
                .ToList();

            // Max Level dervied from imported data
            int maxLevel = station.Upgrades
                .Select(u => u.Level)
                .DefaultIfEmpty(0)
                .Max();

            return new HideoutStationDto(
                station.Id,
                station.Name,
                station.Description,
                station.ImagePath,
                station.IsDisabled,
                maxLevel, upgrades);
        }

        // Convert player progress into DTO
        private static HideoutProgressDto ToProgressDto(PlayerHideoutProgress progress, HideoutStation station) 
        {
            int maxLevel = station.Upgrades
                .Select(u => u.Level)
                .DefaultIfEmpty(0)
                .Max();

            return new HideoutProgressDto(
                progress.StationId,
                station.Name,
                progress.CurrentLevel,
                maxLevel,
                progress.UpdatedAt
            );
        }
        // Get full shared collection
        public async Task<List<HideoutStationDto>> GetStationsAsync()
        {
            var stations = await repository.GetStationsAsync();

            return stations
                .Select(ToStationDto)
                .ToList();
        }
        // Get one shared station
        public async Task<HideoutStationDto?> GetStationAsync(int stationId)
        {
            var station = await repository.GetStationAsync(stationId);

            return station is null ? null : ToStationDto(station);
        }
        // Get all stations tracked by player
        public async Task<List<HideoutProgressDto>> GetAllProgressAsync(string userId)
        {
            var progress = await repository.GetAllProgressAsync(userId);

            return progress
                .Select(p => ToProgressDto(p, p.Station))
                .ToList();
        }
        // Get player progress for a station
        public async Task<HideoutProgressDto?> GetProgressAsync(string userId, int stationId)
        {
            var progress = await repository.GetProgressAsync(userId, stationId);

            return progress is null ? null : ToProgressDto(progress, progress.Station);
        }
        // Start tracking for a station
        public async Task<HideoutOperationResult> StartTrackingAsync(string userId, int stationId)
        {
            var station = await repository.GetStationAsync(stationId);

            if (station is null)
                return new(HideoutOperationStatus.StationNotFound);

            // Don't create new tracking records for disabled stations
            if (station.IsDisabled)
                return new(HideoutOperationStatus.StationDisabled);

            // Reject duplicates before attempting insertion
            var existing = await repository.GetProgressAsync(userId, stationId);

            if (existing is not null)
                return new(HideoutOperationStatus.AlreadyTracked);

            // Level 0 = the station is not constructed
            var progress = new PlayerHideoutProgress
            {
                UserId = userId,
                StationId = stationId,
                CurrentLevel = 0,
                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                await repository.AddProgressAsync(progress);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException pg &&
                pg.SqlState == PostgresErrorCodes.UniqueViolation &&
                pg.ConstraintName == ProgressUniqueIndex)
            {
                // Two simultaneous requests may both pass the duplicate check, database unique index is the final safety measure
                return new(HideoutOperationStatus.AlreadyTracked);
            }

            return new(
                HideoutOperationStatus.Success,
                ToProgressDto(progress, station)
            );
        }
        // Change station level
        public async Task<HideoutOperationResult> UpdateProgressAsync(string userId, int stationId, int? currentLevel)
        {
            var progress = await repository.GetProgressAsync(userId, stationId);

            if (progress is null)
                return new(HideoutOperationStatus.ProgressNotFound);

            var station = progress.Station;

            // Player can record level 0 or another level, they cannot be negative or outside our structure (e.g. 1000)
            if (!currentLevel.HasValue || currentLevel.Value < 0 ||
                (currentLevel.Value != 0 && !station.Upgrades.Any(u => u.Level == currentLevel.Value)))
            {
                return new(HideoutOperationStatus.InvalidLevel);
            }

            // Perserve updatedAt if no changes
            if (progress.CurrentLevel == currentLevel)
            {
                return new(HideoutOperationStatus.Success, ToProgressDto(progress, station));
            }

            // Apply level and updatedAt changes
            progress.CurrentLevel = currentLevel.Value;
            progress.UpdatedAt = DateTime.UtcNow;

            await repository.UpdateProgressAsync(progress);
            return new(HideoutOperationStatus.Success);
        }

        // Stop tracking a quest
        public async Task<HideoutOperationResult> DeleteProgressAsync(string userId, int stationId)
        {
           var progress = await repository.GetProgressAsync(userId, stationId);

           if (progress is null)
               return new(HideoutOperationStatus.ProgressNotFound);
           
           await repository.DeleteProgressAsync(progress);
           return new(HideoutOperationStatus.Success);
        }
    }
