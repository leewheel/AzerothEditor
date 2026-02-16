namespace AzerothEditor.Models;

public class SmartScripts
{
    public int EntryOrGuid { get; set; }
    public int SourceType { get; set; }
    public int Id { get; set; }
    public int Link { get; set; }
    public int EventType { get; set; }
    public int EventPhaseMask { get; set; }
    public int EventChance { get; set; }
    public int EventFlags { get; set; }
    public int EventParam1 { get; set; }
    public int EventParam2 { get; set; }
    public int EventParam3 { get; set; }
    public int EventParam4 { get; set; }
    public int EventParam5 { get; set; }
    public int EventParam6 { get; set; }
    public int ActionType { get; set; }
    public int ActionParam1 { get; set; }
    public int ActionParam2 { get; set; }
    public int ActionParam3 { get; set; }
    public int ActionParam4 { get; set; }
    public int ActionParam5 { get; set; }
    public int ActionParam6 { get; set; }
    public int TargetType { get; set; }
    public int TargetParam1 { get; set; }
    public int TargetParam2 { get; set; }
    public int TargetParam3 { get; set; }
    public int TargetParam4 { get; set; }
    public float TargetX { get; set; }
    public float TargetY { get; set; }
    public float TargetZ { get; set; }
    public float TargetO { get; set; }
    public string Comment { get; set; } = string.Empty;

    public string SourceTypeName => SourceType switch
    {
        0 => "NPC",
        1 => "游戏对象",
        2 => "区域触发",
        3 => "区域触发(结束)",
        4 => "区域触发(进入)",
        5 => "区域触发(离开)",
        6 => "事件",
        7 => "事件(结束)",
        8 => "事件(更新)",
        9 => "任务",
        10 => "法术",
        _ => $"类型{SourceType}"
    };

    public string DisplayName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
}
