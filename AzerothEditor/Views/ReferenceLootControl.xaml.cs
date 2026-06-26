using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class ReferenceLootControl : UserControl
{
    private ObservableCollection<ReferenceLootTemplate> _loots = new();
    private ReferenceLootTemplate? _currentLoot;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";

    public ReferenceLootControl()
    {
        InitializeComponent();
        lstLoots.ItemsSource = _loots;
    }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentLoot = new ReferenceLootTemplate { MinCount = 1, MaxCount = 1 };
        LoadLootToUI(_currentLoot);
    }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage = 1;
        _lastSearchText = txtSearch.Text.Trim();
        _loots.Clear();
        await LoadLootsAsync();
    }

    private async void BtnPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            _loots.Clear();
            await LoadLootsAsync();
        }
    }

    private async void BtnNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var totalPages = (_totalCount + PageSize - 1) / PageSize;
        if (_currentPage < totalPages)
        {
            _currentPage++;
            _loots.Clear();
            await LoadLootsAsync();
        }
    }

    private async System.Threading.Tasks.Task LoadLootsAsync()
    {
        try
        {
            var countQuery = string.IsNullOrEmpty(_lastSearchText)
                ? "SELECT COUNT(*) FROM reference_loot_template"
                : "SELECT COUNT(*) FROM reference_loot_template WHERE Entry LIKE @s OR Item LIKE @s";
            var countParams = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            string query;

            if (string.IsNullOrEmpty(_lastSearchText))
            {
                query = $@"SELECT r.*, COALESCE(l.Name, i.name) as ItemNameLocale, i.name as ItemName
                    FROM reference_loot_template r
                    LEFT JOIN item_template i ON r.Item = i.entry
                    LEFT JOIN item_template_locale l ON r.Item = l.ID AND l.locale = '{LOCALE}'
                    ORDER BY r.Entry, r.Item LIMIT {PageSize} OFFSET {offset}";
            }
            else
            {
                query = $@"SELECT r.*, COALESCE(l.Name, i.name) as ItemNameLocale, i.name as ItemName
                    FROM reference_loot_template r
                    LEFT JOIN item_template i ON r.Item = i.entry
                    LEFT JOIN item_template_locale l ON r.Item = l.ID AND l.locale = '{LOCALE}'
                    WHERE r.Entry LIKE @search OR r.Item LIKE @search OR i.name LIKE @search OR l.Name LIKE @search
                    ORDER BY r.Entry, r.Item LIMIT {PageSize} OFFSET {offset}";
            }

            var parameters = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@search", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                _loots.Add(new ReferenceLootTemplate
                {
                    Entry = Convert.ToInt32(row["Entry"]),
                    Item = Convert.ToInt32(row["Item"]),
                    Chance = Convert.ToSingle(row["Chance"]),
                    GroupId = GetInt32(row, "GroupId"),
                    MinCount = GetInt32(row, "MinCount"),
                    MaxCount = GetInt32(row, "MaxCount"),
                    Comment = GetString(row, "Comment"),
                    ItemName = GetString(row, "ItemName"),
                    ItemNameLocale = GetString(row, "ItemNameLocale")
                });
            }

            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载列表失败: {ex.Message}", "错误");
        }
    }

    private async void lstLoots_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstLoots.SelectedItem is ReferenceLootTemplate selected)
        {
            await LoadLootDetailsAsync(selected.Entry, selected.Item);
        }
    }

    private async System.Threading.Tasks.Task LoadLootDetailsAsync(int entry, int item)
    {
        try
        {
            var query = "SELECT * FROM reference_loot_template WHERE Entry = @entry AND Item = @item";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@entry", entry), new MySqlParameter("@item", item) });

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentLoot = new ReferenceLootTemplate
                {
                    Entry = Convert.ToInt32(row["Entry"]),
                    Item = Convert.ToInt32(row["Item"]),
                    Chance = Convert.ToSingle(row["Chance"]),
                    GroupId = GetInt32(row, "GroupId"),
                    MinCount = GetInt32(row, "MinCount"),
                    MaxCount = GetInt32(row, "MaxCount"),
                    Comment = GetString(row, "Comment")
                };
                LoadLootToUI(_currentLoot);
            }
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"加载详情失败: {ex.Message}", "错误"); }
    }

    private void LoadLootToUI(ReferenceLootTemplate loot)
    {
        txtEntry.Text = loot.Entry.ToString();
        txtItem.Text = loot.Item.ToString();
        txtChance.Text = loot.Chance.ToString();
        txtGroupId.Text = loot.GroupId.ToString();
        txtMinCount.Text = loot.MinCount.ToString();
        txtMaxCount.Text = loot.MaxCount.ToString();
        txtComment.Text = loot.Comment;
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentLoot == null) { System.Windows.MessageBox.Show("请先选择或新建", "提示"); return; }

        SaveLootFromUI();

        try
        {
            var checkQuery = "SELECT 1 FROM reference_loot_template WHERE Entry = @entry AND Item = @item";
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, new[] { new MySqlParameter("@entry", _currentLoot.Entry), new MySqlParameter("@item", _currentLoot.Item) });

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = "UPDATE reference_loot_template SET Chance = @chance, GroupId = @gid, MinCount = @min, MaxCount = @max, Comment = @c WHERE Entry = @entry AND Item = @item";
            }
            else
            {
                query = "INSERT INTO reference_loot_template (Entry, Item, Chance, GroupId, MinCount, MaxCount, Comment) VALUES (@entry, @item, @chance, @gid, @min, @max, @c)";
            }

            await DatabaseService.ExecuteNonQueryAsync(query, new[] {
                new MySqlParameter("@entry", _currentLoot.Entry), new MySqlParameter("@item", _currentLoot.Item),
                new MySqlParameter("@chance", _currentLoot.Chance), new MySqlParameter("@gid", _currentLoot.GroupId),
                new MySqlParameter("@min", _currentLoot.MinCount), new MySqlParameter("@max", _currentLoot.MaxCount),
                new MySqlParameter("@c", _currentLoot.Comment)
            });
            System.Windows.MessageBox.Show("保存成功！", "提示");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}", "错误"); }
    }

    private void SaveLootFromUI()
    {
        if (_currentLoot == null) return;
        _currentLoot.Entry = int.TryParse(txtEntry.Text, out var e) ? e : 0;
        _currentLoot.Item = int.TryParse(txtItem.Text, out var i) ? i : 0;
        _currentLoot.Chance = float.TryParse(txtChance.Text, out var c) ? c : 0;
        _currentLoot.GroupId = int.TryParse(txtGroupId.Text, out var g) ? g : 0;
        _currentLoot.MinCount = int.TryParse(txtMinCount.Text, out var min) ? min : 1;
        _currentLoot.MaxCount = int.TryParse(txtMaxCount.Text, out var max) ? max : 1;
        _currentLoot.Comment = txtComment.Text;
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentLoot == null) { System.Windows.MessageBox.Show("请先选择或新建", "提示"); return; }
        SaveLootFromUI();

        var sql = $@"DELETE FROM reference_loot_template WHERE Entry = {_currentLoot.Entry} AND Item = {_currentLoot.Item};

INSERT INTO reference_loot_template (Entry, Item, Chance, GroupId, MinCount, MaxCount, Comment)
VALUES ({_currentLoot.Entry}, {_currentLoot.Item}, {_currentLoot.Chance}, {_currentLoot.GroupId}, {_currentLoot.MinCount}, {_currentLoot.MaxCount}, '{_currentLoot.Comment.Replace("'", "''")}');
";

        if (System.Windows.Window.GetWindow(this) is MainWindow mainWindow) mainWindow.MainContent.Content = new SqlEditorControl(sql);
    }

    private int GetInt32(DataRow row, string col) => row.Table.Columns.Contains(col) && row[col] != DBNull.Value ? Convert.ToInt32(row[col]) : 0;
    private string GetString(DataRow row, string col) => row.Table.Columns.Contains(col) && row[col] != DBNull.Value ? row[col].ToString() ?? "" : "";
}
