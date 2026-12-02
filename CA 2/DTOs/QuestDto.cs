namespace CA_2.DTOs;

public record QuestDto
(
    int Id,
    string Title,
    int RequiredLevel,
    int Experience,
    string? WikiUrl,
    List<UnlockedItemDto> Unlocks,
    List<QuestReputationDto> Reputation,
    List<QuestObjectiveDto> Objectives
);