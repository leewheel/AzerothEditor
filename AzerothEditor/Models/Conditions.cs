namespace AzerothEditor.Models;

public class Conditions
{
    public int SourceTypeOrReferenceId { get; set; }
    public int SourceGroup { get; set; }
    public int SourceEntry { get; set; }
    public int SourceId { get; set; }
    public int ElseGroup { get; set; }
    public int ConditionTypeOrReference { get; set; }
    public int ConditionTarget { get; set; }
    public int ConditionValue1 { get; set; }
    public int ConditionValue2 { get; set; }
    public int ConditionValue3 { get; set; }
    public int NegativeCondition { get; set; }
    public string Comment { get; set; } = string.Empty;

    public static readonly Dictionary<int, string> SourceTypes = new()
    {
        { 0, "条件参考" }, { 1, "生物掉落" }, { 2, "生物掉落" }, { 3, "生物掉落" },
        { 14, "物品掉落" }, { 15, "物品掉落" }, { 16, "物品掉落" },
        { 17, "对话菜单" }, { 18, "对话菜单选项" }, { 19, "智能事件" },
        { 20, "智能事件目标" }, { 21, "智能动作" }, { 22, "智能动作目标" },
        { 23, "智能目标" }, { 24, "智能目标目标" }, { 25, "任务显示" },
        { 26, "任务显示条件" }, { 27, "任务可用" }, { 28, "任务可用条件" },
        { 29, "任务奖励" }, { 30, "任务奖励条件" }, { 31, "任务接取" },
        { 32, "任务接取条件" }, { 33, "任务完成" }, { 34, "任务完成条件" }
    };

    public static readonly Dictionary<int, string> ConditionTypes = new()
    {
        { 0, "条件参考" }, { 1, "装备物品" }, { 2, "背包物品" }, { 3, "学习法术" },
        { 4, "任务状态" }, { 5, "任务奖励" }, { 6, "活跃事件" }, { 7, "区域ID" },
        { 8, "种族" }, { 9, "职业" }, { 10, "等级" }, { 11, "技能" },
        { 12, "声望等级" }, { 13, "团队状态" }, { 14, "性别" }, { 15, "存活" },
        { 16, "死亡" }, { 17, "在线" }, { 18, "阵营" }, { 19, "荣誉等级" },
        { 20, "竞技场等级" }, { 21, "成就" }, { 22, "物品目标" }, { 23, "货币" },
        { 24, "地图ID" }, { 25, "区域目标" }, { 26, "法术目标" }, { 27, "物品数量" },
        { 28, "时间" }, { 29, "成就逻辑" }, { 30, "距离" }, { 31, "对象进入范围" },
        { 32, "对象离开范围" }, { 33, "最近对象" }, { 34, "对象距离" }, { 35, "对象类型" }
    };

    public string SourceTypeName => SourceTypes.TryGetValue(SourceTypeOrReferenceId, out var name) ? name : $"类型{SourceTypeOrReferenceId}";
    public string ConditionTypeName => ConditionTypes.TryGetValue(ConditionTypeOrReference, out var name) ? name : $"条件{ConditionTypeOrReference}";
}
