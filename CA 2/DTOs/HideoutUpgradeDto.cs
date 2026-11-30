namespace CA_2.DTOs;

public record HideoutUpgradeDto(
    int Id,
    int Level,
    List<HideoutRequirementDto> Requirements
);
    
