using System.Text.Json;
using CA_2.Data;
using CA_2.Models;
using Microsoft.EntityFrameworkCore;

namespace CA_2.Services;

// Import the hideout information into Postgres
public class HideoutImportService(EftContext context)
{
    public async Task ImportAsync(string path)
    {
        if(!File.Exists(path))
            throw new FileNotFoundException();
        
        // Open source file to read
        await using var stream = File.OpenRead(path);
        
        // Parse JSON
        using var document = await JsonDocument.ParseAsync(stream);
        
        var root = document.RootElement;
        
        // Source contains two arrays
        var stationJson = root.GetProperty("stations");
        var moduleJson = root.GetProperty("modules");

        if (stationJson.ValueKind != JsonValueKind.Array || moduleJson.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException();
        }
        // Count requirements
        var requirementCount = moduleJson.EnumerateArray().Sum(m => m.GetProperty("require").GetArrayLength());
        
         var existingStations =
            await context.HideoutStations.CountAsync();

        var existingUpgrades =
            await context.HideoutUpgrades.CountAsync();

        var existingRequirements =
            await context.HideoutRequirements.CountAsync();
        
        // should not create duplicate records
        if (existingStations == stationJson.GetArrayLength() &&
            existingUpgrades == moduleJson.GetArrayLength() &&
            existingRequirements == requirementCount &&
            existingStations > 0)
        {
            return;
        }
        
        if (existingStations != 0 ||
            existingUpgrades != 0 ||
            existingRequirements != 0)
        {
            throw new InvalidOperationException(
                "Hideout catalogue already contains a different or incomplete snapshot");
        }
        
        // The import either succeeds completely or rolls back
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        // Station
        foreach (var station in stationJson.EnumerateArray())
        {
            // Extract the station's English name
            var name = station
                .GetProperty("locales")
                .GetProperty("en")
                .GetString();

            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidDataException(
                    "A hideout station has no English name.");

            // Create the EF Core entity
            var entity = new HideoutStation
            {
                Id = station.GetProperty("id").GetInt32(),

                Name = name,

                Description = station
                    .GetProperty("function")
                    .GetString() ?? string.Empty,

                ImagePath = station
                    .TryGetProperty("imgSource", out var image)
                    ? image.GetString()
                    : null,

                IsDisabled = station
                    .TryGetProperty("disabled", out var disabled)
                    && disabled.ValueKind == JsonValueKind.True
            };

            // Track the new station 
            context.HideoutStations.Add(entity);
        }
        
        await context.SaveChangesAsync();

        // Upgrades
        foreach (var module in moduleJson.EnumerateArray())
        {
            var upgrade = new HideoutUpgrade
            {
                Id = module.GetProperty("id").GetInt32(),
                
                StationId = module
                    .GetProperty("stationId")
                    .GetInt32(),

                Level = module
                    .GetProperty("level")
                    .GetInt32()
            };

            // Requirements
            foreach (var requirement in
                     module.GetProperty("require").EnumerateArray())
            {
                var nameElement =
                    requirement.GetProperty("name");

                // Some requirement names are strings
                var name = nameElement.ValueKind switch
                {
                    JsonValueKind.String =>
                        nameElement.GetString() ?? string.Empty,

                    JsonValueKind.Number =>
                        nameElement.GetRawText(),

                    _ => throw new InvalidDataException(
                        "Unsupported hideout requirement name.")
                };

                // Attach this requirement to the upgrade
                upgrade.Requirements.Add(
                    new HideoutRequirements
                    {
                        SourceId = requirement
                            .GetProperty("id")
                            .GetInt32(),

                        Type = requirement
                            .GetProperty("type")
                            .GetString()
                            ?? throw new InvalidDataException(
                                "Requirement type is missing"),

                        Name = name,

                        Quantity = requirement
                            .GetProperty("quantity")
                            .GetInt32()
                    });
            }

            context.HideoutUpgrades.Add(upgrade);
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}