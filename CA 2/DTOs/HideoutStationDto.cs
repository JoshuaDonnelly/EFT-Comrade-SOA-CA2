namespace CA_2.DTOs;

// Full station information
public record HideoutStationDto
(
    int Id,
    string Name,
    string Description,
    string? ImagePath,
    bool IsDisabled,
    int MaxLevel,
    List<HideoutUpgradeDto> Upgrades
);