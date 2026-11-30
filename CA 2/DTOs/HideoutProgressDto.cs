namespace CA_2.DTOs;

// Player saved progress on a station
public record HideoutProgressDto
(
    int StationId,
    string StationName,
    int CurrentLevel,
    int MaxLevel,
    DateTime UpdatedAt
);