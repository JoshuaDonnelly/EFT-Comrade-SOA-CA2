using CA_2.Models;
using CA_2.Repositories;
using CA_2.Services;
using Microsoft.Identity.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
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
    
    [Fact]
    public async Task CompleteTracking_SetStatusToCompleted()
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
            QuestId = questId,
            Status = "InProgress",
            Quest = new Quest
            {
                Id = questId,
                Title = "test_quest"
            }
        };

        // Return the existing progress when the service checks
        mockRepository
            .Setup(q => q.GetAsync(userId, questId))
            .ReturnsAsync(existingProgress);

        var service = new QuestProgressService(mockRepository.Object);

        // Act
        var result = await service.UpdateAsync(userId, questId, "Completed");

        // Assert
        Assert.Equal(
            ProgressOperationStatus.Success,
            result.Status);
        
        Assert.Equal("Completed", existingProgress.Status);
        
        Assert.NotNull(existingProgress.CompletedAt);
        
        mockRepository.Verify(
            q => q.UpdateAsync(It.Is<PlayerQuestProgress>(p =>
                p.UserId == userId &&
                p.QuestId == questId &&
                p.Status == "Completed")),
            Times.Once
        );
    }
    
    [Fact]
    public async Task CompleteTracking_SetStatusToInvalidValue()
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
            QuestId = questId,
            Status = "InProgress",
            Quest = new Quest
            {
                Id = questId,
                Title = "test_quest"
            }
        };

        // Return the existing progress when the service checks
        mockRepository
            .Setup(q => q.GetAsync(userId, questId))
            .ReturnsAsync(existingProgress);

        var service = new QuestProgressService(mockRepository.Object);

        // Act
        var result = await service.UpdateAsync(userId, questId, "test");

        // Assert
        Assert.Equal(
            ProgressOperationStatus.InvalidStatus,
            result.Status);
        
        Assert.Equal("InProgress", existingProgress.Status);
        
        Assert.Null(existingProgress.CompletedAt);
        
        mockRepository.Verify(
            q => q.UpdateAsync(It.Is<PlayerQuestProgress>(p =>
                p.UserId == userId &&
                p.QuestId == questId &&
                p.Status == "test")),
            Times.Never
        );
    }
    
    [Fact]
    public async Task DeleteTracking()
    {
        // Arrange
        var mockRepository = new Mock<IQuestProgressRepository>();

        const string userId = "test_user";
        const int questId = 12;

        // The player is already tracking this quest
        var existingProgress = new PlayerQuestProgress
        {
            UserId = userId,
            QuestId = questId,
            Status = "InProgress",
            Quest = new Quest
            {
                Id = questId,
                Title = "test_quest"
            }
        };
        mockRepository
            .Setup(q => q.GetAsync(userId, questId))
            .ReturnsAsync(existingProgress);
        
        // Return the existing progress when the service checks
        mockRepository
            .Setup(q => q.DeleteAsync(existingProgress));

        var service = new QuestProgressService(mockRepository.Object);

        // Act
        var result = await service.DeleteAsync(userId, questId);

        // Assert
        Assert.True(result);
        
        mockRepository.Verify(
            q => q.DeleteAsync(It.Is<PlayerQuestProgress>(p =>
                p.UserId == userId &&
                p.QuestId == questId)),
            Times.Once
        );
    }

    [Fact]
    public async Task DeleteTracking_QuestNotTracked()
    {
        var mockRepository = new Mock<IQuestProgressRepository>();
        
        const string userId = "test_user";
        const int questId = 12;
        
        mockRepository
            .Setup(q => q.GetAsync(userId, questId))
            .ReturnsAsync((PlayerQuestProgress?)null);
        
        var service = new QuestProgressService(mockRepository.Object);
        
        var result = await service.DeleteAsync(userId, questId);
        
        Assert.False(result);
        
        mockRepository.Verify(q => q.DeleteAsync(It.IsAny<PlayerQuestProgress>()), Times.Never);
    }

}