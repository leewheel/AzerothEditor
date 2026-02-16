using System.Windows.Controls;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class GossipMenuControl : UserControl
{
    private ObservableCollection<GossipMenuItem> _menus = new();
    private ObservableCollection<GossipOptionItem> _options = new();
    private GossipMenuItem? _currentMenu;
    private GossipOptionItem? _currentOption;
    private int _currentPage = 0;
    private const int PageSize = 100;
    private bool _hasMoreData = false;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";

    public GossipMenuControl() { InitializeComponent(); lstMenus.ItemsSource = _menus; dgOptions.ItemsSource = _options; }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e) { _currentMenu = new GossipMenuItem(); _options.Clear(); _currentOption = null; txtTextIdContent.Text = ""; txtTextIdContentLocale.Text = ""; LoadMenuToUI(); }
    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage = 0; _lastSearchText = txtSearch.Text.Trim(); _menus.Clear(); await LoadAsync(); }
    private async void BtnLoadMore_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage++; await LoadAsync(); }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        try
        {
            var offset = _currentPage * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT * FROM gossip_menu ORDER BY MenuId LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT * FROM gossip_menu WHERE MenuId LIKE @s OR TextId LIKE @s ORDER BY MenuId LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _menus.Add(new GossipMenuItem { MenuId = GetInt(r, "MenuId"), TextId = GetInt(r, "TextId"), VerifiedBuild = GetInt(r, "VerifiedBuild") });
            _hasMoreData = dt.Rows.Count == PageSize; btnLoadMore.Visibility = _hasMoreData ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        }
        catch { }
    }

    private async void lstMenus_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstMenus.SelectedItem is GossipMenuItem item) { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM gossip_menu WHERE MenuId = @id", new[] { new MySqlParameter("@id", item.MenuId) });
            if (dt.Rows.Count > 0) { var r = dt.Rows[0]; _currentMenu = new GossipMenuItem { MenuId = GetInt(r, "MenuId"), TextId = GetInt(r, "TextId"), VerifiedBuild = GetInt(r, "VerifiedBuild") }; LoadMenuToUI(); await LoadTextIdContentAsync(_currentMenu.TextId); await LoadOptionsAsync(item.MenuId); } }
    }

    private async System.Threading.Tasks.Task LoadTextIdContentAsync(int textId)
    {
        txtTextIdContent.Text = ""; txtTextIdContentLocale.Text = "";
        if (textId == 0) return;
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync("SELECT Text00 FROM npc_text WHERE Id = @id", new[] { new MySqlParameter("@id", textId) });
            if (dt.Rows.Count > 0) txtTextIdContent.Text = GetStr(dt.Rows[0], "Text00");
            var dtLocale = await DatabaseService.ExecuteQueryAsync("SELECT Text00 FROM npc_text_locale WHERE Id = @id AND locale = @locale", new[] { new MySqlParameter("@id", textId), new MySqlParameter("@locale", LOCALE) });
            if (dtLocale.Rows.Count > 0) txtTextIdContentLocale.Text = GetStr(dtLocale.Rows[0], "Text00");
        }
        catch { }
    }

    private async System.Threading.Tasks.Task LoadOptionsAsync(int menuId)
    {
        _options.Clear(); _currentOption = null;
        try { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM gossip_menu_option WHERE MenuId = @id ORDER BY OptionIndex", new[] { new MySqlParameter("@id", menuId) });
            foreach (DataRow r in dt.Rows) _options.Add(new GossipOptionItem { MenuId = GetInt(r, "MenuId"), OptionIndex = GetInt(r, "OptionIndex"), OptionIcon = GetInt(r, "OptionIcon"), OptionText = GetStr(r, "OptionText"), OptionBroadcastTextId = GetInt(r, "OptionBroadcastTextId"), OptionType = GetInt(r, "OptionType"), OptionNpcFlag = GetInt(r, "OptionNpcFlag"), ActionMenuId = GetInt(r, "ActionMenuId"), ActionPoiId = GetInt(r, "ActionPoiId"), BoxCoded = GetInt(r, "BoxCoded"), BoxMoney = GetInt(r, "BoxMoney"), BoxText = GetStr(r, "BoxText"), BoxBroadcastTextId = GetInt(r, "BoxBroadcastTextId"), VerifiedBuild = GetInt(r, "VerifiedBuild") });
        } catch { }
    }

    private async void dgOptions_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgOptions.SelectedItem is GossipOptionItem opt) { _currentOption = opt; await LoadOptionLocaleAsync(opt.MenuId, opt.OptionIndex); LoadOptionToUI(); }
    }

    private async System.Threading.Tasks.Task LoadOptionLocaleAsync(int menuId, int optionIndex)
    {
        txtOptionTextLocale.Text = "";
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync("SELECT OptionText FROM gossip_menu_option_locale WHERE MenuId = @m AND OptionIndex = @i AND locale = @l", new[] { new MySqlParameter("@m", menuId), new MySqlParameter("@i", optionIndex), new MySqlParameter("@l", LOCALE) });
            if (dt.Rows.Count > 0) txtOptionTextLocale.Text = GetStr(dt.Rows[0], "OptionText");
        }
        catch { }
    }

    private void BtnNewOption_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentMenu == null) { System.Windows.MessageBox.Show("请先选择或新建菜单"); return; }
        _currentOption = new GossipOptionItem { MenuId = _currentMenu.MenuId, OptionIndex = _options.Count };
        txtOptionTextLocale.Text = "";
        LoadOptionToUI();
    }

    private void LoadMenuToUI() { if (_currentMenu == null) return; txtMenuId.Text = _currentMenu.MenuId.ToString(); txtTextId.Text = _currentMenu.TextId.ToString(); }
    private void SaveMenuFromUI() { if (_currentMenu == null) return; _currentMenu.MenuId = int.TryParse(txtMenuId.Text, out var m) ? m : 0; _currentMenu.TextId = int.TryParse(txtTextId.Text, out var t) ? t : 0; }

    private void LoadOptionToUI() { if (_currentOption == null) return; txtOptionIndex.Text = _currentOption.OptionIndex.ToString(); txtOptionIcon.Text = _currentOption.OptionIcon.ToString(); txtOptionText.Text = _currentOption.OptionText; txtOptionType.Text = _currentOption.OptionType.ToString(); txtOptionNpcFlag.Text = _currentOption.OptionNpcFlag.ToString(); txtActionMenuId.Text = _currentOption.ActionMenuId.ToString(); txtActionPoiId.Text = _currentOption.ActionPoiId.ToString(); txtBoxCoded.Text = _currentOption.BoxCoded.ToString(); txtBoxMoney.Text = _currentOption.BoxMoney.ToString(); txtOptionBroadcastTextId.Text = _currentOption.OptionBroadcastTextId.ToString(); txtBoxText.Text = _currentOption.BoxText; }
    private void SaveOptionFromUI() { if (_currentOption == null) return; _currentOption.OptionIndex = int.TryParse(txtOptionIndex.Text, out var i) ? i : 0; _currentOption.OptionIcon = int.TryParse(txtOptionIcon.Text, out var ic) ? ic : 0; _currentOption.OptionText = txtOptionText.Text; _currentOption.OptionType = int.TryParse(txtOptionType.Text, out var t) ? t : 0; _currentOption.OptionNpcFlag = int.TryParse(txtOptionNpcFlag.Text, out var f) ? f : 0; _currentOption.ActionMenuId = int.TryParse(txtActionMenuId.Text, out var a) ? a : 0; _currentOption.ActionPoiId = int.TryParse(txtActionPoiId.Text, out var p) ? p : 0; _currentOption.BoxCoded = int.TryParse(txtBoxCoded.Text, out var c) ? c : 0; _currentOption.BoxMoney = int.TryParse(txtBoxMoney.Text, out var m) ? m : 0; _currentOption.OptionBroadcastTextId = int.TryParse(txtOptionBroadcastTextId.Text, out var b) ? b : 0; _currentOption.BoxText = txtBoxText.Text; }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentMenu == null) { System.Windows.MessageBox.Show("请先选择或新建菜单"); return; }
        SaveMenuFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM gossip_menu WHERE MenuId = @id", new[] { new MySqlParameter("@id", _currentMenu.MenuId) });
            var q = cd.Rows.Count > 0 ? "UPDATE gossip_menu SET TextId = @t, VerifiedBuild = @v WHERE MenuId = @id" : "INSERT INTO gossip_menu (MenuId, TextId, VerifiedBuild) VALUES (@id, @t, @v)";
            await DatabaseService.ExecuteNonQueryAsync(q, new[] { new MySqlParameter("@id", _currentMenu.MenuId), new MySqlParameter("@t", _currentMenu.TextId), new MySqlParameter("@v", _currentMenu.VerifiedBuild) });
            System.Windows.MessageBox.Show("菜单保存成功！");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private async void BtnSaveOption_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentOption == null) { System.Windows.MessageBox.Show("请先选择或新建选项"); return; }
        SaveOptionFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM gossip_menu_option WHERE MenuId = @m AND OptionIndex = @i", new[] { new MySqlParameter("@m", _currentOption.MenuId), new MySqlParameter("@i", _currentOption.OptionIndex) });
            var q = cd.Rows.Count > 0 ? "UPDATE gossip_menu_option SET OptionIcon=@ic,OptionText=@t,OptionBroadcastTextId=@b,OptionType=@tp,OptionNpcFlag=@f,ActionMenuId=@a,ActionPoiId=@p,BoxCoded=@c,BoxMoney=@m,BoxText=@bt,BoxBroadcastTextId=@bb,VerifiedBuild=@v WHERE MenuId=@mid AND OptionIndex=@idx" : "INSERT INTO gossip_menu_option (MenuId,OptionIndex,OptionIcon,OptionText,OptionBroadcastTextId,OptionType,OptionNpcFlag,ActionMenuId,ActionPoiId,BoxCoded,BoxMoney,BoxText,BoxBroadcastTextId,VerifiedBuild) VALUES (@mid,@idx,@ic,@t,@b,@tp,@f,@a,@p,@c,@m,@bt,@bb,@v)";
            await DatabaseService.ExecuteNonQueryAsync(q, new[] { new MySqlParameter("@mid", _currentOption.MenuId), new MySqlParameter("@idx", _currentOption.OptionIndex), new MySqlParameter("@ic", _currentOption.OptionIcon), new MySqlParameter("@t", _currentOption.OptionText), new MySqlParameter("@b", _currentOption.OptionBroadcastTextId), new MySqlParameter("@tp", _currentOption.OptionType), new MySqlParameter("@f", _currentOption.OptionNpcFlag), new MySqlParameter("@a", _currentOption.ActionMenuId), new MySqlParameter("@p", _currentOption.ActionPoiId), new MySqlParameter("@c", _currentOption.BoxCoded), new MySqlParameter("@m", _currentOption.BoxMoney), new MySqlParameter("@bt", _currentOption.BoxText), new MySqlParameter("@bb", _currentOption.BoxBroadcastTextId), new MySqlParameter("@v", _currentOption.VerifiedBuild) });
            System.Windows.MessageBox.Show("选项保存成功！"); await LoadOptionsAsync(_currentOption.MenuId);
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentMenu == null) { System.Windows.MessageBox.Show("请先选择或新建菜单"); return; }
        SaveMenuFromUI();
        var sql = $"DELETE FROM gossip_menu WHERE MenuId = {_currentMenu.MenuId};\nINSERT INTO gossip_menu (MenuId, TextId, VerifiedBuild) VALUES ({_currentMenu.MenuId}, {_currentMenu.TextId}, {_currentMenu.VerifiedBuild});\n";
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sql);
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class GossipMenuItem
{
    public int MenuId { get; set; }
    public int TextId { get; set; }
    public int VerifiedBuild { get; set; }
}

public class GossipOptionItem
{
    public int MenuId { get; set; }
    public int OptionIndex { get; set; }
    public int OptionIcon { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public string OptionTextLocale { get; set; } = string.Empty;
    public int OptionBroadcastTextId { get; set; }
    public int OptionType { get; set; }
    public int OptionNpcFlag { get; set; }
    public int ActionMenuId { get; set; }
    public int ActionPoiId { get; set; }
    public int BoxCoded { get; set; }
    public int BoxMoney { get; set; }
    public string BoxText { get; set; } = string.Empty;
    public int BoxBroadcastTextId { get; set; }
    public int VerifiedBuild { get; set; }
}
