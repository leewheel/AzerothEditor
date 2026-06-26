using System.Windows;
using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class QuestControl : UserControl
{
    private ObservableCollection<QuestTemplate> _quests = new();
    private QuestTemplate? _currentQuest;
    private QuestTemplateLocale? _currentQuestLocale;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 200;
    private bool _isLoading = false;

    public QuestControl()
    {
        InitializeComponent();
        lstQuests.ItemsSource = _quests;
    }

    private async void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        _currentQuest = new QuestTemplate
        {
            ID = 90000,
            QuestType = 0,
            QuestLevel = 1,
            MinLevel = 1,
            QuestSortID = 0,
            QuestInfoID = 0,
            SuggestedGroupNum = 0,
            TimeAllowed = 0,
            AllowableRaces = -1,
            Flags = 0,
            VerifiedBuild = 0
        };
        _currentQuestLocale = new QuestTemplateLocale
        {
            ID = 90000,
            locale = "zhCN",
            Title = string.Empty,
            Details = string.Empty,
            Objectives = string.Empty,
            EndText = string.Empty,
            CompletedText = string.Empty,
            ObjectiveText1 = string.Empty,
            ObjectiveText2 = string.Empty,
            ObjectiveText3 = string.Empty,
            ObjectiveText4 = string.Empty,
            VerifiedBuild = 0
        };
        LoadQuestToUI(_currentQuest, _currentQuestLocale);
    }

    private async void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        _currentPage = 1;
        await LoadQuestsAsync();
    }
    
    private async void BtnLoadMore_Click(object sender, RoutedEventArgs e)
    {
    }
    
    private async void BtnPrevPage_Click(object sender, RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            await LoadQuestsAsync();
        }
    }
    
    private async void BtnNextPage_Click(object sender, RoutedEventArgs e)
    {
        _currentPage++;
        await LoadQuestsAsync();
    }

    private async System.Threading.Tasks.Task LoadQuestsAsync()
    {
        if (_isLoading) return;
        
        try
        {
            _isLoading = true;
            _quests.Clear();
            var searchText = txtSearch.Text.Trim();
            var offset = (_currentPage - 1) * PageSize;
            string query;
            string countQuery;
            
            if (string.IsNullOrEmpty(searchText))
            {
                countQuery = "SELECT COUNT(*) FROM quest_template";
                query = $"SELECT * FROM quest_template LIMIT {PageSize} OFFSET {offset}";
            }
            else
            {
                countQuery = "SELECT COUNT(*) FROM quest_template WHERE ID LIKE @search OR LogTitle LIKE @search";
                query = $"SELECT * FROM quest_template WHERE ID LIKE @search OR LogTitle LIKE @search LIMIT {PageSize} OFFSET {offset}";
            }

            var parameters = string.IsNullOrEmpty(searchText) ? Array.Empty<MySqlParameter>() : new[]
            {
                new MySqlParameter("@search", $"%{searchText}%")
            };

            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, parameters);
            _totalCount = Convert.ToInt32(countResult);
            
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            foreach (DataRow row in dt.Rows)
            {
                var quest = new QuestTemplate
                {
                    ID = GetInt32(row, "ID"),
                    LogTitle = GetString(row, "LogTitle")
                };
                _quests.Add(quest);
            }
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载任务列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async void lstQuests_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstQuests.SelectedItem is QuestTemplate selectedQuest)
        {
            await LoadQuestDetailsAsync(selectedQuest.ID);
        }
    }

    private async System.Threading.Tasks.Task LoadQuestDetailsAsync(int id)
    {
        try
        {
            var query = "SELECT * FROM quest_template WHERE ID = @id";
            var parameters = new[]
            {
                new MySqlParameter("@id", id)
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentQuest = new QuestTemplate
                {
                    ID = GetInt32(row, "ID"),
                    QuestType = GetInt32(row, "QuestType"),
                    QuestLevel = GetInt32(row, "QuestLevel"),
                    MinLevel = GetInt32(row, "MinLevel"),
                    QuestSortID = GetInt32(row, "QuestSortID"),
                    QuestInfoID = GetInt32(row, "QuestInfoID"),
                    SuggestedGroupNum = GetInt32(row, "SuggestedGroupNum"),
                    RequiredFactionId1 = GetInt32(row, "RequiredFactionId1"),
                    RequiredFactionId2 = GetInt32(row, "RequiredFactionId2"),
                    RequiredFactionValue1 = GetInt32(row, "RequiredFactionValue1"),
                    RequiredFactionValue2 = GetInt32(row, "RequiredFactionValue2"),
                    RewardNextQuest = GetInt32(row, "RewardNextQuest"),
                    RewardXPDifficulty = GetInt32(row, "RewardXPDifficulty"),
                    RewardMoney = GetInt32(row, "RewardMoney"),
                    RewardMoneyDifficulty = GetInt32(row, "RewardMoneyDifficulty"),
                    RewardDisplaySpell = GetInt32(row, "RewardDisplaySpell"),
                    RewardSpell = GetInt32(row, "RewardSpell"),
                    RewardHonor = GetInt32(row, "RewardHonor"),
                    RewardKillHonor = GetInt32(row, "RewardKillHonor"),
                    StartItem = GetInt32(row, "StartItem"),
                    Flags = GetInt32(row, "Flags"),
                    RequiredPlayerKills = GetInt32(row, "RequiredPlayerKills"),
                    RewardItem1 = GetInt32(row, "RewardItem1"),
                    RewardAmount1 = GetInt32(row, "RewardAmount1"),
                    RewardItem2 = GetInt32(row, "RewardItem2"),
                    RewardAmount2 = GetInt32(row, "RewardAmount2"),
                    RewardItem3 = GetInt32(row, "RewardItem3"),
                    RewardAmount3 = GetInt32(row, "RewardAmount3"),
                    RewardItem4 = GetInt32(row, "RewardItem4"),
                    RewardAmount4 = GetInt32(row, "RewardAmount4"),
                    ItemDrop1 = GetInt32(row, "ItemDrop1"),
                    ItemDropQuantity1 = GetInt32(row, "ItemDropQuantity1"),
                    ItemDrop2 = GetInt32(row, "ItemDrop2"),
                    ItemDropQuantity2 = GetInt32(row, "ItemDropQuantity2"),
                    ItemDrop3 = GetInt32(row, "ItemDrop3"),
                    ItemDropQuantity3 = GetInt32(row, "ItemDropQuantity3"),
                    ItemDrop4 = GetInt32(row, "ItemDrop4"),
                    ItemDropQuantity4 = GetInt32(row, "ItemDropQuantity4"),
                    RewardChoiceItemID1 = GetInt32(row, "RewardChoiceItemID1"),
                    RewardChoiceItemQuantity1 = GetInt32(row, "RewardChoiceItemQuantity1"),
                    RewardChoiceItemID2 = GetInt32(row, "RewardChoiceItemID2"),
                    RewardChoiceItemQuantity2 = GetInt32(row, "RewardChoiceItemQuantity2"),
                    RewardChoiceItemID3 = GetInt32(row, "RewardChoiceItemID3"),
                    RewardChoiceItemQuantity3 = GetInt32(row, "RewardChoiceItemQuantity3"),
                    RewardChoiceItemID4 = GetInt32(row, "RewardChoiceItemID4"),
                    RewardChoiceItemQuantity4 = GetInt32(row, "RewardChoiceItemQuantity4"),
                    RewardChoiceItemID5 = GetInt32(row, "RewardChoiceItemID5"),
                    RewardChoiceItemQuantity5 = GetInt32(row, "RewardChoiceItemQuantity5"),
                    RewardChoiceItemID6 = GetInt32(row, "RewardChoiceItemID6"),
                    RewardChoiceItemQuantity6 = GetInt32(row, "RewardChoiceItemQuantity6"),
                    POIContinent = GetInt32(row, "POIContinent"),
                    POIx = GetSingle(row, "POIx"),
                    POIy = GetSingle(row, "POIy"),
                    POIPriority = GetInt32(row, "POIPriority"),
                    RewardTitle = GetInt32(row, "RewardTitle"),
                    RewardTalents = GetInt32(row, "RewardTalents"),
                    RewardArenaPoints = GetInt32(row, "RewardArenaPoints"),
                    RewardFactionID1 = GetInt32(row, "RewardFactionID1"),
                    RewardFactionValue1 = GetInt32(row, "RewardFactionValue1"),
                    RewardFactionOverride1 = GetInt32(row, "RewardFactionOverride1"),
                    RewardFactionID2 = GetInt32(row, "RewardFactionID2"),
                    RewardFactionValue2 = GetInt32(row, "RewardFactionValue2"),
                    RewardFactionOverride2 = GetInt32(row, "RewardFactionOverride2"),
                    RewardFactionID3 = GetInt32(row, "RewardFactionID3"),
                    RewardFactionValue3 = GetInt32(row, "RewardFactionValue3"),
                    RewardFactionOverride3 = GetInt32(row, "RewardFactionOverride3"),
                    RewardFactionID4 = GetInt32(row, "RewardFactionID4"),
                    RewardFactionValue4 = GetInt32(row, "RewardFactionValue4"),
                    RewardFactionOverride4 = GetInt32(row, "RewardFactionOverride4"),
                    RewardFactionID5 = GetInt32(row, "RewardFactionID5"),
                    RewardFactionValue5 = GetInt32(row, "RewardFactionValue5"),
                    RewardFactionOverride5 = GetInt32(row, "RewardFactionOverride5"),
                    TimeAllowed = GetInt32(row, "TimeAllowed"),
                    AllowableRaces = GetInt32(row, "AllowableRaces"),
                    LogTitle = GetString(row, "LogTitle"),
                    LogDescription = GetString(row, "LogDescription"),
                    QuestDescription = GetString(row, "QuestDescription"),
                    AreaDescription = GetString(row, "AreaDescription"),
                    QuestCompletionLog = GetString(row, "QuestCompletionLog"),
                    RequiredNpcOrGo1 = GetInt32(row, "RequiredNpcOrGo1"),
                    RequiredNpcOrGo2 = GetInt32(row, "RequiredNpcOrGo2"),
                    RequiredNpcOrGo3 = GetInt32(row, "RequiredNpcOrGo3"),
                    RequiredNpcOrGo4 = GetInt32(row, "RequiredNpcOrGo4"),
                    RequiredNpcOrGoCount1 = GetInt32(row, "RequiredNpcOrGoCount1"),
                    RequiredNpcOrGoCount2 = GetInt32(row, "RequiredNpcOrGoCount2"),
                    RequiredNpcOrGoCount3 = GetInt32(row, "RequiredNpcOrGoCount3"),
                    RequiredNpcOrGoCount4 = GetInt32(row, "RequiredNpcOrGoCount4"),
                    RequiredItemId1 = GetInt32(row, "RequiredItemId1"),
                    RequiredItemId2 = GetInt32(row, "RequiredItemId2"),
                    RequiredItemId3 = GetInt32(row, "RequiredItemId3"),
                    RequiredItemId4 = GetInt32(row, "RequiredItemId4"),
                    RequiredItemId5 = GetInt32(row, "RequiredItemId5"),
                    RequiredItemId6 = GetInt32(row, "RequiredItemId6"),
                    RequiredItemCount1 = GetInt32(row, "RequiredItemCount1"),
                    RequiredItemCount2 = GetInt32(row, "RequiredItemCount2"),
                    RequiredItemCount3 = GetInt32(row, "RequiredItemCount3"),
                    RequiredItemCount4 = GetInt32(row, "RequiredItemCount4"),
                    RequiredItemCount5 = GetInt32(row, "RequiredItemCount5"),
                    RequiredItemCount6 = GetInt32(row, "RequiredItemCount6"),
                    Unknown0 = GetInt32(row, "Unknown0"),
                    ObjectiveText1 = GetString(row, "ObjectiveText1"),
                    ObjectiveText2 = GetString(row, "ObjectiveText2"),
                    ObjectiveText3 = GetString(row, "ObjectiveText3"),
                    ObjectiveText4 = GetString(row, "ObjectiveText4"),
                    VerifiedBuild = GetInt32(row, "VerifiedBuild")
                };
                await LoadQuestLocaleAsync(id);
                LoadQuestToUI(_currentQuest, _currentQuestLocale);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载任务详情失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    
    private int GetInt32(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return Convert.ToInt32(row[columnName]);
        }
        return 0;
    }
    
    private float GetSingle(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return Convert.ToSingle(row[columnName]);
        }
        return 0;
    }
    
    private string GetString(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return row[columnName].ToString() ?? string.Empty;
        }
        return string.Empty;
    }
    
    private async System.Threading.Tasks.Task LoadQuestLocaleAsync(int id)
    {
        try
        {
            var query = "SELECT * FROM quest_template_locale WHERE ID = @id AND locale = @locale";
            var parameters = new[]
            {
                new MySqlParameter("@id", id),
                new MySqlParameter("@locale", "zhCN")
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentQuestLocale = new QuestTemplateLocale
                {
                    ID = GetInt32(row, "ID"),
                    locale = GetString(row, "locale"),
                    Title = GetString(row, "Title"),
                    Details = GetString(row, "Details"),
                    Objectives = GetString(row, "Objectives"),
                    EndText = GetString(row, "EndText"),
                    CompletedText = GetString(row, "CompletedText"),
                    ObjectiveText1 = GetString(row, "ObjectiveText1"),
                    ObjectiveText2 = GetString(row, "ObjectiveText2"),
                    ObjectiveText3 = GetString(row, "ObjectiveText3"),
                    ObjectiveText4 = GetString(row, "ObjectiveText4"),
                    VerifiedBuild = GetInt32(row, "VerifiedBuild")
                };
            }
            else
            {
                _currentQuestLocale = new QuestTemplateLocale
                {
                    ID = id,
                    locale = "zhCN",
                    Title = string.Empty,
                    Details = string.Empty,
                    Objectives = string.Empty,
                    EndText = string.Empty,
                    CompletedText = string.Empty,
                    ObjectiveText1 = string.Empty,
                    ObjectiveText2 = string.Empty,
                    ObjectiveText3 = string.Empty,
                    ObjectiveText4 = string.Empty,
                    VerifiedBuild = 0
                };
            }
        }
        catch
        {
            _currentQuestLocale = new QuestTemplateLocale
            {
                ID = id,
                locale = "zhCN",
                Title = string.Empty,
                Details = string.Empty,
                Objectives = string.Empty,
                EndText = string.Empty,
                CompletedText = string.Empty,
                ObjectiveText1 = string.Empty,
                ObjectiveText2 = string.Empty,
                ObjectiveText3 = string.Empty,
                ObjectiveText4 = string.Empty,
                VerifiedBuild = 0
            };
        }
    }

    private async void LoadQuestToUI(QuestTemplate quest, QuestTemplateLocale? questLocale = null)
    {
        txtId.Text = quest.ID.ToString();
        txtTitle.Text = quest.LogTitle;
        txtTitleLocale.Text = questLocale?.Title ?? string.Empty;
        txtMethod.Text = quest.QuestType.ToString();
        txtLevel.Text = quest.QuestLevel.ToString();
        txtMinLevel.Text = quest.MinLevel.ToString();
        txtQuestSortId.Text = quest.QuestSortID.ToString();
        txtQuestType.Text = quest.QuestInfoID.ToString();
        txtSuggestedPlayers.Text = quest.SuggestedGroupNum.ToString();
        txtLimitTime.Text = quest.TimeAllowed.ToString();
        txtRequiredRaces.Text = quest.AllowableRaces.ToString();
        txtFlags.Text = quest.Flags.ToString();
        txtObjectiveText.Text = quest.LogDescription;
        txtDetails.Text = quest.QuestDescription;
        txtDetailsLocale.Text = questLocale?.Details ?? string.Empty;
        txtEndText.Text = quest.AreaDescription;
        txtEndTextLocale.Text = questLocale?.EndText ?? string.Empty;
        txtOfferRewardText.Text = quest.QuestCompletionLog;
        txtObjectivesLocale.Text = questLocale?.Objectives ?? string.Empty;
        txtCompletedTextLocale.Text = questLocale?.CompletedText ?? string.Empty;
        txtObjectiveText1Locale.Text = questLocale?.ObjectiveText1 ?? string.Empty;
        txtObjectiveText2Locale.Text = questLocale?.ObjectiveText2 ?? string.Empty;
        txtObjectiveText3Locale.Text = questLocale?.ObjectiveText3 ?? string.Empty;
        txtObjectiveText4Locale.Text = questLocale?.ObjectiveText4 ?? string.Empty;
        txtVerifiedBuild.Text = quest.VerifiedBuild.ToString();

        var parentWindow = Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow && mainWindow.QuestPreviewWindow != null && mainWindow.QuestPreviewWindow.IsVisible)
        {
            await mainWindow.QuestPreviewWindow.UpdatePreviewAsync(quest, questLocale);
        }
        
        txtRequiredFactionId1.Text = quest.RequiredFactionId1.ToString();
        txtRequiredFactionId2.Text = quest.RequiredFactionId2.ToString();
        txtRequiredFactionValue1.Text = quest.RequiredFactionValue1.ToString();
        txtRequiredFactionValue2.Text = quest.RequiredFactionValue2.ToString();
        txtRewardNextQuestId.Text = quest.RewardNextQuest.ToString();
        txtRewardXPDifficulty.Text = quest.RewardXPDifficulty.ToString();
        txtRewardMoney.Text = quest.RewardMoney.ToString();
        txtRewardMoneyDifficulty.Text = quest.RewardMoneyDifficulty.ToString();
        txtRewardDisplaySpell.Text = quest.RewardDisplaySpell.ToString();
        txtRewardSpell.Text = quest.RewardSpell.ToString();
        txtRewardHonor.Text = quest.RewardHonor.ToString();
        txtRewardKillHonor.Text = quest.RewardKillHonor.ToString();
        txtStartItem.Text = quest.StartItem.ToString();
        txtRequiredPlayerKills.Text = quest.RequiredPlayerKills.ToString();
        txtRewardItemId1.Text = quest.RewardItem1.ToString();
        txtRewardItemCount1.Text = quest.RewardAmount1.ToString();
        txtRewardItemId2.Text = quest.RewardItem2.ToString();
        txtRewardItemCount2.Text = quest.RewardAmount2.ToString();
        txtRewardItemId3.Text = quest.RewardItem3.ToString();
        txtRewardItemCount3.Text = quest.RewardAmount3.ToString();
        txtRewardItemId4.Text = quest.RewardItem4.ToString();
        txtRewardItemCount4.Text = quest.RewardAmount4.ToString();
        txtRewardChoiceItemId1.Text = quest.RewardChoiceItemID1.ToString();
        txtRewardChoiceItemCount1.Text = quest.RewardChoiceItemQuantity1.ToString();
        txtRewardChoiceItemId2.Text = quest.RewardChoiceItemID2.ToString();
        txtRewardChoiceItemCount2.Text = quest.RewardChoiceItemQuantity2.ToString();
        txtRewardChoiceItemId3.Text = quest.RewardChoiceItemID3.ToString();
        txtRewardChoiceItemCount3.Text = quest.RewardChoiceItemQuantity3.ToString();
        txtRewardChoiceItemId4.Text = quest.RewardChoiceItemID4.ToString();
        txtRewardChoiceItemCount4.Text = quest.RewardChoiceItemQuantity4.ToString();
        txtRewardChoiceItemId5.Text = quest.RewardChoiceItemID5.ToString();
        txtRewardChoiceItemCount5.Text = quest.RewardChoiceItemQuantity5.ToString();
        txtRewardChoiceItemId6.Text = quest.RewardChoiceItemID6.ToString();
        txtRewardChoiceItemCount6.Text = quest.RewardChoiceItemQuantity6.ToString();
        txtPOIContinent.Text = quest.POIContinent.ToString();
        txtPOIx.Text = quest.POIx.ToString();
        txtPOIy.Text = quest.POIy.ToString();
        txtPOIPriority.Text = quest.POIPriority.ToString();
        txtRewardTitleId.Text = quest.RewardTitle.ToString();
        txtRewardTalents.Text = quest.RewardTalents.ToString();
        txtRewardArenaPoints.Text = quest.RewardArenaPoints.ToString();
        txtRewardFactionId1.Text = quest.RewardFactionID1.ToString();
        txtRewardFactionValue1.Text = quest.RewardFactionValue1.ToString();
        txtRewardFactionOverride1.Text = quest.RewardFactionOverride1.ToString();
        txtRewardFactionId2.Text = quest.RewardFactionID2.ToString();
        txtRewardFactionValue2.Text = quest.RewardFactionValue2.ToString();
        txtRewardFactionOverride2.Text = quest.RewardFactionOverride2.ToString();
        txtRewardFactionId3.Text = quest.RewardFactionID3.ToString();
        txtRewardFactionValue3.Text = quest.RewardFactionValue3.ToString();
        txtRewardFactionOverride3.Text = quest.RewardFactionOverride3.ToString();
        txtRewardFactionId4.Text = quest.RewardFactionID4.ToString();
        txtRewardFactionValue4.Text = quest.RewardFactionValue4.ToString();
        txtRewardFactionOverride4.Text = quest.RewardFactionOverride4.ToString();
        txtRewardFactionId5.Text = quest.RewardFactionID5.ToString();
        txtRewardFactionValue5.Text = quest.RewardFactionValue5.ToString();
        txtRewardFactionOverride5.Text = quest.RewardFactionOverride5.ToString();
        txtRequiredNpcOrGo1.Text = quest.RequiredNpcOrGo1.ToString();
        txtRequiredNpcOrGo2.Text = quest.RequiredNpcOrGo2.ToString();
        txtRequiredNpcOrGo3.Text = quest.RequiredNpcOrGo3.ToString();
        txtRequiredNpcOrGo4.Text = quest.RequiredNpcOrGo4.ToString();
        txtRequiredNpcOrGoCount1.Text = quest.RequiredNpcOrGoCount1.ToString();
        txtRequiredNpcOrGoCount2.Text = quest.RequiredNpcOrGoCount2.ToString();
        txtRequiredNpcOrGoCount3.Text = quest.RequiredNpcOrGoCount3.ToString();
        txtRequiredNpcOrGoCount4.Text = quest.RequiredNpcOrGoCount4.ToString();
        txtRequiredItemId1.Text = quest.RequiredItemId1.ToString();
        txtRequiredItemId2.Text = quest.RequiredItemId2.ToString();
        txtRequiredItemId3.Text = quest.RequiredItemId3.ToString();
        txtRequiredItemId4.Text = quest.RequiredItemId4.ToString();
        txtRequiredItemId5.Text = quest.RequiredItemId5.ToString();
        txtRequiredItemId6.Text = quest.RequiredItemId6.ToString();
        txtRequiredItemCount1.Text = quest.RequiredItemCount1.ToString();
        txtRequiredItemCount2.Text = quest.RequiredItemCount2.ToString();
        txtRequiredItemCount3.Text = quest.RequiredItemCount3.ToString();
        txtRequiredItemCount4.Text = quest.RequiredItemCount4.ToString();
        txtRequiredItemCount5.Text = quest.RequiredItemCount5.ToString();
        txtRequiredItemCount6.Text = quest.RequiredItemCount6.ToString();
        txtUnknown0.Text = quest.Unknown0.ToString();
        txtObjectiveText1.Text = quest.ObjectiveText1;
        txtObjectiveText2.Text = quest.ObjectiveText2;
        txtObjectiveText3.Text = quest.ObjectiveText3;
        txtObjectiveText4.Text = quest.ObjectiveText4;
    }

    private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (_currentQuest == null)
        {
            MessageBox.Show("请先选择或新建一个任务", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            SaveQuestFromUI();
            
            var checkQuery = "SELECT ID FROM quest_template WHERE ID = @id";
            var checkParams = new[] { new MySqlParameter("@id", _currentQuest.ID) };
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = @"UPDATE quest_template SET 
                    QuestType = @QuestType,
                    QuestLevel = @QuestLevel,
                    MinLevel = @MinLevel,
                    QuestSortID = @QuestSortID,
                    QuestInfoID = @QuestInfoID,
                    SuggestedGroupNum = @SuggestedGroupNum,
                    RequiredFactionId1 = @RequiredFactionId1,
                    RequiredFactionId2 = @RequiredFactionId2,
                    RequiredFactionValue1 = @RequiredFactionValue1,
                    RequiredFactionValue2 = @RequiredFactionValue2,
                    RewardNextQuest = @RewardNextQuest,
                    RewardXPDifficulty = @RewardXPDifficulty,
                    RewardMoney = @RewardMoney,
                    RewardMoneyDifficulty = @RewardMoneyDifficulty,
                    RewardDisplaySpell = @RewardDisplaySpell,
                    RewardSpell = @RewardSpell,
                    RewardHonor = @RewardHonor,
                    RewardKillHonor = @RewardKillHonor,
                    StartItem = @StartItem,
                    Flags = @Flags,
                    RequiredPlayerKills = @RequiredPlayerKills,
                    RewardItem1 = @RewardItem1,
                    RewardAmount1 = @RewardAmount1,
                    RewardItem2 = @RewardItem2,
                    RewardAmount2 = @RewardAmount2,
                    RewardItem3 = @RewardItem3,
                    RewardAmount3 = @RewardAmount3,
                    RewardItem4 = @RewardItem4,
                    RewardAmount4 = @RewardAmount4,
                    ItemDrop1 = @ItemDrop1,
                    ItemDropQuantity1 = @ItemDropQuantity1,
                    ItemDrop2 = @ItemDrop2,
                    ItemDropQuantity2 = @ItemDropQuantity2,
                    ItemDrop3 = @ItemDrop3,
                    ItemDropQuantity3 = @ItemDropQuantity3,
                    ItemDrop4 = @ItemDrop4,
                    ItemDropQuantity4 = @ItemDropQuantity4,
                    RewardChoiceItemID1 = @RewardChoiceItemID1,
                    RewardChoiceItemQuantity1 = @RewardChoiceItemQuantity1,
                    RewardChoiceItemID2 = @RewardChoiceItemID2,
                    RewardChoiceItemQuantity2 = @RewardChoiceItemQuantity2,
                    RewardChoiceItemID3 = @RewardChoiceItemID3,
                    RewardChoiceItemQuantity3 = @RewardChoiceItemQuantity3,
                    RewardChoiceItemID4 = @RewardChoiceItemID4,
                    RewardChoiceItemQuantity4 = @RewardChoiceItemQuantity4,
                    RewardChoiceItemID5 = @RewardChoiceItemID5,
                    RewardChoiceItemQuantity5 = @RewardChoiceItemQuantity5,
                    RewardChoiceItemID6 = @RewardChoiceItemID6,
                    RewardChoiceItemQuantity6 = @RewardChoiceItemQuantity6,
                    POIContinent = @POIContinent,
                    POIx = @POIx,
                    POIy = @POIy,
                    POIPriority = @POIPriority,
                    RewardTitle = @RewardTitle,
                    RewardTalents = @RewardTalents,
                    RewardArenaPoints = @RewardArenaPoints,
                    RewardFactionID1 = @RewardFactionID1,
                    RewardFactionValue1 = @RewardFactionValue1,
                    RewardFactionOverride1 = @RewardFactionOverride1,
                    RewardFactionID2 = @RewardFactionID2,
                    RewardFactionValue2 = @RewardFactionValue2,
                    RewardFactionOverride2 = @RewardFactionOverride2,
                    RewardFactionID3 = @RewardFactionID3,
                    RewardFactionValue3 = @RewardFactionValue3,
                    RewardFactionOverride3 = @RewardFactionOverride3,
                    RewardFactionID4 = @RewardFactionID4,
                    RewardFactionValue4 = @RewardFactionValue4,
                    RewardFactionOverride4 = @RewardFactionOverride4,
                    RewardFactionID5 = @RewardFactionID5,
                    RewardFactionValue5 = @RewardFactionValue5,
                    RewardFactionOverride5 = @RewardFactionOverride5,
                    TimeAllowed = @TimeAllowed,
                    AllowableRaces = @AllowableRaces,
                    LogTitle = @LogTitle,
                    LogDescription = @LogDescription,
                    QuestDescription = @QuestDescription,
                    AreaDescription = @AreaDescription,
                    QuestCompletionLog = @QuestCompletionLog,
                    RequiredNpcOrGo1 = @RequiredNpcOrGo1,
                    RequiredNpcOrGo2 = @RequiredNpcOrGo2,
                    RequiredNpcOrGo3 = @RequiredNpcOrGo3,
                    RequiredNpcOrGo4 = @RequiredNpcOrGo4,
                    RequiredNpcOrGoCount1 = @RequiredNpcOrGoCount1,
                    RequiredNpcOrGoCount2 = @RequiredNpcOrGoCount2,
                    RequiredNpcOrGoCount3 = @RequiredNpcOrGoCount3,
                    RequiredNpcOrGoCount4 = @RequiredNpcOrGoCount4,
                    RequiredItemId1 = @RequiredItemId1,
                    RequiredItemId2 = @RequiredItemId2,
                    RequiredItemId3 = @RequiredItemId3,
                    RequiredItemId4 = @RequiredItemId4,
                    RequiredItemId5 = @RequiredItemId5,
                    RequiredItemId6 = @RequiredItemId6,
                    RequiredItemCount1 = @RequiredItemCount1,
                    RequiredItemCount2 = @RequiredItemCount2,
                    RequiredItemCount3 = @RequiredItemCount3,
                    RequiredItemCount4 = @RequiredItemCount4,
                    RequiredItemCount5 = @RequiredItemCount5,
                    RequiredItemCount6 = @RequiredItemCount6,
                    Unknown0 = @Unknown0,
                    ObjectiveText1 = @ObjectiveText1,
                    ObjectiveText2 = @ObjectiveText2,
                    ObjectiveText3 = @ObjectiveText3,
                    ObjectiveText4 = @ObjectiveText4,
                    VerifiedBuild = @VerifiedBuild
                    WHERE ID = @id";
            }
            else
            {
                query = @"INSERT INTO quest_template (
                    ID, QuestType, QuestLevel, MinLevel, QuestSortID, QuestInfoID, SuggestedGroupNum,
                    RequiredFactionId1, RequiredFactionId2, RequiredFactionValue1, RequiredFactionValue2,
                    RewardNextQuest, RewardXPDifficulty, RewardMoney, RewardMoneyDifficulty, RewardDisplaySpell,
                    RewardSpell, RewardHonor, RewardKillHonor, StartItem, Flags, RequiredPlayerKills,
                    RewardItem1, RewardAmount1, RewardItem2, RewardAmount2, RewardItem3, RewardAmount3,
                    RewardItem4, RewardAmount4, ItemDrop1, ItemDropQuantity1, ItemDrop2, ItemDropQuantity2,
                    ItemDrop3, ItemDropQuantity3, ItemDrop4, ItemDropQuantity4, RewardChoiceItemID1,
                    RewardChoiceItemQuantity1, RewardChoiceItemID2, RewardChoiceItemQuantity2, RewardChoiceItemID3,
                    RewardChoiceItemQuantity3, RewardChoiceItemID4, RewardChoiceItemQuantity4, RewardChoiceItemID5,
                    RewardChoiceItemQuantity5, RewardChoiceItemID6, RewardChoiceItemQuantity6, POIContinent,
                    POIx, POIy, POIPriority, RewardTitle, RewardTalents, RewardArenaPoints,
                    RewardFactionID1, RewardFactionValue1, RewardFactionOverride1, RewardFactionID2,
                    RewardFactionValue2, RewardFactionOverride2, RewardFactionID3, RewardFactionValue3,
                    RewardFactionOverride3, RewardFactionID4, RewardFactionValue4, RewardFactionOverride4,
                    RewardFactionID5, RewardFactionValue5, RewardFactionOverride5, TimeAllowed,
                    AllowableRaces, LogTitle, LogDescription, QuestDescription, AreaDescription,
                    QuestCompletionLog, RequiredNpcOrGo1, RequiredNpcOrGo2, RequiredNpcOrGo3,
                    RequiredNpcOrGo4, RequiredNpcOrGoCount1, RequiredNpcOrGoCount2,
                    RequiredNpcOrGoCount3, RequiredNpcOrGoCount4, RequiredItemId1, RequiredItemId2,
                    RequiredItemId3, RequiredItemId4, RequiredItemId5, RequiredItemId6,
                    RequiredItemCount1, RequiredItemCount2, RequiredItemCount3, RequiredItemCount4,
                    RequiredItemCount5, RequiredItemCount6, Unknown0, ObjectiveText1,
                    ObjectiveText2, ObjectiveText3, ObjectiveText4, VerifiedBuild
                ) VALUES (
                    @id, @QuestType, @QuestLevel, @MinLevel, @QuestSortID, @QuestInfoID, @SuggestedGroupNum,
                    @RequiredFactionId1, @RequiredFactionId2, @RequiredFactionValue1, @RequiredFactionValue2,
                    @RewardNextQuest, @RewardXPDifficulty, @RewardMoney, @RewardMoneyDifficulty, @RewardDisplaySpell,
                    @RewardSpell, @RewardHonor, @RewardKillHonor, @StartItem, @Flags, @RequiredPlayerKills,
                    @RewardItem1, @RewardAmount1, @RewardItem2, @RewardAmount2, @RewardItem3, @RewardAmount3,
                    @RewardItem4, @RewardAmount4, @ItemDrop1, @ItemDropQuantity1, @ItemDrop2, @ItemDropQuantity2,
                    @ItemDrop3, @ItemDropQuantity3, @ItemDrop4, @ItemDropQuantity4, @RewardChoiceItemID1,
                    @RewardChoiceItemQuantity1, @RewardChoiceItemID2, @RewardChoiceItemQuantity2, @RewardChoiceItemID3,
                    @RewardChoiceItemQuantity3, @RewardChoiceItemID4, @RewardChoiceItemQuantity4, @RewardChoiceItemID5,
                    @RewardChoiceItemQuantity5, @RewardChoiceItemID6, @RewardChoiceItemQuantity6, @POIContinent,
                    @POIx, @POIy, @POIPriority, @RewardTitle, @RewardTalents, @RewardArenaPoints,
                    @RewardFactionID1, @RewardFactionValue1, @RewardFactionOverride1, @RewardFactionID2,
                    @RewardFactionValue2, @RewardFactionOverride2, @RewardFactionID3, @RewardFactionValue3,
                    @RewardFactionOverride3, @RewardFactionID4, @RewardFactionValue4, @RewardFactionOverride4,
                    @RewardFactionID5, @RewardFactionValue5, @RewardFactionOverride5, @TimeAllowed,
                    @AllowableRaces, @LogTitle, @LogDescription, @QuestDescription, @AreaDescription,
                    @QuestCompletionLog, @RequiredNpcOrGo1, @RequiredNpcOrGo2, @RequiredNpcOrGo3,
                    @RequiredNpcOrGo4, @RequiredNpcOrGoCount1, @RequiredNpcOrGoCount2,
                    @RequiredNpcOrGoCount3, @RequiredNpcOrGoCount4, @RequiredItemId1, @RequiredItemId2,
                    @RequiredItemId3, @RequiredItemId4, @RequiredItemId5, @RequiredItemId6,
                    @RequiredItemCount1, @RequiredItemCount2, @RequiredItemCount3, @RequiredItemCount4,
                    @RequiredItemCount5, @RequiredItemCount6, @Unknown0, @ObjectiveText1,
                    @ObjectiveText2, @ObjectiveText3, @ObjectiveText4, @VerifiedBuild
                )";
            }

            var parameters = new[]
            {
                new MySqlParameter("@id", _currentQuest.ID),
                new MySqlParameter("@QuestType", _currentQuest.QuestType),
                new MySqlParameter("@QuestLevel", _currentQuest.QuestLevel),
                new MySqlParameter("@MinLevel", _currentQuest.MinLevel),
                new MySqlParameter("@QuestSortID", _currentQuest.QuestSortID),
                new MySqlParameter("@QuestInfoID", _currentQuest.QuestInfoID),
                new MySqlParameter("@SuggestedGroupNum", _currentQuest.SuggestedGroupNum),
                new MySqlParameter("@RequiredFactionId1", _currentQuest.RequiredFactionId1),
                new MySqlParameter("@RequiredFactionId2", _currentQuest.RequiredFactionId2),
                new MySqlParameter("@RequiredFactionValue1", _currentQuest.RequiredFactionValue1),
                new MySqlParameter("@RequiredFactionValue2", _currentQuest.RequiredFactionValue2),
                new MySqlParameter("@RewardNextQuest", _currentQuest.RewardNextQuest),
                new MySqlParameter("@RewardXPDifficulty", _currentQuest.RewardXPDifficulty),
                new MySqlParameter("@RewardMoney", _currentQuest.RewardMoney),
                new MySqlParameter("@RewardMoneyDifficulty", _currentQuest.RewardMoneyDifficulty),
                new MySqlParameter("@RewardDisplaySpell", _currentQuest.RewardDisplaySpell),
                new MySqlParameter("@RewardSpell", _currentQuest.RewardSpell),
                new MySqlParameter("@RewardHonor", _currentQuest.RewardHonor),
                new MySqlParameter("@RewardKillHonor", _currentQuest.RewardKillHonor),
                new MySqlParameter("@StartItem", _currentQuest.StartItem),
                new MySqlParameter("@Flags", _currentQuest.Flags),
                new MySqlParameter("@RequiredPlayerKills", _currentQuest.RequiredPlayerKills),
                new MySqlParameter("@RewardItem1", _currentQuest.RewardItem1),
                new MySqlParameter("@RewardAmount1", _currentQuest.RewardAmount1),
                new MySqlParameter("@RewardItem2", _currentQuest.RewardItem2),
                new MySqlParameter("@RewardAmount2", _currentQuest.RewardAmount2),
                new MySqlParameter("@RewardItem3", _currentQuest.RewardItem3),
                new MySqlParameter("@RewardAmount3", _currentQuest.RewardAmount3),
                new MySqlParameter("@RewardItem4", _currentQuest.RewardItem4),
                new MySqlParameter("@RewardAmount4", _currentQuest.RewardAmount4),
                new MySqlParameter("@ItemDrop1", _currentQuest.ItemDrop1),
                new MySqlParameter("@ItemDropQuantity1", _currentQuest.ItemDropQuantity1),
                new MySqlParameter("@ItemDrop2", _currentQuest.ItemDrop2),
                new MySqlParameter("@ItemDropQuantity2", _currentQuest.ItemDropQuantity2),
                new MySqlParameter("@ItemDrop3", _currentQuest.ItemDrop3),
                new MySqlParameter("@ItemDropQuantity3", _currentQuest.ItemDropQuantity3),
                new MySqlParameter("@ItemDrop4", _currentQuest.ItemDrop4),
                new MySqlParameter("@ItemDropQuantity4", _currentQuest.ItemDropQuantity4),
                new MySqlParameter("@RewardChoiceItemID1", _currentQuest.RewardChoiceItemID1),
                new MySqlParameter("@RewardChoiceItemQuantity1", _currentQuest.RewardChoiceItemQuantity1),
                new MySqlParameter("@RewardChoiceItemID2", _currentQuest.RewardChoiceItemID2),
                new MySqlParameter("@RewardChoiceItemQuantity2", _currentQuest.RewardChoiceItemQuantity2),
                new MySqlParameter("@RewardChoiceItemID3", _currentQuest.RewardChoiceItemID3),
                new MySqlParameter("@RewardChoiceItemQuantity3", _currentQuest.RewardChoiceItemQuantity3),
                new MySqlParameter("@RewardChoiceItemID4", _currentQuest.RewardChoiceItemID4),
                new MySqlParameter("@RewardChoiceItemQuantity4", _currentQuest.RewardChoiceItemQuantity4),
                new MySqlParameter("@RewardChoiceItemID5", _currentQuest.RewardChoiceItemID5),
                new MySqlParameter("@RewardChoiceItemQuantity5", _currentQuest.RewardChoiceItemQuantity5),
                new MySqlParameter("@RewardChoiceItemID6", _currentQuest.RewardChoiceItemID6),
                new MySqlParameter("@RewardChoiceItemQuantity6", _currentQuest.RewardChoiceItemQuantity6),
                new MySqlParameter("@POIContinent", _currentQuest.POIContinent),
                new MySqlParameter("@POIx", _currentQuest.POIx),
                new MySqlParameter("@POIy", _currentQuest.POIy),
                new MySqlParameter("@POIPriority", _currentQuest.POIPriority),
                new MySqlParameter("@RewardTitle", _currentQuest.RewardTitle),
                new MySqlParameter("@RewardTalents", _currentQuest.RewardTalents),
                new MySqlParameter("@RewardArenaPoints", _currentQuest.RewardArenaPoints),
                new MySqlParameter("@RewardFactionID1", _currentQuest.RewardFactionID1),
                new MySqlParameter("@RewardFactionValue1", _currentQuest.RewardFactionValue1),
                new MySqlParameter("@RewardFactionOverride1", _currentQuest.RewardFactionOverride1),
                new MySqlParameter("@RewardFactionID2", _currentQuest.RewardFactionID2),
                new MySqlParameter("@RewardFactionValue2", _currentQuest.RewardFactionValue2),
                new MySqlParameter("@RewardFactionOverride2", _currentQuest.RewardFactionOverride2),
                new MySqlParameter("@RewardFactionID3", _currentQuest.RewardFactionID3),
                new MySqlParameter("@RewardFactionValue3", _currentQuest.RewardFactionValue3),
                new MySqlParameter("@RewardFactionOverride3", _currentQuest.RewardFactionOverride3),
                new MySqlParameter("@RewardFactionID4", _currentQuest.RewardFactionID4),
                new MySqlParameter("@RewardFactionValue4", _currentQuest.RewardFactionValue4),
                new MySqlParameter("@RewardFactionOverride4", _currentQuest.RewardFactionOverride4),
                new MySqlParameter("@RewardFactionID5", _currentQuest.RewardFactionID5),
                new MySqlParameter("@RewardFactionValue5", _currentQuest.RewardFactionValue5),
                new MySqlParameter("@RewardFactionOverride5", _currentQuest.RewardFactionOverride5),
                new MySqlParameter("@TimeAllowed", _currentQuest.TimeAllowed),
                new MySqlParameter("@AllowableRaces", _currentQuest.AllowableRaces),
                new MySqlParameter("@LogTitle", _currentQuest.LogTitle),
                new MySqlParameter("@LogDescription", _currentQuest.LogDescription),
                new MySqlParameter("@QuestDescription", _currentQuest.QuestDescription),
                new MySqlParameter("@AreaDescription", _currentQuest.AreaDescription),
                new MySqlParameter("@QuestCompletionLog", _currentQuest.QuestCompletionLog),
                new MySqlParameter("@RequiredNpcOrGo1", _currentQuest.RequiredNpcOrGo1),
                new MySqlParameter("@RequiredNpcOrGo2", _currentQuest.RequiredNpcOrGo2),
                new MySqlParameter("@RequiredNpcOrGo3", _currentQuest.RequiredNpcOrGo3),
                new MySqlParameter("@RequiredNpcOrGo4", _currentQuest.RequiredNpcOrGo4),
                new MySqlParameter("@RequiredNpcOrGoCount1", _currentQuest.RequiredNpcOrGoCount1),
                new MySqlParameter("@RequiredNpcOrGoCount2", _currentQuest.RequiredNpcOrGoCount2),
                new MySqlParameter("@RequiredNpcOrGoCount3", _currentQuest.RequiredNpcOrGoCount3),
                new MySqlParameter("@RequiredNpcOrGoCount4", _currentQuest.RequiredNpcOrGoCount4),
                new MySqlParameter("@RequiredItemId1", _currentQuest.RequiredItemId1),
                new MySqlParameter("@RequiredItemId2", _currentQuest.RequiredItemId2),
                new MySqlParameter("@RequiredItemId3", _currentQuest.RequiredItemId3),
                new MySqlParameter("@RequiredItemId4", _currentQuest.RequiredItemId4),
                new MySqlParameter("@RequiredItemId5", _currentQuest.RequiredItemId5),
                new MySqlParameter("@RequiredItemId6", _currentQuest.RequiredItemId6),
                new MySqlParameter("@RequiredItemCount1", _currentQuest.RequiredItemCount1),
                new MySqlParameter("@RequiredItemCount2", _currentQuest.RequiredItemCount2),
                new MySqlParameter("@RequiredItemCount3", _currentQuest.RequiredItemCount3),
                new MySqlParameter("@RequiredItemCount4", _currentQuest.RequiredItemCount4),
                new MySqlParameter("@RequiredItemCount5", _currentQuest.RequiredItemCount5),
                new MySqlParameter("@RequiredItemCount6", _currentQuest.RequiredItemCount6),
                new MySqlParameter("@Unknown0", _currentQuest.Unknown0),
                new MySqlParameter("@ObjectiveText1", _currentQuest.ObjectiveText1),
                new MySqlParameter("@ObjectiveText2", _currentQuest.ObjectiveText2),
                new MySqlParameter("@ObjectiveText3", _currentQuest.ObjectiveText3),
                new MySqlParameter("@ObjectiveText4", _currentQuest.ObjectiveText4),
                new MySqlParameter("@VerifiedBuild", _currentQuest.VerifiedBuild)
            };

            await DatabaseService.ExecuteNonQueryAsync(query, parameters);
            
            if (_currentQuestLocale != null)
            {
                await SaveQuestLocaleAsync();
            }
            
            MessageBox.Show("保存成功！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async System.Threading.Tasks.Task SaveQuestLocaleAsync()
    {
        if (_currentQuestLocale == null) return;

        var checkQuery = "SELECT ID FROM quest_template_locale WHERE ID = @id AND locale = @locale";
        var checkParams = new[]
        {
            new MySqlParameter("@id", _currentQuestLocale.ID),
            new MySqlParameter("@locale", "zhCN")
        };
        var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

        string query;
        if (checkDt.Rows.Count > 0)
        {
            query = @"UPDATE quest_template_locale SET 
                Title = @Title,
                Details = @Details,
                Objectives = @Objectives,
                EndText = @EndText,
                CompletedText = @CompletedText,
                ObjectiveText1 = @ObjectiveText1,
                ObjectiveText2 = @ObjectiveText2,
                ObjectiveText3 = @ObjectiveText3,
                ObjectiveText4 = @ObjectiveText4,
                VerifiedBuild = @VerifiedBuild
                WHERE ID = @id AND locale = @locale";
        }
        else
        {
            query = @"INSERT INTO quest_template_locale (
                ID, locale, Title, Details, Objectives, EndText, 
                CompletedText, ObjectiveText1, ObjectiveText2, ObjectiveText3, ObjectiveText4, VerifiedBuild
            ) VALUES (
                @id, @locale, @Title, @Details, @Objectives, @EndText, 
                @CompletedText, @ObjectiveText1, @ObjectiveText2, @ObjectiveText3, @ObjectiveText4, @VerifiedBuild
            )";
        }

        var parameters = new[]
        {
            new MySqlParameter("@id", _currentQuestLocale.ID),
            new MySqlParameter("@locale", "zhCN"),
            new MySqlParameter("@Title", _currentQuestLocale.Title),
            new MySqlParameter("@Details", _currentQuestLocale.Details),
            new MySqlParameter("@Objectives", _currentQuestLocale.Objectives),
            new MySqlParameter("@EndText", _currentQuestLocale.EndText),
            new MySqlParameter("@CompletedText", _currentQuestLocale.CompletedText),
            new MySqlParameter("@ObjectiveText1", _currentQuestLocale.ObjectiveText1),
            new MySqlParameter("@ObjectiveText2", _currentQuestLocale.ObjectiveText2),
            new MySqlParameter("@ObjectiveText3", _currentQuestLocale.ObjectiveText3),
            new MySqlParameter("@ObjectiveText4", _currentQuestLocale.ObjectiveText4),
            new MySqlParameter("@VerifiedBuild", _currentQuestLocale.VerifiedBuild)
        };

        await DatabaseService.ExecuteNonQueryAsync(query, parameters);
    }

    private void SaveQuestFromUI()
    {
        if (_currentQuest == null) return;

        _currentQuest.ID = int.TryParse(txtId.Text, out var id) ? id : 0;
        _currentQuest.LogTitle = txtTitle.Text;
        _currentQuest.LogDescription = txtObjectiveText.Text;
        _currentQuest.QuestDescription = txtDetails.Text;
        _currentQuest.AreaDescription = txtEndText.Text;
        _currentQuest.QuestCompletionLog = txtOfferRewardText.Text;
        _currentQuest.QuestType = int.TryParse(txtMethod.Text, out var questType) ? questType : 0;
        _currentQuest.QuestLevel = int.TryParse(txtLevel.Text, out var questLevel) ? questLevel : 1;
        _currentQuest.MinLevel = int.TryParse(txtMinLevel.Text, out var minLevel) ? minLevel : 1;
        _currentQuest.QuestSortID = int.TryParse(txtQuestSortId.Text, out var questSortId) ? questSortId : 0;
        _currentQuest.QuestInfoID = int.TryParse(txtQuestType.Text, out var questInfoId) ? questInfoId : 0;
        _currentQuest.SuggestedGroupNum = int.TryParse(txtSuggestedPlayers.Text, out var suggestedPlayers) ? suggestedPlayers : 0;
        _currentQuest.TimeAllowed = int.TryParse(txtLimitTime.Text, out var limitTime) ? limitTime : 0;
        _currentQuest.AllowableRaces = int.TryParse(txtRequiredRaces.Text, out var requiredRaces) ? requiredRaces : -1;
        _currentQuest.Flags = int.TryParse(txtFlags.Text, out var flags) ? flags : 0;
        _currentQuest.VerifiedBuild = int.TryParse(txtVerifiedBuild.Text, out var verifiedBuild) ? verifiedBuild : 0;
        
        _currentQuest.RequiredFactionId1 = int.TryParse(txtRequiredFactionId1.Text, out var requiredFactionId1) ? requiredFactionId1 : 0;
        _currentQuest.RequiredFactionId2 = int.TryParse(txtRequiredFactionId2.Text, out var requiredFactionId2) ? requiredFactionId2 : 0;
        _currentQuest.RequiredFactionValue1 = int.TryParse(txtRequiredFactionValue1.Text, out var requiredFactionValue1) ? requiredFactionValue1 : 0;
        _currentQuest.RequiredFactionValue2 = int.TryParse(txtRequiredFactionValue2.Text, out var requiredFactionValue2) ? requiredFactionValue2 : 0;
        _currentQuest.RewardNextQuest = int.TryParse(txtRewardNextQuestId.Text, out var rewardNextQuest) ? rewardNextQuest : 0;
        _currentQuest.RewardXPDifficulty = int.TryParse(txtRewardXPDifficulty.Text, out var rewardXPDifficulty) ? rewardXPDifficulty : 0;
        _currentQuest.RewardMoney = int.TryParse(txtRewardMoney.Text, out var rewardMoney) ? rewardMoney : 0;
        _currentQuest.RewardMoneyDifficulty = int.TryParse(txtRewardMoneyDifficulty.Text, out var rewardMoneyDifficulty) ? rewardMoneyDifficulty : 0;
        _currentQuest.RewardDisplaySpell = int.TryParse(txtRewardDisplaySpell.Text, out var rewardDisplaySpell) ? rewardDisplaySpell : 0;
        _currentQuest.RewardSpell = int.TryParse(txtRewardSpell.Text, out var rewardSpell) ? rewardSpell : 0;
        _currentQuest.RewardHonor = int.TryParse(txtRewardHonor.Text, out var rewardHonor) ? rewardHonor : 0;
        _currentQuest.RewardKillHonor = int.TryParse(txtRewardKillHonor.Text, out var rewardKillHonor) ? rewardKillHonor : 0;
        _currentQuest.StartItem = int.TryParse(txtStartItem.Text, out var startItem) ? startItem : 0;
        _currentQuest.RequiredPlayerKills = int.TryParse(txtRequiredPlayerKills.Text, out var requiredPlayerKills) ? requiredPlayerKills : 0;
        _currentQuest.RewardItem1 = int.TryParse(txtRewardItemId1.Text, out var rewardItem1) ? rewardItem1 : 0;
        _currentQuest.RewardAmount1 = int.TryParse(txtRewardItemCount1.Text, out var rewardAmount1) ? rewardAmount1 : 0;
        _currentQuest.RewardItem2 = int.TryParse(txtRewardItemId2.Text, out var rewardItem2) ? rewardItem2 : 0;
        _currentQuest.RewardAmount2 = int.TryParse(txtRewardItemCount2.Text, out var rewardAmount2) ? rewardAmount2 : 0;
        _currentQuest.RewardItem3 = int.TryParse(txtRewardItemId3.Text, out var rewardItem3) ? rewardItem3 : 0;
        _currentQuest.RewardAmount3 = int.TryParse(txtRewardItemCount3.Text, out var rewardAmount3) ? rewardAmount3 : 0;
        _currentQuest.RewardItem4 = int.TryParse(txtRewardItemId4.Text, out var rewardItem4) ? rewardItem4 : 0;
        _currentQuest.RewardAmount4 = int.TryParse(txtRewardItemCount4.Text, out var rewardAmount4) ? rewardAmount4 : 0;
        _currentQuest.RewardChoiceItemID1 = int.TryParse(txtRewardChoiceItemId1.Text, out var rewardChoiceItemID1) ? rewardChoiceItemID1 : 0;
        _currentQuest.RewardChoiceItemQuantity1 = int.TryParse(txtRewardChoiceItemCount1.Text, out var rewardChoiceItemQuantity1) ? rewardChoiceItemQuantity1 : 0;
        _currentQuest.RewardChoiceItemID2 = int.TryParse(txtRewardChoiceItemId2.Text, out var rewardChoiceItemID2) ? rewardChoiceItemID2 : 0;
        _currentQuest.RewardChoiceItemQuantity2 = int.TryParse(txtRewardChoiceItemCount2.Text, out var rewardChoiceItemQuantity2) ? rewardChoiceItemQuantity2 : 0;
        _currentQuest.RewardChoiceItemID3 = int.TryParse(txtRewardChoiceItemId3.Text, out var rewardChoiceItemID3) ? rewardChoiceItemID3 : 0;
        _currentQuest.RewardChoiceItemQuantity3 = int.TryParse(txtRewardChoiceItemCount3.Text, out var rewardChoiceItemQuantity3) ? rewardChoiceItemQuantity3 : 0;
        _currentQuest.RewardChoiceItemID4 = int.TryParse(txtRewardChoiceItemId4.Text, out var rewardChoiceItemID4) ? rewardChoiceItemID4 : 0;
        _currentQuest.RewardChoiceItemQuantity4 = int.TryParse(txtRewardChoiceItemCount4.Text, out var rewardChoiceItemQuantity4) ? rewardChoiceItemQuantity4 : 0;
        _currentQuest.RewardChoiceItemID5 = int.TryParse(txtRewardChoiceItemId5.Text, out var rewardChoiceItemID5) ? rewardChoiceItemID5 : 0;
        _currentQuest.RewardChoiceItemQuantity5 = int.TryParse(txtRewardChoiceItemCount5.Text, out var rewardChoiceItemQuantity5) ? rewardChoiceItemQuantity5 : 0;
        _currentQuest.RewardChoiceItemID6 = int.TryParse(txtRewardChoiceItemId6.Text, out var rewardChoiceItemID6) ? rewardChoiceItemID6 : 0;
        _currentQuest.RewardChoiceItemQuantity6 = int.TryParse(txtRewardChoiceItemCount6.Text, out var rewardChoiceItemQuantity6) ? rewardChoiceItemQuantity6 : 0;
        _currentQuest.POIContinent = int.TryParse(txtPOIContinent.Text, out var POIContinent) ? POIContinent : 0;
        _currentQuest.POIx = float.TryParse(txtPOIx.Text, out var POIx) ? POIx : 0;
        _currentQuest.POIy = float.TryParse(txtPOIy.Text, out var POIy) ? POIy : 0;
        _currentQuest.POIPriority = int.TryParse(txtPOIPriority.Text, out var POIPriority) ? POIPriority : 0;
        _currentQuest.RewardTitle = int.TryParse(txtRewardTitleId.Text, out var rewardTitle) ? rewardTitle : 0;
        _currentQuest.RewardTalents = int.TryParse(txtRewardTalents.Text, out var rewardTalents) ? rewardTalents : 0;
        _currentQuest.RewardArenaPoints = int.TryParse(txtRewardArenaPoints.Text, out var rewardArenaPoints) ? rewardArenaPoints : 0;
        _currentQuest.RewardFactionID1 = int.TryParse(txtRewardFactionId1.Text, out var rewardFactionID1) ? rewardFactionID1 : 0;
        _currentQuest.RewardFactionValue1 = int.TryParse(txtRewardFactionValue1.Text, out var rewardFactionValue1) ? rewardFactionValue1 : 0;
        _currentQuest.RewardFactionOverride1 = int.TryParse(txtRewardFactionOverride1.Text, out var rewardFactionOverride1) ? rewardFactionOverride1 : 0;
        _currentQuest.RewardFactionID2 = int.TryParse(txtRewardFactionId2.Text, out var rewardFactionID2) ? rewardFactionID2 : 0;
        _currentQuest.RewardFactionValue2 = int.TryParse(txtRewardFactionValue2.Text, out var rewardFactionValue2) ? rewardFactionValue2 : 0;
        _currentQuest.RewardFactionOverride2 = int.TryParse(txtRewardFactionOverride2.Text, out var rewardFactionOverride2) ? rewardFactionOverride2 : 0;
        _currentQuest.RewardFactionID3 = int.TryParse(txtRewardFactionId3.Text, out var rewardFactionID3) ? rewardFactionID3 : 0;
        _currentQuest.RewardFactionValue3 = int.TryParse(txtRewardFactionValue3.Text, out var rewardFactionValue3) ? rewardFactionValue3 : 0;
        _currentQuest.RewardFactionOverride3 = int.TryParse(txtRewardFactionOverride3.Text, out var rewardFactionOverride3) ? rewardFactionOverride3 : 0;
        _currentQuest.RewardFactionID4 = int.TryParse(txtRewardFactionId4.Text, out var rewardFactionID4) ? rewardFactionID4 : 0;
        _currentQuest.RewardFactionValue4 = int.TryParse(txtRewardFactionValue4.Text, out var rewardFactionValue4) ? rewardFactionValue4 : 0;
        _currentQuest.RewardFactionOverride4 = int.TryParse(txtRewardFactionOverride4.Text, out var rewardFactionOverride4) ? rewardFactionOverride4 : 0;
        _currentQuest.RewardFactionID5 = int.TryParse(txtRewardFactionId5.Text, out var rewardFactionID5) ? rewardFactionID5 : 0;
        _currentQuest.RewardFactionValue5 = int.TryParse(txtRewardFactionValue5.Text, out var rewardFactionValue5) ? rewardFactionValue5 : 0;
        _currentQuest.RewardFactionOverride5 = int.TryParse(txtRewardFactionOverride5.Text, out var rewardFactionOverride5) ? rewardFactionOverride5 : 0;
        _currentQuest.RequiredNpcOrGo1 = int.TryParse(txtRequiredNpcOrGo1.Text, out var requiredNpcOrGo1) ? requiredNpcOrGo1 : 0;
        _currentQuest.RequiredNpcOrGo2 = int.TryParse(txtRequiredNpcOrGo2.Text, out var requiredNpcOrGo2) ? requiredNpcOrGo2 : 0;
        _currentQuest.RequiredNpcOrGo3 = int.TryParse(txtRequiredNpcOrGo3.Text, out var requiredNpcOrGo3) ? requiredNpcOrGo3 : 0;
        _currentQuest.RequiredNpcOrGo4 = int.TryParse(txtRequiredNpcOrGo4.Text, out var requiredNpcOrGo4) ? requiredNpcOrGo4 : 0;
        _currentQuest.RequiredNpcOrGoCount1 = int.TryParse(txtRequiredNpcOrGoCount1.Text, out var requiredNpcOrGoCount1) ? requiredNpcOrGoCount1 : 0;
        _currentQuest.RequiredNpcOrGoCount2 = int.TryParse(txtRequiredNpcOrGoCount2.Text, out var requiredNpcOrGoCount2) ? requiredNpcOrGoCount2 : 0;
        _currentQuest.RequiredNpcOrGoCount3 = int.TryParse(txtRequiredNpcOrGoCount3.Text, out var requiredNpcOrGoCount3) ? requiredNpcOrGoCount3 : 0;
        _currentQuest.RequiredNpcOrGoCount4 = int.TryParse(txtRequiredNpcOrGoCount4.Text, out var requiredNpcOrGoCount4) ? requiredNpcOrGoCount4 : 0;
        _currentQuest.RequiredItemId1 = int.TryParse(txtRequiredItemId1.Text, out var requiredItemId1) ? requiredItemId1 : 0;
        _currentQuest.RequiredItemId2 = int.TryParse(txtRequiredItemId2.Text, out var requiredItemId2) ? requiredItemId2 : 0;
        _currentQuest.RequiredItemId3 = int.TryParse(txtRequiredItemId3.Text, out var requiredItemId3) ? requiredItemId3 : 0;
        _currentQuest.RequiredItemId4 = int.TryParse(txtRequiredItemId4.Text, out var requiredItemId4) ? requiredItemId4 : 0;
        _currentQuest.RequiredItemId5 = int.TryParse(txtRequiredItemId5.Text, out var requiredItemId5) ? requiredItemId5 : 0;
        _currentQuest.RequiredItemId6 = int.TryParse(txtRequiredItemId6.Text, out var requiredItemId6) ? requiredItemId6 : 0;
        _currentQuest.RequiredItemCount1 = int.TryParse(txtRequiredItemCount1.Text, out var requiredItemCount1) ? requiredItemCount1 : 0;
        _currentQuest.RequiredItemCount2 = int.TryParse(txtRequiredItemCount2.Text, out var requiredItemCount2) ? requiredItemCount2 : 0;
        _currentQuest.RequiredItemCount3 = int.TryParse(txtRequiredItemCount3.Text, out var requiredItemCount3) ? requiredItemCount3 : 0;
        _currentQuest.RequiredItemCount4 = int.TryParse(txtRequiredItemCount4.Text, out var requiredItemCount4) ? requiredItemCount4 : 0;
        _currentQuest.RequiredItemCount5 = int.TryParse(txtRequiredItemCount5.Text, out var requiredItemCount5) ? requiredItemCount5 : 0;
        _currentQuest.RequiredItemCount6 = int.TryParse(txtRequiredItemCount6.Text, out var requiredItemCount6) ? requiredItemCount6 : 0;
        _currentQuest.Unknown0 = int.TryParse(txtUnknown0.Text, out var unknown0) ? unknown0 : 0;
        _currentQuest.ObjectiveText1 = txtObjectiveText1.Text;
        _currentQuest.ObjectiveText2 = txtObjectiveText2.Text;
        _currentQuest.ObjectiveText3 = txtObjectiveText3.Text;
        _currentQuest.ObjectiveText4 = txtObjectiveText4.Text;

        if (_currentQuestLocale != null)
        {
            _currentQuestLocale.ID = _currentQuest.ID;
            _currentQuestLocale.Title = txtTitleLocale.Text;
            _currentQuestLocale.Details = txtDetailsLocale.Text;
            _currentQuestLocale.Objectives = txtObjectivesLocale.Text;
            _currentQuestLocale.EndText = txtEndTextLocale.Text;
            _currentQuestLocale.CompletedText = txtCompletedTextLocale.Text;
            _currentQuestLocale.ObjectiveText1 = txtObjectiveText1Locale.Text;
            _currentQuestLocale.ObjectiveText2 = txtObjectiveText2Locale.Text;
            _currentQuestLocale.ObjectiveText3 = txtObjectiveText3Locale.Text;
            _currentQuestLocale.ObjectiveText4 = txtObjectiveText4Locale.Text;
        }
    }

    private void BtnGenerateSql_Click(object sender, RoutedEventArgs e)
    {
        if (_currentQuest == null)
        {
            MessageBox.Show("请先选择或新建一个任务", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        SaveQuestFromUI();
        
        var sql = $@"-- 任务模板 SQL
UPDATE quest_template SET 
    LogTitle = '{_currentQuest.LogTitle.Replace("'", "''")}',
    QuestLevel = {_currentQuest.QuestLevel}
WHERE ID = {_currentQuest.ID};

";
        var parentWindow = Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow)
        {
            mainWindow.MainContent.Content = new SqlEditorControl(sql);
        }
    }

    private async void BtnTogglePreview_Click(object sender, RoutedEventArgs e)
    {
        var parentWindow = Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow && mainWindow.QuestPreviewWindow != null)
        {
            if (mainWindow.QuestPreviewWindow.IsVisible)
            {
                mainWindow.QuestPreviewWindow.Hide();
            }
            else
            {
                mainWindow.QuestPreviewWindow.ShowAtMainWindow();
                if (_currentQuest != null)
                {
                    await mainWindow.QuestPreviewWindow.UpdatePreviewAsync(_currentQuest, _currentQuestLocale);
                }
            }
        }
    }

    private void BtnGreeting_Click(object sender, RoutedEventArgs e)
    {
        var window = new QuestGreetingWindow
        {
            Owner = Window.GetWindow(this)
        };
        window.ShowDialog();
    }

    private void BtnSelectRaces_Click(object sender, RoutedEventArgs e)
    {
        int currentValue = int.TryParse(txtRequiredRaces.Text, out var value) ? value : -1;
        var window = new FlagsSelectorWindow("选择种族", FlagsConstants.AllowableRaces, currentValue);
        window.Owner = Window.GetWindow(this);
        
        if (window.ShowDialog() == true)
        {
            txtRequiredRaces.Text = window.Result.ToString();
        }
    }
}