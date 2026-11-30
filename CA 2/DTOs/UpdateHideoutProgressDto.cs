using System.ComponentModel.DataAnnotations;

namespace CA_2.DTOs;

// The only value a player can submit when updating
public record UpdateHideoutProgressDto
(
    [Required] int? CurrentLevel
);