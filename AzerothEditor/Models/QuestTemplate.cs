namespace AzerothEditor.Models;

public class QuestTemplate
{
    public int ID { get; set; }
    public int QuestType { get; set; }
    public int QuestLevel { get; set; }
    public int MinLevel { get; set; }
    public int QuestSortID { get; set; }
    public int QuestInfoID { get; set; }
    public int SuggestedGroupNum { get; set; }
    public int RequiredFactionId1 { get; set; }
    public int RequiredFactionId2 { get; set; }
    public int RequiredFactionValue1 { get; set; }
    public int RequiredFactionValue2 { get; set; }
    public int RewardNextQuest { get; set; }
    public int RewardXPDifficulty { get; set; }
    public int RewardMoney { get; set; }
    public int RewardMoneyDifficulty { get; set; }
    public int RewardDisplaySpell { get; set; }
    public int RewardSpell { get; set; }
    public int RewardHonor { get; set; }
    public int RewardKillHonor { get; set; }
    public int StartItem { get; set; }
    public int Flags { get; set; }
    public int RequiredPlayerKills { get; set; }
    public int RewardItem1 { get; set; }
    public int RewardAmount1 { get; set; }
    public int RewardItem2 { get; set; }
    public int RewardAmount2 { get; set; }
    public int RewardItem3 { get; set; }
    public int RewardAmount3 { get; set; }
    public int RewardItem4 { get; set; }
    public int RewardAmount4 { get; set; }
    public int ItemDrop1 { get; set; }
    public int ItemDropQuantity1 { get; set; }
    public int ItemDrop2 { get; set; }
    public int ItemDropQuantity2 { get; set; }
    public int ItemDrop3 { get; set; }
    public int ItemDropQuantity3 { get; set; }
    public int ItemDrop4 { get; set; }
    public int ItemDropQuantity4 { get; set; }
    public int RewardChoiceItemID1 { get; set; }
    public int RewardChoiceItemQuantity1 { get; set; }
    public int RewardChoiceItemID2 { get; set; }
    public int RewardChoiceItemQuantity2 { get; set; }
    public int RewardChoiceItemID3 { get; set; }
    public int RewardChoiceItemQuantity3 { get; set; }
    public int RewardChoiceItemID4 { get; set; }
    public int RewardChoiceItemQuantity4 { get; set; }
    public int RewardChoiceItemID5 { get; set; }
    public int RewardChoiceItemQuantity5 { get; set; }
    public int RewardChoiceItemID6 { get; set; }
    public int RewardChoiceItemQuantity6 { get; set; }
    public int POIContinent { get; set; }
    public float POIx { get; set; }
    public float POIy { get; set; }
    public int POIPriority { get; set; }
    public int RewardTitle { get; set; }
    public int RewardTalents { get; set; }
    public int RewardArenaPoints { get; set; }
    public int RewardFactionID1 { get; set; }
    public int RewardFactionValue1 { get; set; }
    public int RewardFactionOverride1 { get; set; }
    public int RewardFactionID2 { get; set; }
    public int RewardFactionValue2 { get; set; }
    public int RewardFactionOverride2 { get; set; }
    public int RewardFactionID3 { get; set; }
    public int RewardFactionValue3 { get; set; }
    public int RewardFactionOverride3 { get; set; }
    public int RewardFactionID4 { get; set; }
    public int RewardFactionValue4 { get; set; }
    public int RewardFactionOverride4 { get; set; }
    public int RewardFactionID5 { get; set; }
    public int RewardFactionValue5 { get; set; }
    public int RewardFactionOverride5 { get; set; }
    public int TimeAllowed { get; set; }
    public int AllowableRaces { get; set; }
    public string LogTitle { get; set; } = string.Empty;
    public string LogDescription { get; set; } = string.Empty;
    public string QuestDescription { get; set; } = string.Empty;
    public string AreaDescription { get; set; } = string.Empty;
    public string QuestCompletionLog { get; set; } = string.Empty;
    public int RequiredNpcOrGo1 { get; set; }
    public int RequiredNpcOrGo2 { get; set; }
    public int RequiredNpcOrGo3 { get; set; }
    public int RequiredNpcOrGo4 { get; set; }
    public int RequiredNpcOrGoCount1 { get; set; }
    public int RequiredNpcOrGoCount2 { get; set; }
    public int RequiredNpcOrGoCount3 { get; set; }
    public int RequiredNpcOrGoCount4 { get; set; }
    public int RequiredItemId1 { get; set; }
    public int RequiredItemId2 { get; set; }
    public int RequiredItemId3 { get; set; }
    public int RequiredItemId4 { get; set; }
    public int RequiredItemId5 { get; set; }
    public int RequiredItemId6 { get; set; }
    public int RequiredItemCount1 { get; set; }
    public int RequiredItemCount2 { get; set; }
    public int RequiredItemCount3 { get; set; }
    public int RequiredItemCount4 { get; set; }
    public int RequiredItemCount5 { get; set; }
    public int RequiredItemCount6 { get; set; }
    public int Unknown0 { get; set; }
    public string ObjectiveText1 { get; set; } = string.Empty;
    public string ObjectiveText2 { get; set; } = string.Empty;
    public string ObjectiveText3 { get; set; } = string.Empty;
    public string ObjectiveText4 { get; set; } = string.Empty;
    public int VerifiedBuild { get; set; }
}