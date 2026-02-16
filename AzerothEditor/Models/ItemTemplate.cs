namespace AzerothEditor.Models;

public class ItemTemplate
{
    public int Entry { get; set; }
    public int Class { get; set; }
    public int Subclass { get; set; }
    public int SoundOverrideSubclass { get; set; } = -1;
    public string Name { get; set; } = string.Empty;
    public int Displayid { get; set; }
    public int Quality { get; set; }
    public int Flags { get; set; }
    public int FlagsExtra { get; set; }
    public int BuyCount { get; set; } = 1;
    public long BuyPrice { get; set; }
    public long SellPrice { get; set; }
    public int InventoryType { get; set; }
    public int AllowableClass { get; set; } = -1;
    public int AllowableRace { get; set; } = -1;
    public int ItemLevel { get; set; }
    public int RequiredLevel { get; set; }
    public int RequiredSkill { get; set; }
    public int RequiredSkillRank { get; set; }
    public int RequiredSpell { get; set; }
    public int RequiredHonorRank { get; set; }
    public int RequiredCityRank { get; set; }
    public int RequiredReputationFaction { get; set; }
    public int RequiredReputationRank { get; set; }
    public int Maxcount { get; set; }
    public int Stackable { get; set; } = 1;
    public int ContainerSlots { get; set; }
    public int StatType1 { get; set; }
    public int StatValue1 { get; set; }
    public int StatType2 { get; set; }
    public int StatValue2 { get; set; }
    public int StatType3 { get; set; }
    public int StatValue3 { get; set; }
    public int StatType4 { get; set; }
    public int StatValue4 { get; set; }
    public int StatType5 { get; set; }
    public int StatValue5 { get; set; }
    public int StatType6 { get; set; }
    public int StatValue6 { get; set; }
    public int StatType7 { get; set; }
    public int StatValue7 { get; set; }
    public int StatType8 { get; set; }
    public int StatValue8 { get; set; }
    public int StatType9 { get; set; }
    public int StatValue9 { get; set; }
    public int StatType10 { get; set; }
    public int StatValue10 { get; set; }
    public int ScalingStatDistribution { get; set; }
    public int ScalingStatValue { get; set; }
    public float DmgMin1 { get; set; }
    public float DmgMax1 { get; set; }
    public int DmgType1 { get; set; }
    public float DmgMin2 { get; set; }
    public float DmgMax2 { get; set; }
    public int DmgType2 { get; set; }
    public int Armor { get; set; }
    public int HolyRes { get; set; }
    public int FireRes { get; set; }
    public int NatureRes { get; set; }
    public int FrostRes { get; set; }
    public int ShadowRes { get; set; }
    public int ArcaneRes { get; set; }
    public int Delay { get; set; } = 1000;
    public int AmmoType { get; set; }
    public float RangedModRange { get; set; }
    public int Spellid1 { get; set; }
    public int Spelltrigger1 { get; set; }
    public int Spellcharges1 { get; set; }
    public float SpellppmRate1 { get; set; }
    public int Spellcooldown1 { get; set; } = -1;
    public int Spellcategory1 { get; set; }
    public int Spellcategorycooldown1 { get; set; } = -1;
    public int Spellid2 { get; set; }
    public int Spelltrigger2 { get; set; }
    public int Spellcharges2 { get; set; }
    public float SpellppmRate2 { get; set; }
    public int Spellcooldown2 { get; set; } = -1;
    public int Spellcategory2 { get; set; }
    public int Spellcategorycooldown2 { get; set; } = -1;
    public int Spellid3 { get; set; }
    public int Spelltrigger3 { get; set; }
    public int Spellcharges3 { get; set; }
    public float SpellppmRate3 { get; set; }
    public int Spellcooldown3 { get; set; } = -1;
    public int Spellcategory3 { get; set; }
    public int Spellcategorycooldown3 { get; set; } = -1;
    public int Spellid4 { get; set; }
    public int Spelltrigger4 { get; set; }
    public int Spellcharges4 { get; set; }
    public float SpellppmRate4 { get; set; }
    public int Spellcooldown4 { get; set; } = -1;
    public int Spellcategory4 { get; set; }
    public int Spellcategorycooldown4 { get; set; } = -1;
    public int Spellid5 { get; set; }
    public int Spelltrigger5 { get; set; }
    public int Spellcharges5 { get; set; }
    public float SpellppmRate5 { get; set; }
    public int Spellcooldown5 { get; set; } = -1;
    public int Spellcategory5 { get; set; }
    public int Spellcategorycooldown5 { get; set; } = -1;
    public int Bonding { get; set; }
    public string Description { get; set; } = string.Empty;
    public int PageText { get; set; }
    public int LanguageID { get; set; }
    public int PageMaterial { get; set; }
    public int Startquest { get; set; }
    public int Lockid { get; set; }
    public int Material { get; set; }
    public int Sheath { get; set; }
    public int RandomProperty { get; set; }
    public int RandomSuffix { get; set; }
    public int Block { get; set; }
    public int Itemset { get; set; }
    public int MaxDurability { get; set; }
    public int Area { get; set; }
    public int Map { get; set; }
    public int BagFamily { get; set; }
    public int TotemCategory { get; set; }
    public int SocketColor1 { get; set; }
    public int SocketContent1 { get; set; }
    public int SocketColor2 { get; set; }
    public int SocketContent2 { get; set; }
    public int SocketColor3 { get; set; }
    public int SocketContent3 { get; set; }
    public int SocketBonus { get; set; }
    public int GemProperties { get; set; }
    public int RequiredDisenchantSkill { get; set; } = -1;
    public float ArmorDamageModifier { get; set; }
    public int Duration { get; set; }
    public int ItemLimitCategory { get; set; }
    public int HolidayId { get; set; }
    public string ScriptName { get; set; } = string.Empty;
    public int DisenchantID { get; set; }
    public int FoodType { get; set; }
    public int MinMoneyLoot { get; set; }
    public int MaxMoneyLoot { get; set; }
    public int FlagsCustom { get; set; }
    public int VerifiedBuild { get; set; }

