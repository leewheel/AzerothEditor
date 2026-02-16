namespace AzerothEditor.Models;

public class QuestTemplateLocale
{
    public int ID { get; set; }
    public string locale { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string Objectives { get; set; } = string.Empty;
    public string EndText { get; set; } = string.Empty;
    public string CompletedText { get; set; } = string.Empty;
    public string ObjectiveText1 { get; set; } = string.Empty;
    public string ObjectiveText2 { get; set; } = string.Empty;
    public string ObjectiveText3 { get; set; } = string.Empty;
    public string ObjectiveText4 { get; set; } = string.Empty;
    public int VerifiedBuild { get; set; }
}