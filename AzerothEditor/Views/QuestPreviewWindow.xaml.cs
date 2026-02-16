using System;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Collections.Generic;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;

namespace AzerothEditor.Views;

public partial class QuestPreviewWindow : Window
{
    private MainWindow? mainWindow;
    private DispatcherTimer? snapTimer;
    private bool isDragging = false;
    private bool isForceClosing = false;
    private const string LOCALE = "zhCN";
    private static readonly object cacheLock = new();
    private static readonly Dictionary<int, string> npcNameCache = new();
    private static readonly Dictionary<int, string> goNameCache = new();
    private static readonly Dictionary<int, string> itemNameCache = new();
    private static readonly Dictionary<int, string> questTitleCache = new();

    private static readonly Dictionary<int, string> QuestInfoNames = new()
    {
        { 0, "" }, { 1, "组队" }, { 21, "生活技能" }, { 41, "PvP" },
        { 62, "竞技场" }, { 81, "地下城" }, { 82, "世界事件" }, { 83, "传说" },
        { 84, "团队" }, { 85, "英雄" }, { 88, "小型团队" }, { 89, "场景战役" }
    };

    private static readonly Dictionary<int, string> RaceNames = new()
    {
        { 1, "人类" }, { 2, "兽人" }, { 4, "矮人" }, { 8, "暗夜精灵" },
        { 16, "亡灵" }, { 32, "牛头人" }, { 64, "侏儒" }, { 128, "巨魔" },
        { 512, "血精灵" }, { 1024, "德莱尼" }
    };

    public QuestPreviewWindow()
    {
        InitializeComponent();
        snapTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        snapTimer.Tick += SnapTimer_Tick;
    }

    public void SetMainWindow(MainWindow window)
    {
        mainWindow = window;
        mainWindow.LocationChanged += MainWindow_LocationChanged;
    }

    private void MainWindow_LocationChanged(object? sender, EventArgs e)
    {
        if (mainWindow != null && !isDragging && this.IsVisible)
            CheckAndSnapToMainWindow();
    }

    private void SnapTimer_Tick(object? sender, EventArgs e)
    {
        if (!isDragging && mainWindow != null && this.IsVisible)
            CheckAndSnapToMainWindow();
    }

    private void CheckAndSnapToMainWindow()
    {
        if (mainWindow == null) return;
        double snapDistance = 30;
        double mainWindowRight = mainWindow.Left + mainWindow.Width;
        double mainWindowLeft = mainWindow.Left;
        double mainWindowTop = mainWindow.Top;

        bool shouldSnapRight = Math.Abs(this.Left - mainWindowRight - 5) < snapDistance;
        bool shouldSnapLeft = Math.Abs(this.Left + this.Width - mainWindowLeft + 5) < snapDistance;
        bool isAlignedVertically = Math.Abs(this.Top - mainWindowTop) < snapDistance;

        if ((shouldSnapRight || shouldSnapLeft) && isAlignedVertically)
        {
            if (shouldSnapRight) this.Left = mainWindowRight + 5;
            else if (shouldSnapLeft) this.Left = mainWindowLeft - this.Width - 5;
            this.Top = mainWindowTop;
            this.Height = mainWindow.Height;
        }
    }

