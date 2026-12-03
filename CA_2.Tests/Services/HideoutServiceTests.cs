using CA_2.Models;
using CA_2.Repositories;
using CA_2.Services;
using Microsoft.Identity.Client;
using Microsoft.AspNetCore.Hosting;
using Moq;
using Xunit;

namespace CA_2.Tests.Services;

public class HideoutServiceTests
{
    
    [Fact]
    public async Task StartTracking_UnknownStation()
    {
        
        // Arrange - Create fake repo
        var mockRepository = new Mock<IHideoutRepository>();
        
        // Simulate the requested station not being available
        mockRepository
            .Setup(r => r.GetStationAsync(999))
            .ReturnsAsync((HideoutStation?)null);

        var service = new HideoutService(mockRepository.Object,  null!);
        
        // Act - attempt to track this station
        var result = await service.StartTrackingAsync("test-user", 999);
        
        // Assert - verify the correct logic was done
        Assert.Equal(HideoutOperationStatus.StationNotFound, result.Status);
        
        // Ensure no db entries were made, 
        // Check whether a method was executed
        mockRepository.Verify
            // Declare the method we are checking
            (r => r.AddProgressAsync
                // It accepts any type, we are accepting any PlayerHideoutProgress object
                (It.IsAny<PlayerHideoutProgress>()), 
                // Method must have been called exactly once
                Times.Never);
    }

    [Fact]
    public async Task StartTracking_ValidStation()
    {
        // Arrange
        var station = new HideoutStation
        {
            Id = 1,
            Name = "Workbench",
            IsDisabled = false,
            Upgrades =
            [
                new HideoutUpgrade
                {
                    Id = 10,
                    Level = 1
                }
            ]
        };
        
        var mockRepository = new Mock<IHideoutRepository>();
        
        // Track the station
        mockRepository
            .Setup(r => r.GetStationAsync(1))
            .ReturnsAsync(station);
        
        // Capture the record
        PlayerHideoutProgress? savedProgress = null;
        
        mockRepository
            .Setup(r => r.AddProgressAsync(It.IsAny<PlayerHideoutProgress>()))
            .Callback<PlayerHideoutProgress>(p => savedProgress = p)
            .Returns(Task.CompletedTask);
        
        var service = new HideoutService(mockRepository.Object, null!);
        
        // Act: start tracking
        var result = await service.StartTrackingAsync("test-user", 1);
        
        // Assert
        Assert.Equal(HideoutOperationStatus.Success, result.Status);
        
        // Verify progress data was created
        Assert.NotNull(savedProgress);
        Assert.Equal("test-user", savedProgress.UserId);
        Assert.Equal(1, savedProgress.StationId);
        Assert.Equal(0, savedProgress.CurrentLevel);
        
        mockRepository.Verify(r => r.AddProgressAsync(It.IsAny<PlayerHideoutProgress>()), Times.Once);
    }

    [Fact]
    public async Task StartTracking_InvalidLevel()
    {
        // Arrange - create stations supporting level 1/2
        var station = new HideoutStation
        {
            Id = 1,
            Name = "Workbench",
            Upgrades =
            [
                new HideoutUpgrade { Id = 10, Level = 1 },
                new HideoutUpgrade { Id = 11, Level = 2 }
            ]
        };
        
        // Create existing progress 
        var progress = new PlayerHideoutProgress
        {
            UserId = "test-user",
            StationId = 1,
            CurrentLevel = 1,
            Station = station
        };
        
        var mockRepository = new Mock<IHideoutRepository>();
        
        mockRepository
            .Setup(r => r.GetProgressAsync("test-user", 1))
            .ReturnsAsync(progress);
        
        var service = new HideoutService(mockRepository.Object,  null!);
        
        // Act - try to set a level that doesnt exist
        var result = await service.UpdateProgressAsync("test-user", 1, 999);
        
        // Assert
        Assert.Equal(HideoutOperationStatus.InvalidLevel, result.Status);
        
        // Existing progress must stay unchanged
        Assert.Equal(1, progress.CurrentLevel);
        
        mockRepository.Verify(r => r.UpdateProgressAsync(It.IsAny<PlayerHideoutProgress>()), Times.Never);
    }
}