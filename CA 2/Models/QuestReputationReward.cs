namespace CA_2.Models;

public class QuestReputationReward
{
    public int Id { get; set; }
    public int QuestId { get; set; }
    public int TraderId { get; set; }
    public decimal ReputationChange { get; set; }
    public Quest Quest { get; set; } = null!;
}