using CA_2.Models;
using CA_2.Repositories;
using CA_2.Services;
using Microsoft.Identity.Client;
using Microsoft.AspNetCore.Hosting;
using Moq;
using Xunit;

namespace CA_2.Tests.Services;

public class QuestServiceTests
{
    [Fact]
    public async Task StartTracking_UnknownQuest()
    {
        // Arrange
        var mockRepository = new Mock<IQuestProgressRepository>();
        
        mockRepository
            .Setup(q => q.QuestExistsAsync(999))
            .ReturnsAsync(false);
        
        var service = new QuestProgressService(mockRepository.Object);
        
        // Act
        var result = await service.StartAsync("test_user", 999);
        
        // Assert
        Assert.Equal(ProgressOperationStatus.QuestNotFound, result.Status);
    }

    [Fact]
    public async Task StartTracking_ValidQuest()
    {
        // Arrange
        var mockRepository = new Mock<IQuestProgressRepository>();
        
        const string userId = "test_user";
        const int questId = 12;

        mockRepository
            .Setup(q => q.QuestExistsAsync(questId))
            .ReturnsAsync(true);
        
        // Simulate the player's saved progress
        var savedProgress = new PlayerQuestProgress
        {
            UserId = userId,
            QuestId = questId,
            Quest = new Quest
            {
                Id = questId,
                Title = "Test Quest"
            }
        };
        
        mockRepository
            .SetupSequence(q => q.GetAsync(userId, questId))
            .ReturnsAsync((PlayerQuestProgress?)null)
            .ReturnsAsync(savedProgress);
        
        var service = new QuestProgressService(mockRepository.Object);
        // Act
        var result = await service.StartAsync(userId, questId);
        
        // Assert
        Assert.Equal(ProgressOperationStatus.Success, result.Status);
        
        mockRepository.Verify(
            q => q.AddAsync(It.Is<PlayerQuestProgress>(p =>
                p.UserId == userId &&
                p.QuestId == questId)),
            Times.Once);;
    }
    
    [Fact]
    public async Task StartTracking_AlreadyTrackedQuest()
    {
        // Arrange
        var mockRepository = new Mock<IQuestProgressRepository>();

        const string userId = "test_user";
        const int questId = 12;

        // The quest exists in the database
        mockRepository
            .Setup(q => q.QuestExistsAsync(questId))
            .ReturnsAsync(true);

        // The player is already tracking this quest
        var existingProgress = new PlayerQuestProgress
        {
            UserId = userId,
            QuestId = questId
        };

        // Return the existing progress when the service checks
        mockRepository
            .Setup(q => q.GetAsync(userId, questId))
            .ReturnsAsync(existingProgress);

        var service = new QuestProgressService(mockRepository.Object);

        // Act
        var result = await service.StartAsync(userId, questId);

        // Assert
        Assert.Equal(
            ProgressOperationStatus.AlreadyTracked,
            result.Status);

        // Ensure no new progress record was created
        mockRepository.Verify(
            q => q.AddAsync(It.IsAny<PlayerQuestProgress>()),
            Times.Never);
    }

}