    public string ClassName => Class switch
    {
        0 => "消耗品",
        1 => "容器",
        2 => "武器",
        3 => "宝石",
        4 => "护甲",
        5 => "材料",
        6 => "弹药",
        7 => "商品",
        8 => "配方",
        9 => "钱币",
        10 => "箭矢",
        11 => "子弹",
        12 => "任务物品",
        13 => "钥匙",
        14 => "永久物品",
        15 => "杂项",
        16 => "雕文",
        17 => "战斗宠物",
        18 => "战网帐号绑定物品",
        _ => $"未知({Class})"
    };

    public string QualityName => Quality switch
    {
        0 => "垃圾",
        1 => "普通",
        2 => "优秀",
        3 => "精良",
        4 => "史诗",
        5 => "传说",
        6 => "神器",
        7 => "传家宝",
        _ => $"未知({Quality})"
    };

    public string InventoryTypeName => InventoryType switch
    {
        0 => "非装备",
        1 => "头部",
        2 => "颈部",
        3 => "肩部",
        4 => "衬衫",
        5 => "胸部",
        6 => "腰部",
        7 => "腿部",
        8 => "脚",
        9 => "手腕",
        10 => "手",
        11 => "手指",
        12 => "饰品",
        13 => "单手武器",
        14 => "盾牌",
        15 => "远程",
        16 => "背部",
        17 => "双手武器",
        18 => "袋子",
        19 => "Tabard",
        20 => "长袍",
        21 => "主手武器",
        22 => "副手物品",
        23 => "箭袋",
        24 => "投掷武器",
        25 => "枪",
        26 => "弓",
        27 => "弩",
        28 => "魔杖",
        _ => $"未知({InventoryType})"
    };

    public string DisplayName { get; set; } = string.Empty;
}
