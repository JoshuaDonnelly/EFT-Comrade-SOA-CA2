namespace CA_2.Models;

// Represents a hideout station like workbench or nutrition unit
public class HideoutStation
{
    // This id comes directly from the hideout.json file
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImagePath  { get; set; }
    public bool IsDisabled  { get; set; }
    // Nav property, one station can have multiple upgrade levels
    public List<HideoutUpgrade> Upgrades { get; set; } = [];
    // One station can be tracked by many players
    public List<PlayerHideoutProgress> PlayerProgress { get; set; } = [];

}