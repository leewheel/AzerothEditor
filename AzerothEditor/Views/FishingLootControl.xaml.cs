using System.Windows.Controls;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class FishingLootControl : UserControl
{
    private ObservableCollection<LootItem> _loots = new();
    private LootItem? _currentLoot;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";

    public FishingLootControl() { InitializeComponent(); lstLoots.ItemsSource = _loots; }
    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e) { _currentLoot = new LootItem { MinCount = 1, MaxCount = 1 }; LoadToUI(); }
    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage = 1; _lastSearchText = txtSearch.Text.Trim(); _loots.Clear(); await LoadAsync(); }

    private async void BtnPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentPage > 1) { _currentPage--; _loots.Clear(); await LoadAsync(); }
    }

    private async void BtnNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var totalPages = (_totalCount + PageSize - 1) / PageSize;
        if (_currentPage < totalPages) { _currentPage++; _loots.Clear(); await LoadAsync(); }
    }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        try
        {
            var countQuery = string.IsNullOrEmpty(_lastSearchText)
                ? "SELECT COUNT(*) FROM fishing_loot_template"
                : "SELECT COUNT(*) FROM fishing_loot_template WHERE Entry LIKE @s OR Item LIKE @s";
            var countParams = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT f.*, COALESCE(l.Name, i.name) as ItemNameLocale FROM fishing_loot_template f LEFT JOIN item_template i ON f.Item = i.entry LEFT JOIN item_template_locale l ON f.Item = l.ID AND l.locale = '{LOCALE}' ORDER BY f.Entry, f.Item LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT f.*, COALESCE(l.Name, i.name) as ItemNameLocale FROM fishing_loot_template f LEFT JOIN item_template i ON f.Item = i.entry LEFT JOIN item_template_locale l ON f.Item = l.ID AND l.locale = '{LOCALE}' WHERE f.Entry LIKE @s OR f.Item LIKE @s ORDER BY f.Entry, f.Item LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _loots.Add(new LootItem { Entry = GetInt(r, "Entry"), Item = GetInt(r, "Item"), Chance = GetFloat(r, "Chance"), GroupId = GetInt(r, "GroupId"), MinCount = GetInt(r, "MinCount"), MaxCount = GetInt(r, "MaxCount"), Comment = GetStr(r, "Comment"), ItemNameLocale = GetStr(r, "ItemNameLocale") });
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch { }
    }

    private async void lstLoots_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstLoots.SelectedItem is LootItem l) { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM fishing_loot_template WHERE Entry = @e AND Item = @i", new[] { new MySqlParameter("@e", l.Entry), new MySqlParameter("@i", l.Item) });
            if (dt.Rows.Count > 0) { var r = dt.Rows[0]; _currentLoot = new LootItem { Entry = GetInt(r, "Entry"), Item = GetInt(r, "Item"), Chance = GetFloat(r, "Chance"), GroupId = GetInt(r, "GroupId"), MinCount = GetInt(r, "MinCount"), MaxCount = GetInt(r, "MaxCount"), Comment = GetStr(r, "Comment") }; LoadToUI(); } }
    }

    private void LoadToUI() { if (_currentLoot == null) return; txtEntry.Text = _currentLoot.Entry.ToString(); txtItem.Text = _currentLoot.Item.ToString(); txtChance.Text = _currentLoot.Chance.ToString(); txtGroupId.Text = _currentLoot.GroupId.ToString(); txtMinCount.Text = _currentLoot.MinCount.ToString(); txtMaxCount.Text = _currentLoot.MaxCount.ToString(); txtComment.Text = _currentLoot.Comment; }
    private void SaveFromUI() { if (_currentLoot == null) return; _currentLoot.Entry = int.TryParse(txtEntry.Text, out var e) ? e : 0; _currentLoot.Item = int.TryParse(txtItem.Text, out var i) ? i : 0; _currentLoot.Chance = float.TryParse(txtChance.Text, out var c) ? c : 0; _currentLoot.GroupId = int.TryParse(txtGroupId.Text, out var g) ? g : 0; _currentLoot.MinCount = int.TryParse(txtMinCount.Text, out var min) ? min : 1; _currentLoot.MaxCount = int.TryParse(txtMaxCount.Text, out var max) ? max : 1; _currentLoot.Comment = txtComment.Text; }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentLoot == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM fishing_loot_template WHERE Entry = @e AND Item = @i", new[] { new MySqlParameter("@e", _currentLoot.Entry), new MySqlParameter("@i", _currentLoot.Item) });
            var q = cd.Rows.Count > 0 ? "UPDATE fishing_loot_template SET Chance = @c, GroupId = @g, MinCount = @min, MaxCount = @max, Comment = @cm WHERE Entry = @e AND Item = @i" : "INSERT INTO fishing_loot_template (Entry, Item, Chance, GroupId, MinCount, MaxCount, Comment) VALUES (@e, @i, @c, @g, @min, @max, @cm)";
            await DatabaseService.ExecuteNonQueryAsync(q, new[] { new MySqlParameter("@e", _currentLoot.Entry), new MySqlParameter("@i", _currentLoot.Item), new MySqlParameter("@c", _currentLoot.Chance), new MySqlParameter("@g", _currentLoot.GroupId), new MySqlParameter("@min", _currentLoot.MinCount), new MySqlParameter("@max", _currentLoot.MaxCount), new MySqlParameter("@cm", _currentLoot.Comment) });
            System.Windows.MessageBox.Show("保存成功！");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentLoot == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        var sql = $"DELETE FROM fishing_loot_template WHERE Entry = {_currentLoot.Entry} AND Item = {_currentLoot.Item};\nINSERT INTO fishing_loot_template (Entry, Item, Chance, GroupId, MinCount, MaxCount, Comment) VALUES ({_currentLoot.Entry}, {_currentLoot.Item}, {_currentLoot.Chance}, {_currentLoot.GroupId}, {_currentLoot.MinCount}, {_currentLoot.MaxCount}, '{_currentLoot.Comment.Replace("'", "''")}');\n";
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sql);
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private float GetFloat(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToSingle(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class LootItem
{
    public int Entry { get; set; }
    public int Item { get; set; }
    public float Chance { get; set; }
    public int GroupId { get; set; }
    public int MinCount { get; set; } = 1;
    public int MaxCount { get; set; } = 1;
    public string Comment { get; set; } = string.Empty;
    public string ItemNameLocale { get; set; } = string.Empty;
}
