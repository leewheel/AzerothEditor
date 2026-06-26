using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class SmartAiControl : UserControl
{
    private ObservableCollection<SmartScripts> _smartAis = new();
    private SmartScripts? _currentSmartAi;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";

    private static readonly Dictionary<int, string> EventNames = new()
    {
        { 0, "更新" }, { 1, "接敌" }, { 2, "脱战" }, { 3, "死亡" }, { 4, "复活" },
        { 5, "击杀单位" }, { 6, "出生" }, { 7, "重置" }, { 8, "到达路径点" },
        { 9, "玩家选择" }, { 10, "接受表情" }, { 11, "接受伤害" }, { 12, "接受治疗" },
        { 13, "接受法术" }, { 14, "生命值百分比" }, { 15, "法力值百分比" },
        { 16, "接受召唤" }, { 17, "召唤结束" }, { 19, "召唤伤害" }, { 20, "召唤死亡" },
        { 21, "召唤击杀" }, { 22, "召唤脱战" }, { 23, "召唤接敌" }, { 24, "召唤路径点" },
        { 25, "召唤重置" }, { 26, "召唤复活" }, { 27, "召唤出生" }, { 54, "到达家门" },
        { 58, "接受召唤接受召唤" }, { 59, "接受召唤接受召唤接敌" }, { 60, "接受召唤接受召唤路径点" },
        { 61, "接受召唤接受召唤重置" }, { 62, "接受召唤接受召唤复活" }, { 63, "接受召唤接受召唤出生" },
        { 64, "接受召唤接受召唤接受表情" }, { 65, "接受召唤接受召唤接受伤害" }, { 66, "接受召唤接受召唤接受治疗" },
        { 67, "接受召唤接受召唤接受法术" }, { 68, "接受召唤接受召唤生命值百分比" }, { 69, "接受召唤接受召唤法力值百分比" },
        { 70, "接受召唤接受召唤接受召唤" }, { 71, "接受召唤接受召唤接受召唤结束" }, { 72, "接受召唤接受召唤接受召唤更新" },
        { 73, "接受召唤接受召唤接受召唤伤害" }, { 74, "接受召唤接受召唤接受召唤死亡" }, { 75, "接受召唤接受召唤接受召唤击杀" },
        { 76, "接受召唤接受召唤接受召唤脱战" }, { 77, "接受召唤接受召唤接受召唤接敌" }, { 78, "接受召唤接受召唤接受召唤路径点" },
        { 79, "接受召唤接受召唤接受召唤重置" }, { 80, "接受召唤接受召唤接受召唤复活" }, { 81, "接受召唤接受召唤接受召唤出生" },
        { 100, "到达家门" }, { 101, "调用脚本" }, { 102, "调用随机脚本" }
    };

    private static readonly Dictionary<int, string> ActionNames = new()
    {
        { 0, "无" }, { 1, "说话" }, { 2, "设置阵营" }, { 3, "施放法术" }, { 4, "播放声音" },
        { 5, "播放表情" }, { 6, "死亡" }, { 7, "设置事件相位" }, { 8, "召唤生物" }, { 9, "自杀" },
        { 10, "设置装备" }, { 11, "移动到目标" }, { 12, "召唤游戏对象" }, { 13, "创建定时事件" },
        { 14, "移除定时事件" }, { 15, "进入战斗" }, { 16, "设置单位标志" }, { 17, "设置运行" },
        { 18, "设置飞行" }, { 19, "设置游泳" }, { 20, "传送" }, { 21, "设置主动攻击" },
        { 22, "设置生命值" }, { 23, "设置法力值" }, { 24, "逃跑" }, { 25, "随机移动" },
        { 26, "停止移动" }, { 27, "设置视觉范围" }, { 28, "设置跟随" }, { 29, "设置数据" },
        { 30, "移动到位置" }, { 31, "设置反应状态" }, { 32, "开始路径" }, { 33, "暂停路径" },
        { 34, "停止路径" }, { 35, "设置不可攻击" }, { 36, "设置可攻击" }, { 37, "设置免疫" },
        { 38, "设置可见性" }, { 39, "召唤生物群" }, { 40, "设置装备模板" }, { 41, "设置站立状态" },
        { 42, "设置NPC标志" }, { 43, "设置AI模板" }, { 44, "发送事件" }, { 45, "设置伤害" },
        { 46, "设置生命值百分比" }, { 47, "设置法力值百分比" }, { 48, "设置速度" },
        { 49, "添加威胁" }, { 50, "添加物品" }, { 51, "移除物品" }, { 52, "安装AI模板" },
        { 53, "设置控制" }, { 54, "播放电影" }, { 55, "设置动态标志" }, { 56, "设置视野" },
        { 57, "设置坐骑" }, { 58, "移除坐骑" }, { 59, "设置模型" }, { 60, "设置缩放" },
        { 61, "设置显示ID" }, { 62, "设置怒气" }, { 63, "设置护甲" }, { 64, "设置等级" },
        { 65, "设置飞行高度" }, { 66, "设置天气" }, { 67, "设置复活时间" }, { 68, "设置视野范围" },
        { 69, "设置法术列表" }, { 70, "设置法术免疫" }, { 71, "设置武器模式" }, { 72, "设置名称" },
        { 73, "设置最大生命值" }, { 74, "设置最大法力值" }, { 75, "设置最大怒气值" },
        { 76, "设置法术学校免疫" }, { 77, "设置玩家可攻击" }, { 78, "设置无移动" },
        { 79, "设置可移动" }, { 80, "设置区域触发" }, { 81, "设置区域触发状态" },
        { 82, "设置区域触发范围" }, { 83, "设置区域触发目标" }, { 84, "设置区域触发条件" },
        { 85, "设置区域触发动作" }, { 86, "设置区域触发删除" }, { 87, "设置区域触发暂停" },
        { 88, "设置区域触发恢复" }, { 89, "设置区域触发重置" }, { 90, "设置区域触发停止" },
        { 91, "设置区域触发开始" }, { 92, "设置区域触发更新" }, { 93, "设置区域触发完成" },
        { 94, "设置区域触发失败" }, { 95, "设置区域触发成功" }, { 96, "设置区域触发取消" },
        { 97, "设置区域触发结束" }, { 98, "设置区域触发初始化" }, { 99, "设置区域触发清理" },
        { 100, "调用组事件" }, { 101, "调用脚本" }, { 102, "调用随机脚本" }, { 103, "调用组随机脚本" },
        { 104, "调用组脚本" }, { 105, "调用组随机" }, { 106, "调用组顺序" }, { 107, "调用组循环" },
        { 108, "调用组重置" }, { 109, "调用组停止" }, { 110, "调用组暂停" }, { 111, "调用组恢复" },
        { 112, "调用组跳过" }, { 113, "调用组重复" }, { 114, "调用组完成" }, { 115, "调用组失败" },
        { 116, "调用组成功" }, { 117, "调用组取消" }, { 118, "调用组结束" }, { 119, "调用组初始化" },
        { 120, "调用组清理" }
    };

    public SmartAiControl()
    {
        InitializeComponent();
        lstSmartAis.ItemsSource = _smartAis;
    }

    private async void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentSmartAi = new SmartScripts
        {
            EntryOrGuid = 0,
            SourceType = 0,
            Id = 0,
            Link = 0,
            EventType = 0,
            EventPhaseMask = 0,
            EventChance = 100,
            EventFlags = 0,
            EventParam1 = 0,
            EventParam2 = 0,
            EventParam3 = 0,
            EventParam4 = 0,
            ActionType = 0,
            ActionParam1 = 0,
            ActionParam2 = 0,
            ActionParam3 = 0,
            ActionParam4 = 0,
            ActionParam5 = 0,
            ActionParam6 = 0,
            TargetType = 0,
            TargetParam1 = 0,
            TargetParam2 = 0,
            TargetParam3 = 0,
            TargetX = 0,
            TargetY = 0,
            TargetZ = 0,
            TargetO = 0,
            Comment = string.Empty
        };
        LoadSmartAiToUI(_currentSmartAi);
    }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage = 1;
        _lastSearchText = txtSearch.Text.Trim();
        _smartAis.Clear();
        await LoadSmartAisAsync();
    }

    private async void BtnPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            _smartAis.Clear();
            await LoadSmartAisAsync();
        }
    }

    private async void BtnNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var totalPages = (_totalCount + PageSize - 1) / PageSize;
        if (_currentPage < totalPages)
        {
            _currentPage++;
            _smartAis.Clear();
            await LoadSmartAisAsync();
        }
    }

    private async System.Threading.Tasks.Task LoadSmartAisAsync()
    {
        try
        {
            var searchText = _lastSearchText;
            
            var countQuery = string.IsNullOrEmpty(searchText)
                ? "SELECT COUNT(*) FROM smart_scripts"
                : "SELECT COUNT(*) FROM smart_scripts WHERE entryorguid LIKE @search OR comment LIKE @search";
            var countParams = string.IsNullOrEmpty(searchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@search", $"%{searchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            string query;

            if (string.IsNullOrEmpty(searchText))
            {
                query = $@"SELECT s.entryorguid, s.source_type, s.id, s.event_type, s.action_type, s.comment,
                    CASE WHEN s.source_type = 0 AND s.entryorguid > 0 THEN 
                        COALESCE((SELECT Name FROM creature_template_locale WHERE Entry = s.entryorguid AND locale = '{LOCALE}'), 
                                 (SELECT Name FROM creature_template WHERE Entry = s.entryorguid))
                    WHEN s.source_type = 1 AND s.entryorguid > 0 THEN
                        COALESCE((SELECT Name FROM gameobject_template_locale WHERE Entry = s.entryorguid AND locale = '{LOCALE}'),
                                 (SELECT Name FROM gameobject_template WHERE Entry = s.entryorguid))
                    ELSE '' END as display_name
                    FROM smart_scripts s
                    ORDER BY s.entryorguid, s.source_type, s.id
                    LIMIT {PageSize} OFFSET {offset}";
            }
            else
            {
                query = $@"SELECT s.entryorguid, s.source_type, s.id, s.event_type, s.action_type, s.comment,
                    CASE WHEN s.source_type = 0 AND s.entryorguid > 0 THEN 
                        COALESCE((SELECT Name FROM creature_template_locale WHERE Entry = s.entryorguid AND locale = '{LOCALE}'), 
                                 (SELECT Name FROM creature_template WHERE Entry = s.entryorguid))
                    WHEN s.source_type = 1 AND s.entryorguid > 0 THEN
                        COALESCE((SELECT Name FROM gameobject_template_locale WHERE Entry = s.entryorguid AND locale = '{LOCALE}'),
                                 (SELECT Name FROM gameobject_template WHERE Entry = s.entryorguid))
                    ELSE '' END as display_name
                    FROM smart_scripts s
                    WHERE s.entryorguid LIKE @search OR s.comment LIKE @search
                    ORDER BY s.entryorguid, s.source_type, s.id
                    LIMIT {PageSize} OFFSET {offset}";
            }

            var parameters = string.IsNullOrEmpty(searchText) ? Array.Empty<MySqlParameter>() : new[]
            {
                new MySqlParameter("@search", $"%{searchText}%")
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                var smartAi = new SmartScripts
                {
                    EntryOrGuid = Convert.ToInt32(row["entryorguid"]),
                    SourceType = Convert.ToInt32(row["source_type"]),
                    Id = Convert.ToInt32(row["id"]),
                    EventType = GetInt32(row, "event_type"),
                    ActionType = GetInt32(row, "action_type"),
                    Comment = row["comment"].ToString() ?? string.Empty,
                    DisplayName = row["display_name"].ToString() ?? string.Empty
                };

                smartAi.EventName = EventNames.TryGetValue(smartAi.EventType, out var en) ? en : $"事件{smartAi.EventType}";
                smartAi.ActionName = ActionNames.TryGetValue(smartAi.ActionType, out var an) ? an : $"动作{smartAi.ActionType}";

                if (string.IsNullOrEmpty(smartAi.DisplayName))
                {
                    smartAi.DisplayName = smartAi.EntryOrGuid < 0 ? $"GUID {-smartAi.EntryOrGuid}" : $"Entry {smartAi.EntryOrGuid}";
                }

                _smartAis.Add(smartAi);
            }

            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载SmartAI列表失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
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

    private async void lstSmartAis_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstSmartAis.SelectedItem is SmartScripts selectedSmartAi)
        {
            await LoadSmartAiDetailsAsync(selectedSmartAi.EntryOrGuid, selectedSmartAi.SourceType, selectedSmartAi.Id);
        }
    }

    private async System.Threading.Tasks.Task LoadSmartAiDetailsAsync(int entryOrGuid, int sourceType, int id)
    {
        try
        {
            var query = "SELECT * FROM smart_scripts WHERE entryorguid = @entryorguid AND source_type = @source_type AND id = @id";
            var parameters = new[]
            {
                new MySqlParameter("@entryorguid", entryOrGuid),
                new MySqlParameter("@source_type", sourceType),
                new MySqlParameter("@id", id)
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentSmartAi = new SmartScripts
                {
                    EntryOrGuid = GetInt32(row, "entryorguid"),
                    SourceType = GetInt32(row, "source_type"),
                    Id = GetInt32(row, "id"),
                    Link = GetInt32(row, "link"),
                    EventType = GetInt32(row, "event_type"),
                    EventPhaseMask = GetInt32(row, "event_phase_mask"),
                    EventChance = GetInt32(row, "event_chance"),
                    EventFlags = GetInt32(row, "event_flags"),
                    EventParam1 = GetInt32(row, "event_param1"),
                    EventParam2 = GetInt32(row, "event_param2"),
                    EventParam3 = GetInt32(row, "event_param3"),
                    EventParam4 = GetInt32(row, "event_param4"),
                    EventParam5 = GetInt32(row, "event_param5"),
                    EventParam6 = GetInt32(row, "event_param6"),
                    ActionType = GetInt32(row, "action_type"),
                    ActionParam1 = GetInt32(row, "action_param1"),
                    ActionParam2 = GetInt32(row, "action_param2"),
                    ActionParam3 = GetInt32(row, "action_param3"),
                    ActionParam4 = GetInt32(row, "action_param4"),
                    ActionParam5 = GetInt32(row, "action_param5"),
                    ActionParam6 = GetInt32(row, "action_param6"),
                    TargetType = GetInt32(row, "target_type"),
                    TargetParam1 = GetInt32(row, "target_param1"),
                    TargetParam2 = GetInt32(row, "target_param2"),
                    TargetParam3 = GetInt32(row, "target_param3"),
                    TargetParam4 = GetInt32(row, "target_param4"),
                    TargetX = GetSingle(row, "target_x"),
                    TargetY = GetSingle(row, "target_y"),
                    TargetZ = GetSingle(row, "target_z"),
                    TargetO = GetSingle(row, "target_o"),
                    Comment = GetString(row, "comment")
                };
                LoadSmartAiToUI(_currentSmartAi);
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载SmartAI详情失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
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

    private void LoadSmartAiToUI(SmartScripts smartAi)
    {
        txtEntryOrGuid.Text = smartAi.EntryOrGuid.ToString();
        txtSourceType.Text = smartAi.SourceType.ToString();
        txtId.Text = smartAi.Id.ToString();
        txtLink.Text = smartAi.Link.ToString();
        txtComment.Text = smartAi.Comment;

        txtEventType.Text = smartAi.EventType.ToString();
        txtEventPhaseMask.Text = smartAi.EventPhaseMask.ToString();
        txtEventChance.Text = smartAi.EventChance.ToString();
        txtEventFlags.Text = smartAi.EventFlags.ToString();
        txtEventParam1.Text = smartAi.EventParam1.ToString();
        txtEventParam2.Text = smartAi.EventParam2.ToString();
        txtEventParam3.Text = smartAi.EventParam3.ToString();
        txtEventParam4.Text = smartAi.EventParam4.ToString();

        txtActionType.Text = smartAi.ActionType.ToString();
        txtActionParam1.Text = smartAi.ActionParam1.ToString();
        txtActionParam2.Text = smartAi.ActionParam2.ToString();
        txtActionParam3.Text = smartAi.ActionParam3.ToString();
        txtActionParam4.Text = smartAi.ActionParam4.ToString();
        txtActionParam5.Text = smartAi.ActionParam5.ToString();
        txtActionParam6.Text = smartAi.ActionParam6.ToString();

        txtTargetType.Text = smartAi.TargetType.ToString();
        txtTargetParam1.Text = smartAi.TargetParam1.ToString();
        txtTargetParam2.Text = smartAi.TargetParam2.ToString();
        txtTargetParam3.Text = smartAi.TargetParam3.ToString();
        txtTargetX.Text = smartAi.TargetX.ToString();
        txtTargetY.Text = smartAi.TargetY.ToString();
        txtTargetZ.Text = smartAi.TargetZ.ToString();
        txtTargetO.Text = smartAi.TargetO.ToString();

        UpdatePreviewWindowAsync(smartAi);
    }

    private async void UpdatePreviewWindowAsync(SmartScripts smartAi)
    {
        var parentWindow = System.Windows.Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow && mainWindow.SmartAiPreviewWindow != null && mainWindow.SmartAiPreviewWindow.IsVisible)
        {
            await mainWindow.SmartAiPreviewWindow.UpdatePreviewAsync(smartAi);
        }
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentSmartAi == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个SmartAI", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        try
        {
            SaveSmartAiFromUI();

            var checkQuery = "SELECT entryorguid FROM smart_scripts WHERE entryorguid = @entryorguid AND source_type = @source_type AND id = @id";
            var checkParams = new[]
            {
                new MySqlParameter("@entryorguid", _currentSmartAi.EntryOrGuid),
                new MySqlParameter("@source_type", _currentSmartAi.SourceType),
                new MySqlParameter("@id", _currentSmartAi.Id)
            };
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = @"UPDATE smart_scripts SET 
                    link = @link,
                    event_type = @event_type,
                    event_phase_mask = @event_phase_mask,
                    event_chance = @event_chance,
                    event_flags = @event_flags,
                    event_param1 = @event_param1,
                    event_param2 = @event_param2,
                    event_param3 = @event_param3,
                    event_param4 = @event_param4,
                    event_param5 = @event_param5,
                    event_param6 = @event_param6,
                    action_type = @action_type,
                    action_param1 = @action_param1,
                    action_param2 = @action_param2,
                    action_param3 = @action_param3,
                    action_param4 = @action_param4,
                    action_param5 = @action_param5,
                    action_param6 = @action_param6,
                    target_type = @target_type,
                    target_param1 = @target_param1,
                    target_param2 = @target_param2,
                    target_param3 = @target_param3,
                    target_param4 = @target_param4,
                    target_x = @target_x,
                    target_y = @target_y,
                    target_z = @target_z,
                    target_o = @target_o,
                    comment = @comment
                    WHERE entryorguid = @entryorguid AND source_type = @source_type AND id = @id";
            }
            else
            {
                query = @"INSERT INTO smart_scripts (entryorguid, source_type, id, link, event_type, event_phase_mask, event_chance, event_flags, event_param1, event_param2, event_param3, event_param4, event_param5, event_param6, action_type, action_param1, action_param2, action_param3, action_param4, action_param5, action_param6, target_type, target_param1, target_param2, target_param3, target_param4, target_x, target_y, target_z, target_o, comment) 
                    VALUES (@entryorguid, @source_type, @id, @link, @event_type, @event_phase_mask, @event_chance, @event_flags, @event_param1, @event_param2, @event_param3, @event_param4, @event_param5, @event_param6, @action_type, @action_param1, @action_param2, @action_param3, @action_param4, @action_param5, @action_param6, @target_type, @target_param1, @target_param2, @target_param3, @target_param4, @target_x, @target_y, @target_z, @target_o, @comment)";
            }

            var parameters = new[]
            {
                new MySqlParameter("@entryorguid", _currentSmartAi.EntryOrGuid),
                new MySqlParameter("@source_type", _currentSmartAi.SourceType),
                new MySqlParameter("@id", _currentSmartAi.Id),
                new MySqlParameter("@link", _currentSmartAi.Link),
                new MySqlParameter("@event_type", _currentSmartAi.EventType),
                new MySqlParameter("@event_phase_mask", _currentSmartAi.EventPhaseMask),
                new MySqlParameter("@event_chance", _currentSmartAi.EventChance),
                new MySqlParameter("@event_flags", _currentSmartAi.EventFlags),
                new MySqlParameter("@event_param1", _currentSmartAi.EventParam1),
                new MySqlParameter("@event_param2", _currentSmartAi.EventParam2),
                new MySqlParameter("@event_param3", _currentSmartAi.EventParam3),
                new MySqlParameter("@event_param4", _currentSmartAi.EventParam4),
                new MySqlParameter("@event_param5", _currentSmartAi.EventParam5),
                new MySqlParameter("@event_param6", _currentSmartAi.EventParam6),
                new MySqlParameter("@action_type", _currentSmartAi.ActionType),
                new MySqlParameter("@action_param1", _currentSmartAi.ActionParam1),
                new MySqlParameter("@action_param2", _currentSmartAi.ActionParam2),
                new MySqlParameter("@action_param3", _currentSmartAi.ActionParam3),
                new MySqlParameter("@action_param4", _currentSmartAi.ActionParam4),
                new MySqlParameter("@action_param5", _currentSmartAi.ActionParam5),
                new MySqlParameter("@action_param6", _currentSmartAi.ActionParam6),
                new MySqlParameter("@target_type", _currentSmartAi.TargetType),
                new MySqlParameter("@target_param1", _currentSmartAi.TargetParam1),
                new MySqlParameter("@target_param2", _currentSmartAi.TargetParam2),
                new MySqlParameter("@target_param3", _currentSmartAi.TargetParam3),
                new MySqlParameter("@target_param4", _currentSmartAi.TargetParam4),
                new MySqlParameter("@target_x", _currentSmartAi.TargetX),
                new MySqlParameter("@target_y", _currentSmartAi.TargetY),
                new MySqlParameter("@target_z", _currentSmartAi.TargetZ),
                new MySqlParameter("@target_o", _currentSmartAi.TargetO),
                new MySqlParameter("@comment", _currentSmartAi.Comment)
            };

            await DatabaseService.ExecuteNonQueryAsync(query, parameters);
            System.Windows.MessageBox.Show("保存成功！", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"保存失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void SaveSmartAiFromUI()
    {
        if (_currentSmartAi == null) return;

        _currentSmartAi.EntryOrGuid = int.TryParse(txtEntryOrGuid.Text, out var entryOrGuid) ? entryOrGuid : 0;
        _currentSmartAi.SourceType = int.TryParse(txtSourceType.Text, out var sourceType) ? sourceType : 0;
        _currentSmartAi.Id = int.TryParse(txtId.Text, out var id) ? id : 0;
        _currentSmartAi.Link = int.TryParse(txtLink.Text, out var link) ? link : 0;
        _currentSmartAi.Comment = txtComment.Text;

        _currentSmartAi.EventType = int.TryParse(txtEventType.Text, out var eventType) ? eventType : 0;
        _currentSmartAi.EventPhaseMask = int.TryParse(txtEventPhaseMask.Text, out var eventPhaseMask) ? eventPhaseMask : 0;
        _currentSmartAi.EventChance = int.TryParse(txtEventChance.Text, out var eventChance) ? eventChance : 100;
        _currentSmartAi.EventFlags = int.TryParse(txtEventFlags.Text, out var eventFlags) ? eventFlags : 0;
        _currentSmartAi.EventParam1 = int.TryParse(txtEventParam1.Text, out var eventParam1) ? eventParam1 : 0;
        _currentSmartAi.EventParam2 = int.TryParse(txtEventParam2.Text, out var eventParam2) ? eventParam2 : 0;
        _currentSmartAi.EventParam3 = int.TryParse(txtEventParam3.Text, out var eventParam3) ? eventParam3 : 0;
        _currentSmartAi.EventParam4 = int.TryParse(txtEventParam4.Text, out var eventParam4) ? eventParam4 : 0;

        _currentSmartAi.ActionType = int.TryParse(txtActionType.Text, out var actionType) ? actionType : 0;
        _currentSmartAi.ActionParam1 = int.TryParse(txtActionParam1.Text, out var actionParam1) ? actionParam1 : 0;
        _currentSmartAi.ActionParam2 = int.TryParse(txtActionParam2.Text, out var actionParam2) ? actionParam2 : 0;
        _currentSmartAi.ActionParam3 = int.TryParse(txtActionParam3.Text, out var actionParam3) ? actionParam3 : 0;
        _currentSmartAi.ActionParam4 = int.TryParse(txtActionParam4.Text, out var actionParam4) ? actionParam4 : 0;
        _currentSmartAi.ActionParam5 = int.TryParse(txtActionParam5.Text, out var actionParam5) ? actionParam5 : 0;
        _currentSmartAi.ActionParam6 = int.TryParse(txtActionParam6.Text, out var actionParam6) ? actionParam6 : 0;

        _currentSmartAi.TargetType = int.TryParse(txtTargetType.Text, out var targetType) ? targetType : 0;
        _currentSmartAi.TargetParam1 = int.TryParse(txtTargetParam1.Text, out var targetParam1) ? targetParam1 : 0;
        _currentSmartAi.TargetParam2 = int.TryParse(txtTargetParam2.Text, out var targetParam2) ? targetParam2 : 0;
        _currentSmartAi.TargetParam3 = int.TryParse(txtTargetParam3.Text, out var targetParam3) ? targetParam3 : 0;
        _currentSmartAi.TargetX = float.TryParse(txtTargetX.Text, out var targetX) ? targetX : 0;
        _currentSmartAi.TargetY = float.TryParse(txtTargetY.Text, out var targetY) ? targetY : 0;
        _currentSmartAi.TargetZ = float.TryParse(txtTargetZ.Text, out var targetZ) ? targetZ : 0;
        _currentSmartAi.TargetO = float.TryParse(txtTargetO.Text, out var targetO) ? targetO : 0;
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentSmartAi == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个SmartAI", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        SaveSmartAiFromUI();

        var sql = $@"-- SmartAI SQL
UPDATE smart_scripts SET 
    link = {_currentSmartAi.Link},
    event_type = {_currentSmartAi.EventType},
    event_phase_mask = {_currentSmartAi.EventPhaseMask},
    event_chance = {_currentSmartAi.EventChance},
    event_flags = {_currentSmartAi.EventFlags},
    event_param1 = {_currentSmartAi.EventParam1},
    event_param2 = {_currentSmartAi.EventParam2},
    event_param3 = {_currentSmartAi.EventParam3},
    event_param4 = {_currentSmartAi.EventParam4},
    action_type = {_currentSmartAi.ActionType},
    action_param1 = {_currentSmartAi.ActionParam1},
    action_param2 = {_currentSmartAi.ActionParam2},
    action_param3 = {_currentSmartAi.ActionParam3},
    action_param4 = {_currentSmartAi.ActionParam4},
    action_param5 = {_currentSmartAi.ActionParam5},
    action_param6 = {_currentSmartAi.ActionParam6},
    target_type = {_currentSmartAi.TargetType},
    target_param1 = {_currentSmartAi.TargetParam1},
    target_param2 = {_currentSmartAi.TargetParam2},
    target_param3 = {_currentSmartAi.TargetParam3},
    target_x = {_currentSmartAi.TargetX},
    target_y = {_currentSmartAi.TargetY},
    target_z = {_currentSmartAi.TargetZ},
    target_o = {_currentSmartAi.TargetO},
    comment = '{_currentSmartAi.Comment.Replace("'", "''")}'
WHERE entryorguid = {_currentSmartAi.EntryOrGuid} AND source_type = {_currentSmartAi.SourceType} AND id = {_currentSmartAi.Id};

";
        var parentWindow = System.Windows.Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow)
        {
            mainWindow.MainContent.Content = new SqlEditorControl(sql);
        }
    }

    private async void BtnTogglePreview_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var parentWindow = System.Windows.Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow && mainWindow.SmartAiPreviewWindow != null)
        {
            if (mainWindow.SmartAiPreviewWindow.IsVisible)
            {
                mainWindow.SmartAiPreviewWindow.Hide();
            }
            else
            {
                mainWindow.SmartAiPreviewWindow.ShowAtMainWindow();
                if (_currentSmartAi != null)
                {
                    await mainWindow.SmartAiPreviewWindow.UpdatePreviewAsync(_currentSmartAi);
                }
            }
        }
    }

    private void BtnAdvancedEditor_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var entry = _currentSmartAi?.EntryOrGuid ?? 0;
        var sourceType = _currentSmartAi?.SourceType ?? 0;
        var window = new SmartScriptEditorWindow(entry, sourceType);
        window.Owner = System.Windows.Window.GetWindow(this);
        window.Show();
    }
}
