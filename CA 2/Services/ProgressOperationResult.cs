using CA_2.DTOs;

namespace CA_2.Services;

public enum ProgressOperationStatus
{
    Success,
    QuestNotFound,
    ProgressNotFound,
    AlreadyTracked,
    InvalidStatus
}

// Record that represents the result of an operation, status describes outcome, Progress contains the DTO
public record ProgressOperationResult(
    ProgressOperationStatus Status,
    QuestProgressDto? Progress = null
);