using System;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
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
    private static readonly object cacheLock = new();
    private static readonly Dictionary<int, string> npcNameCache = new();
    private static readonly Dictionary<int, string> goNameCache = new();

    public QuestPreviewWindow()
    {
        InitializeComponent();

        snapTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(50)
        };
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
        {
            CheckAndSnapToMainWindow();
        }
    }

    private void SnapTimer_Tick(object? sender, EventArgs e)
    {
        if (!isDragging && mainWindow != null && this.IsVisible)
        {
            CheckAndSnapToMainWindow();
        }
    }

    private void CheckAndSnapToMainWindow()
    {
        if (mainWindow == null) return;

        double snapDistance = 30;
        double mainWindowRight = mainWindow.Left + mainWindow.Width;
        double mainWindowLeft = mainWindow.Left;
        double mainWindowTop = mainWindow.Top;
        double mainWindowBottom = mainWindow.Top + mainWindow.Height;

        bool shouldSnapRight = Math.Abs(this.Left - mainWindowRight - 5) < snapDistance;
        bool shouldSnapLeft = Math.Abs(this.Left + this.Width - mainWindowLeft + 5) < snapDistance;
        bool isAlignedVertically = Math.Abs(this.Top - mainWindowTop) < snapDistance;

        if ((shouldSnapRight || shouldSnapLeft) && isAlignedVertically)
        {
            if (shouldSnapRight)
            {
                this.Left = mainWindowRight + 5;
            }
            else if (shouldSnapLeft)
            {
                this.Left = mainWindowLeft - this.Width - 5;
            }
            this.Top = mainWindowTop;
            this.Height = mainWindow.Height;
        }
    }

    public async System.Threading.Tasks.Task UpdatePreviewAsync(QuestTemplate quest, QuestTemplateLocale? questLocale = null)
    {
        txtPreviewTitle.Text = !string.IsNullOrEmpty(questLocale?.Title) ? questLocale.Title : quest.LogTitle;
        txtPreviewLevel.Text = $"等级: {quest.QuestLevel}";
        txtPreviewMinLevel.Text = $"最小等级: {quest.MinLevel}";

        var side = GetSideFromRaces(quest.AllowableRaces);
        txtPreviewSide.Text = !string.IsNullOrEmpty(side) ? $"阵营: {side}" : "";

        if (quest.RewardMoney > 0)
        {
            int gold = quest.RewardMoney / 10000;
            int silver = (quest.RewardMoney % 10000) / 100;
            int copper = quest.RewardMoney % 100;
            txtPreviewRewardMoney.Text = $"奖励: {gold}金 {silver}银 {copper}铜";
        }
        else
        {
            txtPreviewRewardMoney.Text = "";
        }

        txtPreviewCurrentQuest.Text = $"[{quest.ID}] {(!string.IsNullOrEmpty(questLocale?.Title) ? questLocale.Title : quest.LogTitle)}";

        await LoadNpcStartersAsync(quest.ID);
        await LoadNpcEndersAsync(quest.ID);
        await LoadGoStartersAsync(quest.ID);
        await LoadGoEndersAsync(quest.ID);
        await LoadSeriesQuestsAsync(quest.ID, quest);

        txtPreviewObjectives.Text = !string.IsNullOrEmpty(questLocale?.Objectives) ? questLocale.Objectives : quest.LogDescription;

        txtPreviewDescription.Text = !string.IsNullOrEmpty(questLocale?.Details) ? questLocale.Details : quest.QuestDescription;

        var rewards = new StringBuilder();
        if (quest.RewardItem1 > 0)
            rewards.AppendLine($"物品1: {quest.RewardItem1} x{quest.RewardAmount1}");
        if (quest.RewardItem2 > 0)
            rewards.AppendLine($"物品2: {quest.RewardItem2} x{quest.RewardAmount2}");
        if (quest.RewardItem3 > 0)
            rewards.AppendLine($"物品3: {quest.RewardItem3} x{quest.RewardAmount3}");
        if (quest.RewardItem4 > 0)
            rewards.AppendLine($"物品4: {quest.RewardItem4} x{quest.RewardAmount4}");
        if (quest.RewardSpell > 0)
            rewards.AppendLine($"法术: {quest.RewardSpell}");
        if (quest.RewardTalents > 0)
            rewards.AppendLine($"天赋: {quest.RewardTalents}");
        if (quest.RewardHonor > 0)
            rewards.AppendLine($"荣誉: {quest.RewardHonor}");
        if (quest.RewardArenaPoints > 0)
            rewards.AppendLine($"竞技场点数: {quest.RewardArenaPoints}");
        txtPreviewRewards.Text = rewards.ToString();
    }

    private string GetSideFromRaces(int allowableRaces)
    {
        const int RACE_MASK_HUMAN = 1 << 0;
        const int RACE_MASK_DWARF = 1 << 1;
        const int RACE_MASK_NIGHT_ELF = 1 << 2;
        const int RACE_MASK_GNOME = 1 << 3;
        const int RACE_MASK_DRAENEI = 1 << 11;
        const int RACE_MASK_ORC = 1 << 4;
        const int RACE_MASK_UNDEAD = 1 << 5;
        const int RACE_MASK_TAUREN = 1 << 6;
        const int RACE_MASK_TROLL = 1 << 7;
        const int RACE_MASK_BLOOD_ELF = 1 << 10;

        int allianceMask = RACE_MASK_HUMAN | RACE_MASK_DWARF | RACE_MASK_NIGHT_ELF | RACE_MASK_GNOME | RACE_MASK_DRAENEI;
        int hordeMask = RACE_MASK_ORC | RACE_MASK_UNDEAD | RACE_MASK_TAUREN | RACE_MASK_TROLL | RACE_MASK_BLOOD_ELF;

        bool hasAlliance = (allowableRaces & allianceMask) != 0;
        bool hasHorde = (allowableRaces & hordeMask) != 0;

        if (hasAlliance && !hasHorde) return "联盟";
        if (hasHorde && !hasAlliance) return "部落";
        if (hasAlliance && hasHorde) return "双方";
        return "";
    }

    private async System.Threading.Tasks.Task LoadNpcStartersAsync(int questId)
    {
        try
        {
            var query = "SELECT id FROM creature_queststarter WHERE quest = @questId";
            var parameters = new[] { new MySqlParameter("@questId", questId) };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetNpcNameAsync(id);
                sb.AppendLine($"[{id}] {name}");
            }
            txtPreviewNpcStarters.Text = sb.ToString();
        }
        catch
        {
            txtPreviewNpcStarters.Text = "";
        }
    }

    private async System.Threading.Tasks.Task LoadNpcEndersAsync(int questId)
    {
        try
        {
            var query = "SELECT id FROM creature_questender WHERE quest = @questId";
            var parameters = new[] { new MySqlParameter("@questId", questId) };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetNpcNameAsync(id);
                sb.AppendLine($"[{id}] {name}");
            }
            txtPreviewNpcEnders.Text = sb.ToString();
        }
        catch
        {
            txtPreviewNpcEnders.Text = "";
        }
    }

    private async System.Threading.Tasks.Task LoadGoStartersAsync(int questId)
    {
        try
        {
            var query = "SELECT id FROM gameobject_queststarter WHERE quest = @questId";
            var parameters = new[] { new MySqlParameter("@questId", questId) };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetGoNameAsync(id);
                sb.AppendLine($"[{id}] {name}");
            }
            txtPreviewGoStarters.Text = sb.ToString();
        }
        catch
        {
            txtPreviewGoStarters.Text = "";
        }
    }

    private async System.Threading.Tasks.Task LoadGoEndersAsync(int questId)
    {
        try
        {
            var query = "SELECT id FROM gameobject_questender WHERE quest = @questId";
            var parameters = new[] { new MySqlParameter("@questId", questId) };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            var sb = new StringBuilder();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToInt32(row["id"]);
                var name = await GetGoNameAsync(id);
                sb.AppendLine($"[{id}] {name}");
            }
            txtPreviewGoEnders.Text = sb.ToString();
        }
        catch
        {
            txtPreviewGoEnders.Text = "";
        }
    }

    private async System.Threading.Tasks.Task<string> GetNpcNameAsync(int npcId)
    {
        lock (cacheLock)
        {
            if (npcNameCache.TryGetValue(npcId, out var name))
            {
                return name;
            }
        }

        try
        {
            var query = "SELECT Name FROM creature_template WHERE Entry = @id";
            var parameters = new[] { new MySqlParameter("@id", npcId) };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock)
                {
                    npcNameCache[npcId] = name;
                }
                return name;
            }
        }
        catch
        {
        }

        return "未知";
    }

    private async System.Threading.Tasks.Task<string> GetGoNameAsync(int goId)
    {
        lock (cacheLock)
        {
            if (goNameCache.TryGetValue(goId, out var name))
            {
                return name;
            }
        }

        try
        {
            var query = "SELECT Name FROM gameobject_template WHERE Entry = @id";
            var parameters = new[] { new MySqlParameter("@id", goId) };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var name = Convert.ToString(dt.Rows[0]["Name"]) ?? "";
                lock (cacheLock)
                {
                    goNameCache[goId] = name;
                }
                return name;
            }
        }
        catch
        {
        }

        return "未知";
    }

    private async System.Threading.Tasks.Task LoadSeriesQuestsAsync(int currentQuestId, QuestTemplate quest)
    {
        try
        {
            var prevQuests = new StringBuilder();
            var nextQuests = new StringBuilder();

            var prevQuery = "SELECT ID, LogTitle FROM quest_template WHERE RewardNextQuest = @id";
            var prevParams = new[] { new MySqlParameter("@id", currentQuestId) };
            var prevDt = await DatabaseService.ExecuteQueryAsync(prevQuery, prevParams);

            foreach (System.Data.DataRow row in prevDt.Rows)
            {
                var id = Convert.ToInt32(row["ID"]);
                var logTitle = Convert.ToString(row["LogTitle"]);
                prevQuests.AppendLine($"[{id}] {logTitle}");
            }

            if (quest.RewardNextQuest > 0 && quest.RewardNextQuest != currentQuestId)
            {
                var nextQuery = "SELECT ID, LogTitle FROM quest_template WHERE ID = @id";
                var nextParams = new[] { new MySqlParameter("@id", quest.RewardNextQuest) };
                var nextDt = await DatabaseService.ExecuteQueryAsync(nextQuery, nextParams);

                foreach (System.Data.DataRow row in nextDt.Rows)
                {
                    var id = Convert.ToInt32(row["ID"]);
                    var logTitle = Convert.ToString(row["LogTitle"]);
                    nextQuests.AppendLine($"[{id}] {logTitle}");
                }
            }

            txtPreviewPrevQuests.Text = prevQuests.ToString();
            txtPreviewNextQuests.Text = nextQuests.ToString();
        }
        catch
        {
            txtPreviewPrevQuests.Text = "";
            txtPreviewNextQuests.Text = "";
        }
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
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            isDragging = true;
            this.DragMove();
            isDragging = false;
        }
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            isDragging = true;
            this.DragMove();
            isDragging = false;
        }
    }

    private void Window_LocationChanged(object sender, EventArgs e)
    {
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (isForceClosing)
        {
            e.Cancel = false;
            snapTimer?.Stop();
            base.OnClosing(e);
        }
        else
        {
            e.Cancel = true;
            snapTimer?.Stop();
            this.Hide();
        }
    }
}