    public async System.Threading.Tasks.Task UpdatePreviewAsync(QuestTemplate quest, QuestTemplateLocale? questLocale = null)
    {
        ClearAllFields();

        txtPreviewTitle.Text = !string.IsNullOrEmpty(questLocale?.Title) ? questLocale.Title : quest.LogTitle;
        txtPreviewLevel.Text = quest.QuestLevel > 0 ? $"等级: {quest.QuestLevel}" : "";
        txtPreviewMinLevel.Text = quest.MinLevel > 0 ? $"需求等级: {quest.MinLevel}" : "";

        if (QuestInfoNames.TryGetValue(quest.QuestInfoID, out var questInfo) && !string.IsNullOrEmpty(questInfo))
            txtPreviewType.Text = $"类型: {questInfo}";

        var side = GetSideFromRaces(quest.AllowableRaces);
        txtPreviewSide.Text = !string.IsNullOrEmpty(side) ? $"阵营: {side}" : "";

        var races = GetRacesFromMask(quest.AllowableRaces);
        txtPreviewRaces.Text = races.Count > 0 ? $"种族: {string.Join(", ", races)}" : "";

        if (quest.RewardMoney > 0)
        {
            int gold = quest.RewardMoney / 10000;
            int silver = (quest.RewardMoney % 10000) / 100;
            int copper = quest.RewardMoney % 100;
            txtPreviewRewardMoney.Text = $"需求金钱: {gold}金 {silver}银 {copper}铜";
        }

        txtPreviewDifficulty.Text = GetDifficultyLevels(quest);

        await LoadQuestStartersAsync(quest);
        await LoadQuestEndersAsync(quest);

        var flags = quest.Flags;
        if ((flags & 0x00004000) != 0) txtPreviewRepeatable.Text = "可重复";
        else if ((flags & 0x00000100) != 0) txtPreviewRepeatable.Text = "每日任务";
        else if ((flags & 0x00000200) != 0) txtPreviewRepeatable.Text = "每周任务";

        txtPreviewSharable.Text = (flags & 0x00000008) != 0 ? "可共享" : "不可共享";
        txtPreviewCurrentQuest.Text = $"[{quest.ID}] {(!string.IsNullOrEmpty(questLocale?.Title) ? questLocale.Title : quest.LogTitle)}";

        await LoadSeriesQuestsAsync(quest.ID, quest);

        txtPreviewObjectives.Text = !string.IsNullOrEmpty(questLocale?.Objectives) ? questLocale.Objectives : quest.LogDescription;
        txtPreviewAreaDesc.Text = !string.IsNullOrEmpty(quest.AreaDescription) ? quest.AreaDescription : "";

        await LoadNpcOrGoObjectivesAsync(quest, questLocale);
        await LoadItemObjectivesAsync(quest);
        LoadFactionObjectives(quest);

        txtPreviewDescription.Text = !string.IsNullOrEmpty(questLocale?.Details) ? questLocale.Details : quest.QuestDescription;

        await LoadProgressTextAsync(quest.ID);
        await LoadCompletionTextAsync(quest.ID);

        await LoadRewardsAsync(quest);
        await LoadGainsAsync(quest);
    }

    private void ClearAllFields()
    {
        txtPreviewTitle.Text = "";
        txtPreviewLevel.Text = "";
        txtPreviewMinLevel.Text = "";
        txtPreviewType.Text = "";
        txtPreviewSide.Text = "";
        txtPreviewRaces.Text = "";
        txtPreviewClasses.Text = "";
        txtPreviewRewardMoney.Text = "";
        txtPreviewDifficulty.Text = "";
        txtPreviewItemStarter.Text = "";
        txtPreviewNpcStarters.Text = "";
        txtPreviewGoStarters.Text = "";
        txtPreviewNpcEnders.Text = "";
        txtPreviewGoEnders.Text = "";
        txtPreviewRepeatable.Text = "";
        txtPreviewSharable.Text = "";
        txtPreviewPrevQuests.Text = "";
        txtPreviewCurrentQuest.Text = "";
        txtPreviewNextQuests.Text = "";
        txtPreviewEnabledBy.Text = "";
        txtPreviewObjectives.Text = "";
        txtPreviewAreaDesc.Text = "";
        txtPreviewNpcOrGoObjectives.Text = "";
        txtPreviewItemObjectives.Text = "";
        txtPreviewFactionObjectives.Text = "";
        txtPreviewDescription.Text = "";
        txtPreviewProgress.Text = "";
        txtPreviewCompletion.Text = "";
        txtPreviewRewardMoneyText.Text = "";
        txtPreviewRewardSpell.Text = "";
        txtPreviewRewardItems.Text = "";
        txtPreviewRewardChoiceItems.Text = "";
        txtPreviewGains.Text = "";
    }

    private string GetSideFromRaces(int allowableRaces)
    {
        int allianceMask = 1 | 4 | 8 | 64 | 1024;
        int hordeMask = 2 | 16 | 32 | 128 | 512;
        bool hasAlliance = (allowableRaces & allianceMask) != 0;
        bool hasHorde = (allowableRaces & hordeMask) != 0;
        if (hasAlliance && !hasHorde) return "联盟";
        if (hasHorde && !hasAlliance) return "部落";
        if (hasAlliance && hasHorde) return "双方";
        return "";
    }

    private List<string> GetRacesFromMask(int mask)
    {
        var races = new List<string>();
        foreach (var kvp in RaceNames)
            if ((mask & kvp.Key) != 0) races.Add(kvp.Value);
        return races;
    }

