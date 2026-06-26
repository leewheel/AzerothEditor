using System.Windows.Controls;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class TrainerControl : UserControl
{
    private ObservableCollection<TrainerItem> _items = new();
    private ObservableCollection<TrainerSpellItem> _spells = new();
    private TrainerItem? _currentItem;
    private TrainerSpellItem? _currentSpell;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";

    public TrainerControl() { InitializeComponent(); lstItems.ItemsSource = _items; dgSpells.ItemsSource = _spells; }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e) { _currentItem = new TrainerItem(); _spells.Clear(); _currentSpell = null; LoadToUI(); }
    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage = 1; _lastSearchText = txtSearch.Text.Trim(); _items.Clear(); await LoadAsync(); }

    private async void BtnPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentPage > 1) { _currentPage--; _items.Clear(); await LoadAsync(); }
    }

    private async void BtnNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var totalPages = (_totalCount + PageSize - 1) / PageSize;
        if (_currentPage < totalPages) { _currentPage++; _items.Clear(); await LoadAsync(); }
    }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        try
        {
            var countQuery = string.IsNullOrEmpty(_lastSearchText)
                ? "SELECT COUNT(*) FROM trainer"
                : "SELECT COUNT(*) FROM trainer WHERE Id LIKE @s OR Name LIKE @s";
            var countParams = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT * FROM trainer ORDER BY Id LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT * FROM trainer WHERE Id LIKE @s OR Name LIKE @s ORDER BY Id LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _items.Add(new TrainerItem { Id = GetInt(r, "Id"), Name = GetStr(r, "Name"), TrainerType = GetInt(r, "TrainerType"), GossipMenuId = GetInt(r, "GossipMenuId"), SpellListId = GetInt(r, "SpellListId"), VerifiedBuild = GetInt(r, "VerifiedBuild") });
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch { }
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is TrainerItem item) { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM trainer WHERE Id = @id", new[] { new MySqlParameter("@id", item.Id) });
            if (dt.Rows.Count > 0) { var r = dt.Rows[0]; _currentItem = new TrainerItem { Id = GetInt(r, "Id"), Name = GetStr(r, "Name"), TrainerType = GetInt(r, "TrainerType"), GossipMenuId = GetInt(r, "GossipMenuId"), SpellListId = GetInt(r, "SpellListId"), VerifiedBuild = GetInt(r, "VerifiedBuild") }; LoadToUI(); await LoadSpellsAsync(item.Id); } }
    }

    private async System.Threading.Tasks.Task LoadSpellsAsync(int trainerId)
    {
        _spells.Clear(); _currentSpell = null;
        try { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM trainer_spell WHERE TrainerId = @id ORDER BY SpellId", new[] { new MySqlParameter("@id", trainerId) });
            foreach (DataRow r in dt.Rows) _spells.Add(new TrainerSpellItem { TrainerId = GetInt(r, "TrainerId"), SpellId = GetInt(r, "SpellId"), MoneyCost = GetInt(r, "MoneyCost"), ReqSkillLine = GetInt(r, "ReqSkillLine"), ReqSkillRank = GetInt(r, "ReqSkillRank"), ReqSkillValue = GetInt(r, "ReqSkillValue"), ReqLevel = GetInt(r, "ReqLevel"), ReqSpell = GetInt(r, "ReqSpell") });
        } catch { }
    }

    private void dgSpells_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgSpells.SelectedItem is TrainerSpellItem sp) { _currentSpell = sp; LoadSpellToUI(); }
    }

    private void BtnNewSpell_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建训练师"); return; }
        _currentSpell = new TrainerSpellItem { TrainerId = _currentItem.Id };
        LoadSpellToUI();
    }

    private void LoadToUI() { if (_currentItem == null) return; txtId.Text = _currentItem.Id.ToString(); txtName.Text = _currentItem.Name; txtTrainerType.Text = _currentItem.TrainerType.ToString(); txtGossipMenuId.Text = _currentItem.GossipMenuId.ToString(); txtSpellListId.Text = _currentItem.SpellListId.ToString(); }
    private void SaveFromUI() { if (_currentItem == null) return; _currentItem.Id = int.TryParse(txtId.Text, out var id) ? id : 0; _currentItem.Name = txtName.Text; _currentItem.TrainerType = int.TryParse(txtTrainerType.Text, out var t) ? t : 0; _currentItem.GossipMenuId = int.TryParse(txtGossipMenuId.Text, out var g) ? g : 0; _currentItem.SpellListId = int.TryParse(txtSpellListId.Text, out var s) ? s : 0; }

    private void LoadSpellToUI() { if (_currentSpell == null) return; txtSpellId.Text = _currentSpell.SpellId.ToString(); txtMoneyCost.Text = _currentSpell.MoneyCost.ToString(); txtReqSkillLine.Text = _currentSpell.ReqSkillLine.ToString(); txtReqSkillRank.Text = _currentSpell.ReqSkillRank.ToString(); txtReqSkillValue.Text = _currentSpell.ReqSkillValue.ToString(); txtReqLevel.Text = _currentSpell.ReqLevel.ToString(); txtReqSpell.Text = _currentSpell.ReqSpell.ToString(); }
    private void SaveSpellFromUI() { if (_currentSpell == null) return; _currentSpell.SpellId = int.TryParse(txtSpellId.Text, out var sp) ? sp : 0; _currentSpell.MoneyCost = int.TryParse(txtMoneyCost.Text, out var m) ? m : 0; _currentSpell.ReqSkillLine = int.TryParse(txtReqSkillLine.Text, out var sl) ? sl : 0; _currentSpell.ReqSkillRank = int.TryParse(txtReqSkillRank.Text, out var sr) ? sr : 0; _currentSpell.ReqSkillValue = int.TryParse(txtReqSkillValue.Text, out var sv) ? sv : 0; _currentSpell.ReqLevel = int.TryParse(txtReqLevel.Text, out var rl) ? rl : 0; _currentSpell.ReqSpell = int.TryParse(txtReqSpell.Text, out var rs) ? rs : 0; }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建训练师"); return; }
        SaveFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM trainer WHERE Id = @id", new[] { new MySqlParameter("@id", _currentItem.Id) });
            var q = cd.Rows.Count > 0 ? "UPDATE trainer SET Name = @n, TrainerType = @t, GossipMenuId = @g, SpellListId = @s, VerifiedBuild = @v WHERE Id = @id" : "INSERT INTO trainer (Id, Name, TrainerType, GossipMenuId, SpellListId, VerifiedBuild) VALUES (@id, @n, @t, @g, @s, @v)";
            await DatabaseService.ExecuteNonQueryAsync(q, new[] { new MySqlParameter("@id", _currentItem.Id), new MySqlParameter("@n", _currentItem.Name), new MySqlParameter("@t", _currentItem.TrainerType), new MySqlParameter("@g", _currentItem.GossipMenuId), new MySqlParameter("@s", _currentItem.SpellListId), new MySqlParameter("@v", _currentItem.VerifiedBuild) });
            System.Windows.MessageBox.Show("训练师保存成功！");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private async void BtnSaveSpell_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentSpell == null) { System.Windows.MessageBox.Show("请先选择或新建法术"); return; }
        SaveSpellFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM trainer_spell WHERE TrainerId = @t AND SpellId = @s", new[] { new MySqlParameter("@t", _currentSpell.TrainerId), new MySqlParameter("@s", _currentSpell.SpellId) });
            var q = cd.Rows.Count > 0 ? "UPDATE trainer_spell SET MoneyCost=@m,ReqSkillLine=@sl,ReqSkillRank=@sr,ReqSkillValue=@sv,ReqLevel=@rl,ReqSpell=@rs WHERE TrainerId=@tid AND SpellId=@spid" : "INSERT INTO trainer_spell (TrainerId,SpellId,MoneyCost,ReqSkillLine,ReqSkillRank,ReqSkillValue,ReqLevel,ReqSpell) VALUES (@tid,@spid,@m,@sl,@sr,@sv,@rl,@rs)";
            await DatabaseService.ExecuteNonQueryAsync(q, new[] { new MySqlParameter("@tid", _currentSpell.TrainerId), new MySqlParameter("@spid", _currentSpell.SpellId), new MySqlParameter("@m", _currentSpell.MoneyCost), new MySqlParameter("@sl", _currentSpell.ReqSkillLine), new MySqlParameter("@sr", _currentSpell.ReqSkillRank), new MySqlParameter("@sv", _currentSpell.ReqSkillValue), new MySqlParameter("@rl", _currentSpell.ReqLevel), new MySqlParameter("@rs", _currentSpell.ReqSpell) });
            System.Windows.MessageBox.Show("法术保存成功！"); await LoadSpellsAsync(_currentSpell.TrainerId);
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建训练师"); return; }
        SaveFromUI();
        var sql = $"DELETE FROM trainer WHERE Id = {_currentItem.Id};\nINSERT INTO trainer (Id, Name, TrainerType, GossipMenuId, SpellListId, VerifiedBuild) VALUES ({_currentItem.Id}, '{_currentItem.Name.Replace("'", "''")}', {_currentItem.TrainerType}, {_currentItem.GossipMenuId}, {_currentItem.SpellListId}, {_currentItem.VerifiedBuild});\n";
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sql);
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class TrainerItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TrainerType { get; set; }
    public int GossipMenuId { get; set; }
    public int SpellListId { get; set; }
    public int VerifiedBuild { get; set; }
}

public class TrainerSpellItem
{
    public int TrainerId { get; set; }
    public int SpellId { get; set; }
    public int MoneyCost { get; set; }
    public int ReqSkillLine { get; set; }
    public int ReqSkillRank { get; set; }
    public int ReqSkillValue { get; set; }
    public int ReqLevel { get; set; }
    public int ReqSpell { get; set; }
}
