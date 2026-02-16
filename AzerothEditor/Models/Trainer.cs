namespace AzerothEditor.Models;

public class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TrainerType { get; set; }
    public int GossipMenuId { get; set; }
    public int SpellListId { get; set; }
    public int VerifiedBuild { get; set; }
}
