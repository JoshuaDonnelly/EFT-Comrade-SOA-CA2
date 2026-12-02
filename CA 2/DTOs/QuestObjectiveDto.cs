namespace CA_2.DTOs;

public record QuestObjectiveDto(
    string Type,
    string Target,
    int? RequiredAmount
);