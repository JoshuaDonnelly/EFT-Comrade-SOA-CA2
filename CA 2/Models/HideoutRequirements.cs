namespace CA_2.Models;

// One requirement for an upgrade
public class HideoutRequirements
{
    // Database generated id
    public int Id { get; set; }
    // Original Id from Json
    public int SourceId { get; set; }
    public int UpgradeId { get; set; }
    // Requirement category, "item", "trader" "module"
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    // Num of items
    public int Quantity { get; set; }
    // Navigation to associated upgrade
    public HideoutUpgrade Upgrade { get; set; } = null!;
}