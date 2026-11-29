namespace CA_2.Models;

// Represents one upgrade for a station
public class HideoutUpgrade
{
    public int Id { get; set; }
    public int StationId { get; set; }
    public int Level { get; set; }
    // null! tells the compiler EF Core will populate this.
    public HideoutStation Station { get; set; } = null!;
    // Requirements needed for this particular upgrade.
    public List<HideoutRequirements> Requirements { get; set; } = [];
}