    private string GetDifficultyLevels(QuestTemplate quest)
    {
        if (quest.QuestLevel <= 0) return "";
        var sb = new StringBuilder();
        sb.Append("难度: ");
        if (quest.MinLevel > 0 && quest.MinLevel < quest.QuestLevel - 4)
            sb.Append($"红色({quest.MinLevel}) ");
        if (quest.MinLevel == 0 || quest.MinLevel < quest.QuestLevel - 2)
        {
            int orange = quest.MinLevel > quest.QuestLevel - 4 ? quest.MinLevel : quest.QuestLevel - 4;
            sb.Append($"橙色({orange}) ");
        }
        int yellow = quest.MinLevel > quest.QuestLevel - 2 ? quest.MinLevel : quest.QuestLevel - 2;
        sb.Append($"黄色({yellow}) ");
        sb.Append($"绿色({quest.QuestLevel + 3}) ");
        sb.Append($"灰色({quest.QuestLevel + 3 + (int)Math.Ceiling(12.0 * quest.QuestLevel / 80)})");
        return sb.ToString();
    }

    private async System.Threading.Tasks.Task LoadQuestStartersAsync(QuestTemplate quest)
    {
        if (quest.StartItem > 0)
        {
            var itemName = await GetItemNameAsync(quest.StartItem);
            txtPreviewItemStarter.Text = $"起始物品: [{quest.StartItem}] {itemName}";
        }

        try
        {
            var query = "SELECT id FROM creature_queststarter WHERE quest = @questId";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@questId", quest.ID) });
            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetNpcNameAsync(id);
                sb.AppendLine($"NPC: [{id}] {name}");
            }
            txtPreviewNpcStarters.Text = sb.ToString();
        }
        catch { }

