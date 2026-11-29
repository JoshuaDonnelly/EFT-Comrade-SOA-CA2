namespace CA_2.Models;

public class PlayerHideoutProgress
{
    // Database key
    public int Id { get; set; }
    // This is obtained from the authenticated token
    public string UserId { get; set; } = string.Empty;
    // Foreign key identifying the station being tracked
    public int StationId { get; set; }
    // 0 = not constructed. Positive values represent constructed station levels.
    public int CurrentLevel { get; set; } = 0;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    // Navigation property to the shared station
    public HideoutStation Station { get; set; } = null!;
}