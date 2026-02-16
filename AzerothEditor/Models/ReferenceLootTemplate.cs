namespace AzerothEditor.Models;

public class ReferenceLootTemplate
{
    public int Entry { get; set; }
    public int Item { get; set; }
    public float Chance { get; set; }
    public int GroupId { get; set; }
    public int MinCount { get; set; } = 1;
    public int MaxCount { get; set; } = 1;
    public string Comment { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;
    public string ItemNameLocale { get; set; } = string.Empty;
}
