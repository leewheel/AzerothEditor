namespace AzerothEditor.Models;

public class BroadcastText
{
    public int Id { get; set; }
    public int LanguageId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Text1 { get; set; } = string.Empty;
    public int EmoteId1 { get; set; }
    public int EmoteId2 { get; set; }
    public int EmoteId3 { get; set; }
    public int EmoteDelay1 { get; set; }
    public int EmoteDelay2 { get; set; }
    public int EmoteDelay3 { get; set; }
    public int SoundEntriesId { get; set; }
    public int SoundEntriesId1 { get; set; }
    public int BroadcastTextId { get; set; }
    public int ChatBubbleDuration { get; set; }
    public int EmotesId { get; set; }
    public string VerifiedBuild { get; set; } = string.Empty;
}