        try
        {
            var query = "SELECT id FROM gameobject_queststarter WHERE quest = @questId";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@questId", quest.ID) });
            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetGoNameAsync(id);
                sb.AppendLine($"对象: [{id}] {name}");
            }
            txtPreviewGoStarters.Text = sb.ToString();
        }
        catch { }
    }

    private async System.Threading.Tasks.Task LoadQuestEndersAsync(QuestTemplate quest)
    {
        try
        {
            var query = "SELECT id FROM creature_questender WHERE quest = @questId";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@questId", quest.ID) });
            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetNpcNameAsync(id);
                sb.AppendLine($"NPC: [{id}] {name}");
            }
            txtPreviewNpcEnders.Text = sb.ToString();
        }
        catch { }

        try
        {
            var query = "SELECT id FROM gameobject_questender WHERE quest = @questId";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@questId", quest.ID) });
            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetGoNameAsync(id);
                sb.AppendLine($"对象: [{id}] {name}");
            }
            txtPreviewGoEnders.Text = sb.ToString();
        }
        catch { }
    }

    private async System.Threading.Tasks.Task LoadNpcOrGoObjectivesAsync(QuestTemplate quest, QuestTemplateLocale? questLocale)
    {
        var sb = new StringBuilder();
        for (int i = 1; i <= 4; i++)
        {
            var count = i switch { 1 => quest.RequiredNpcOrGoCount1, 2 => quest.RequiredNpcOrGoCount2, 3 => quest.RequiredNpcOrGoCount3, 4 => quest.RequiredNpcOrGoCount4, _ => 0 };
            if (count <= 0) continue;
            var npcOrGo = i switch { 1 => quest.RequiredNpcOrGo1, 2 => quest.RequiredNpcOrGo2, 3 => quest.RequiredNpcOrGo3, 4 => quest.RequiredNpcOrGo4, _ => 0 };
            var objText = i switch { 1 => questLocale?.ObjectiveText1 ?? quest.ObjectiveText1, 2 => questLocale?.ObjectiveText2 ?? quest.ObjectiveText2, 3 => questLocale?.ObjectiveText3 ?? quest.ObjectiveText3, 4 => questLocale?.ObjectiveText4 ?? quest.ObjectiveText4, _ => "" };

            string name;
            if (npcOrGo > 0) name = await GetNpcNameAsync(npcOrGo);
            else if (npcOrGo < 0) name = await GetGoNameAsync(-npcOrGo);
            else continue;

            var displayText = !string.IsNullOrEmpty(objText) ? objText : name;
            sb.AppendLine($"• {displayText} ({count})");
        }
        txtPreviewNpcOrGoObjectives.Text = sb.ToString();
    }

    private async System.Threading.Tasks.Task LoadItemObjectivesAsync(QuestTemplate quest)
    {
        var sb = new StringBuilder();
        for (int i = 1; i <= 6; i++)
        {
            var itemId = i switch { 1 => quest.RequiredItemId1, 2 => quest.RequiredItemId2, 3 => quest.RequiredItemId3, 4 => quest.RequiredItemId4, 5 => quest.RequiredItemId5, 6 => quest.RequiredItemId6, _ => 0 };
            var count = i switch { 1 => quest.RequiredItemCount1, 2 => quest.RequiredItemCount2, 3 => quest.RequiredItemCount3, 4 => quest.RequiredItemCount4, 5 => quest.RequiredItemCount5, 6 => quest.RequiredItemCount6, _ => 0 };
            if (itemId <= 0 || count <= 0) continue;
            var name = await GetItemNameAsync(itemId);
            sb.AppendLine($"• [{itemId}] {name} ({count})");
        }
        txtPreviewItemObjectives.Text = sb.ToString();
    }

    private void LoadFactionObjectives(QuestTemplate quest)
    {
        var sb = new StringBuilder();
        if (quest.RequiredFactionId1 > 0 && quest.RequiredFactionValue1 > 0)
            sb.AppendLine($"• 阵营 {quest.RequiredFactionId1}: {GetFactionStanding(quest.RequiredFactionValue1)}");
        if (quest.RequiredFactionId2 > 0 && quest.RequiredFactionValue2 > 0)
            sb.AppendLine($"• 阵营 {quest.RequiredFactionId2}: {GetFactionStanding(quest.RequiredFactionValue2)}");
        txtPreviewFactionObjectives.Text = sb.ToString();
    }

    private string GetFactionStanding(int value)
    {
        if (value >= 42000) return "崇拜";
        if (value >= 21000) return "崇敬";
        if (value >= 9000) return "尊敬";
        if (value >= 3000) return "友善";
        if (value >= 900) return "中立";
        return "";
    }

    private async System.Threading.Tasks.Task LoadProgressTextAsync(int questId)
    {
        try
        {
            var query = "SELECT CompletionText FROM quest_request_items_locale WHERE ID = @id AND locale = @locale";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", questId), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                txtPreviewProgress.Text = Convert.ToString(dt.Rows[0]["CompletionText"]) ?? "";
                return;
            }
        }
        catch { }
        try
        {
            var query = "SELECT CompletionText FROM quest_request_items WHERE ID = @id";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", questId) });
            if (dt.Rows.Count > 0)
                txtPreviewProgress.Text = Convert.ToString(dt.Rows[0]["CompletionText"]) ?? "";
        }
        catch { }
    }

    private async System.Threading.Tasks.Task LoadCompletionTextAsync(int questId)
    {
        try
        {
            var query = "SELECT RewardText FROM quest_offer_reward_locale WHERE ID = @id AND locale = @locale";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", questId), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                txtPreviewCompletion.Text = Convert.ToString(dt.Rows[0]["RewardText"]) ?? "";
                return;
            }
        }
        catch { }
        try
        {
            var query = "SELECT RewardText FROM quest_offer_reward WHERE ID = @id";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", questId) });
            if (dt.Rows.Count > 0)
                txtPreviewCompletion.Text = Convert.ToString(dt.Rows[0]["RewardText"]) ?? "";
        }
        catch { }
    }

    private async System.Threading.Tasks.Task LoadRewardsAsync(QuestTemplate quest)
    {
        if (quest.RewardMoney > 0)
        {
            int gold = quest.RewardMoney / 10000;
            int silver = (quest.RewardMoney % 10000) / 100;
            int copper = quest.RewardMoney % 100;
            txtPreviewRewardMoneyText.Text = $"你将获得: {gold}金 {silver}银 {copper}铜";
        }

        var spellId = quest.RewardDisplaySpell > 0 ? quest.RewardDisplaySpell : quest.RewardSpell;
        if (spellId > 0) txtPreviewRewardSpell.Text = $"你将学会法术: [{spellId}]";

        var itemsSb = new StringBuilder();
        if (quest.RewardItem1 > 0 && quest.RewardAmount1 > 0)
        {
            var name = await GetItemNameAsync(quest.RewardItem1);
            itemsSb.AppendLine($"[{quest.RewardItem1}] {name} x{quest.RewardAmount1}");
        }
        if (quest.RewardItem2 > 0 && quest.RewardAmount2 > 0)
        {
            var name = await GetItemNameAsync(quest.RewardItem2);
            itemsSb.AppendLine($"[{quest.RewardItem2}] {name} x{quest.RewardAmount2}");
        }
        if (quest.RewardItem3 > 0 && quest.RewardAmount3 > 0)
        {
            var name = await GetItemNameAsync(quest.RewardItem3);
            itemsSb.AppendLine($"[{quest.RewardItem3}] {name} x{quest.RewardAmount3}");
        }
        if (quest.RewardItem4 > 0 && quest.RewardAmount4 > 0)
        {
            var name = await GetItemNameAsync(quest.RewardItem4);
            itemsSb.AppendLine($"[{quest.RewardItem4}] {name} x{quest.RewardAmount4}");
        }
        txtPreviewRewardItems.Text = itemsSb.ToString();

        var choiceSb = new StringBuilder();
        for (int i = 1; i <= 6; i++)
        {
            var itemId = i switch { 1 => quest.RewardChoiceItemID1, 2 => quest.RewardChoiceItemID2, 3 => quest.RewardChoiceItemID3, 4 => quest.RewardChoiceItemID4, 5 => quest.RewardChoiceItemID5, 6 => quest.RewardChoiceItemID6, _ => 0 };
            var count = i switch { 1 => quest.RewardChoiceItemQuantity1, 2 => quest.RewardChoiceItemQuantity2, 3 => quest.RewardChoiceItemQuantity3, 4 => quest.RewardChoiceItemQuantity4, 5 => quest.RewardChoiceItemQuantity5, 6 => quest.RewardChoiceItemQuantity6, _ => 0 };
            if (itemId > 0 && count > 0)
            {
                var name = await GetItemNameAsync(itemId);
                choiceSb.AppendLine($"[{itemId}] {name} x{count}");
            }
        }
        txtPreviewRewardChoiceItems.Text = choiceSb.ToString();
    }

    private async System.Threading.Tasks.Task LoadGainsAsync(QuestTemplate quest)
    {
        var sb = new StringBuilder();
        if (quest.RewardXPDifficulty > 0) sb.AppendLine($"• 经验奖励 (难度: {quest.RewardXPDifficulty})");
        if (quest.RewardTalents > 0) sb.AppendLine($"• {quest.RewardTalents} 天赋点");
        if (quest.RewardHonor > 0) sb.AppendLine($"• {quest.RewardHonor} 荣誉点");
        if (quest.RewardArenaPoints > 0) sb.AppendLine($"• {quest.RewardArenaPoints} 竞技场点");

        for (int i = 1; i <= 5; i++)
        {
            var factionId = i switch { 1 => quest.RewardFactionID1, 2 => quest.RewardFactionID2, 3 => quest.RewardFactionID3, 4 => quest.RewardFactionID4, 5 => quest.RewardFactionID5, _ => 0 };
            var value = i switch { 1 => quest.RewardFactionValue1, 2 => quest.RewardFactionValue2, 3 => quest.RewardFactionValue3, 4 => quest.RewardFactionValue4, 5 => quest.RewardFactionValue5, _ => 0 };
            if (factionId > 0 && value > 0) sb.AppendLine($"• 阵营 {factionId}: +{value} 声望");
        }
        txtPreviewGains.Text = sb.ToString();
    }

    private async System.Threading.Tasks.Task LoadSeriesQuestsAsync(int currentQuestId, QuestTemplate quest)
    {
        try
        {
            var prevSb = new StringBuilder();
            var nextSb = new StringBuilder();

            var prevQuery = "SELECT ID, LogTitle FROM quest_template WHERE RewardNextQuest = @id";
            var prevDt = await DatabaseService.ExecuteQueryAsync(prevQuery, new[] { new MySqlParameter("@id", currentQuestId) });

            foreach (System.Data.DataRow row in prevDt.Rows)
            {
                var id = Convert.ToInt32(row["ID"]);
                var title = await GetQuestTitleAsync(id);
                prevSb.AppendLine($"[{id}] {title}");
            }

            if (quest.RewardNextQuest > 0 && quest.RewardNextQuest != currentQuestId)
            {
                var nextQuery = "SELECT ID, LogTitle FROM quest_template WHERE ID = @id";
                var nextDt = await DatabaseService.ExecuteQueryAsync(nextQuery, new[] { new MySqlParameter("@id", quest.RewardNextQuest) });

                foreach (System.Data.DataRow row in nextDt.Rows)
                {
                    var id = Convert.ToInt32(row["ID"]);
                    var title = await GetQuestTitleAsync(id);
                    nextSb.AppendLine($"[{id}] {title}");
                }
            }

            txtPreviewPrevQuests.Text = prevSb.ToString();
            txtPreviewNextQuests.Text = nextSb.ToString();
        }
        catch { }
    }

    private async System.Threading.Tasks.Task<string> GetNpcNameAsync(int npcId)
    {
        lock (cacheLock) { if (npcNameCache.TryGetValue(npcId, out var name)) return name; }

        try
        {
            var query = "SELECT Name FROM creature_template_locale WHERE Entry = @id AND locale = @locale";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", npcId), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock) { npcNameCache[npcId] = name; }
                return name;
            }
        }
        catch { }

        try
        {
            var query = "SELECT Name FROM creature_template WHERE Entry = @id";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", npcId) });
            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock) { npcNameCache[npcId] = name; }
                return name;
            }
        }
        catch { }
        return "未知";
    }

    private async System.Threading.Tasks.Task<string> GetGoNameAsync(int goId)
    {
        lock (cacheLock) { if (goNameCache.TryGetValue(goId, out var name)) return name; }

        try
        {
            var query = "SELECT Name FROM gameobject_template_locale WHERE Entry = @id AND locale = @locale";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", goId), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock) { goNameCache[goId] = name; }
                return name;
            }
        }
        catch { }

        try
        {
            var query = "SELECT Name FROM gameobject_template WHERE Entry = @id";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", goId) });
            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock) { goNameCache[goId] = name; }
                return name;
            }
        }
        catch { }
        return "未知";
    }

    private async System.Threading.Tasks.Task<string> GetItemNameAsync(int itemId)
    {
        lock (cacheLock) { if (itemNameCache.TryGetValue(itemId, out var name)) return name; }

        try
        {
            var query = "SELECT Name FROM item_template_locale WHERE ID = @id AND locale = @locale";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", itemId), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock) { itemNameCache[itemId] = name; }
                return name;
            }
        }
        catch { }

        try
        {
            var query = "SELECT Name FROM item_template WHERE Entry = @id";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", itemId) });
            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock) { itemNameCache[itemId] = name; }
                return name;
            }
        }
        catch { }
        return "未知";
    }

    private async System.Threading.Tasks.Task<string> GetQuestTitleAsync(int questId)
    {
        lock (cacheLock) { if (questTitleCache.TryGetValue(questId, out var title)) return title; }

        try
        {
            var query = "SELECT Title FROM quest_template_locale WHERE ID = @id AND locale = @locale";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", questId), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                var title = Convert.ToString(dt.Rows[0]["Title"]) ?? "";
                lock (cacheLock) { questTitleCache[questId] = title; }
                return title;
            }
        }
        catch { }

        try
        {
            var query = "SELECT LogTitle FROM quest_template WHERE ID = @id";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@id", questId) });
            if (dt.Rows.Count > 0)
            {
                var title = Convert.ToString(dt.Rows[0]["LogTitle"]) ?? "";
                lock (cacheLock) { questTitleCache[questId] = title; }
                return title;
            }
        }
        catch { }
        return "未知";
    }

    public void ShowAtMainWindow()
    {
        if (mainWindow != null)
        {
            double mainWindowRight = mainWindow.Left + mainWindow.Width;
            this.Left = mainWindowRight + 5;
            this.Top = mainWindow.Top;
            this.Height = mainWindow.Height;
        }
        this.Show();
        this.Activate();
        snapTimer?.Start();
    }

    public void ForceClose()
    {
        isForceClosing = true;
        this.Close();
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        snapTimer?.Stop();
        this.Hide();
    }

    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) { isDragging = true; this.DragMove(); isDragging = false; }
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) { isDragging = true; this.DragMove(); isDragging = false; }
    }

    private void Window_LocationChanged(object sender, EventArgs e) { }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (isForceClosing) { e.Cancel = false; snapTimer?.Stop(); base.OnClosing(e); }
        else { e.Cancel = true; snapTimer?.Stop(); this.Hide(); }
    }
}
