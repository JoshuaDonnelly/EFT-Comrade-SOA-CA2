using CA_2.DTOs;

namespace CA_2.Services;

// Possible outcomes of changing hideout progress
public enum HideoutOperationStatus
{
    Success,
    StationNotFound,
    StationDisabled,
    AlreadyTracked,
    ProgressNotFound,
    InvalidLevel,
    ConcurrentModification
}
// Strongly typed result
public record HideoutOperationResult
(
    HideoutOperationStatus Status,
    HideoutProgressDto? Progress = null
);