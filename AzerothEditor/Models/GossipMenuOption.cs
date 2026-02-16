namespace AzerothEditor.Models;

public class GossipMenuOption
{
    public int MenuId { get; set; }
    public int OptionIndex { get; set; }
    public int OptionIcon { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public int OptionBroadcastTextId { get; set; }
    public int OptionType { get; set; }
    public int OptionNpcFlag { get; set; }
    public int ActionMenuId { get; set; }
    public int ActionPoiId { get; set; }
    public int BoxCoded { get; set; }
    public int BoxMoney { get; set; }
    public string BoxText { get; set; } = string.Empty;
    public int BoxBroadcastTextId { get; set; }
    public int VerifiedBuild { get; set; }
}
