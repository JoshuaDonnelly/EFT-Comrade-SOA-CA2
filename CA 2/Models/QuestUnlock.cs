namespace CA_2.Models;

public class QuestUnlock
{
    public int Id { get; set; }
    public int QuestId { get; set; }
    public string ItemId { get; set; } = string.Empty;
    public Quest Quest { get; set; } = null!;
}