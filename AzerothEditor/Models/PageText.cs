namespace AzerothEditor.Models;

public class PageText
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int NextPageId { get; set; }
    public int VerifiedBuild { get; set; }
}
