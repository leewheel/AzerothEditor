using System.Windows.Controls;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class PageTextControl : UserControl
{
    private ObservableCollection<PageTextItem> _items = new();
    private PageTextItem? _currentItem;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";

    public PageTextControl() { InitializeComponent(); lstItems.ItemsSource = _items; }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e) { _currentItem = new PageTextItem(); LoadToUI(); }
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
                ? "SELECT COUNT(*) FROM page_text"
                : "SELECT COUNT(*) FROM page_text WHERE Id LIKE @s OR Text LIKE @s";
            var countParams = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT * FROM page_text ORDER BY Id LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT * FROM page_text WHERE Id LIKE @s OR Text LIKE @s ORDER BY Id LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _items.Add(new PageTextItem { Id = GetInt(r, "Id"), Text = GetStr(r, "Text"), NextPageId = GetInt(r, "NextPageId"), VerifiedBuild = GetInt(r, "VerifiedBuild") });
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch { }
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is PageTextItem item) { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM page_text WHERE Id = @id", new[] { new MySqlParameter("@id", item.Id) });
            if (dt.Rows.Count > 0) { var r = dt.Rows[0]; _currentItem = new PageTextItem { Id = GetInt(r, "Id"), Text = GetStr(r, "Text"), NextPageId = GetInt(r, "NextPageId"), VerifiedBuild = GetInt(r, "VerifiedBuild") }; await LoadLocaleAsync(item.Id); LoadToUI(); } }
    }

    private async System.Threading.Tasks.Task LoadLocaleAsync(int id)
    {
        if (_currentItem == null) return;
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync("SELECT Text FROM page_text_locale WHERE Id = @id AND locale = @locale", new[] { new MySqlParameter("@id", id), new MySqlParameter("@locale", LOCALE) });
            _currentItem.TextLocale = dt.Rows.Count > 0 ? GetStr(dt.Rows[0], "Text") : "";
        }
        catch { _currentItem.TextLocale = ""; }
    }

    private async void LoadToUI() 
    { 
        if (_currentItem == null) return; 
        txtId.Text = _currentItem.Id.ToString(); 
        txtText.Text = _currentItem.Text; 
        txtTextLocale.Text = _currentItem.TextLocale; 
        txtNextPageId.Text = _currentItem.NextPageId.ToString(); 
        txtVerifiedBuild.Text = _currentItem.VerifiedBuild.ToString();
        await UpdateNavigationButtons();
    }
    
    private void SaveFromUI() { if (_currentItem == null) return; _currentItem.Id = int.TryParse(txtId.Text, out var id) ? id : 0; _currentItem.Text = txtText.Text; _currentItem.NextPageId = int.TryParse(txtNextPageId.Text, out var n) ? n : 0; _currentItem.VerifiedBuild = int.TryParse(txtVerifiedBuild.Text, out var v) ? v : 0; }

    private void txtNextPageId_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateNextPageButton();
    }
    
    private async System.Threading.Tasks.Task UpdateNavigationButtons()
    {
        UpdateNextPageButton();
        await UpdatePrevPageButton();
    }
    
    private void UpdateNextPageButton()
    {
        if (int.TryParse(txtNextPageId.Text, out int nextId) && nextId > 0)
        {
            btnGotoNextPage.Visibility = System.Windows.Visibility.Visible;
        }
        else
        {
            btnGotoNextPage.Visibility = System.Windows.Visibility.Collapsed;
        }
    }
    
    private async System.Threading.Tasks.Task UpdatePrevPageButton()
    {
        if (_currentItem == null) 
        {
            btnGotoPrevPage.Visibility = System.Windows.Visibility.Collapsed;
            return;
        }
        
        try
        {
            var result = await DatabaseService.ExecuteScalarAsync(
                "SELECT Id FROM page_text WHERE NextPageId = @id LIMIT 1",
                new[] { new MySqlParameter("@id", _currentItem.Id) });
            
            if (result != null && result != DBNull.Value)
            {
                btnGotoPrevPage.Visibility = System.Windows.Visibility.Visible;
                btnGotoPrevPage.Tag = Convert.ToInt32(result);
            }
            else
            {
                btnGotoPrevPage.Visibility = System.Windows.Visibility.Collapsed;
            }
        }
        catch
        {
            btnGotoPrevPage.Visibility = System.Windows.Visibility.Collapsed;
        }
    }

    private async void BtnGotoPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (btnGotoPrevPage.Tag is int prevId && prevId > 0)
        {
            await GotoPageAsync(prevId);
        }
    }

    private async void BtnGotoNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (int.TryParse(txtNextPageId.Text, out int nextId) && nextId > 0)
        {
            await GotoPageAsync(nextId);
        }
    }
    
    private async System.Threading.Tasks.Task GotoPageAsync(int pageId)
    {
        var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM page_text WHERE Id = @id", new[] { new MySqlParameter("@id", pageId) });
        if (dt.Rows.Count > 0)
        {
            var r = dt.Rows[0];
            _currentItem = new PageTextItem 
            { 
                Id = GetInt(r, "Id"), 
                Text = GetStr(r, "Text"), 
                NextPageId = GetInt(r, "NextPageId"), 
                VerifiedBuild = GetInt(r, "VerifiedBuild") 
            };
            await LoadLocaleAsync(pageId);
            LoadToUI();
            
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == pageId)
                {
                    lstItems.SelectedIndex = i;
                    lstItems.ScrollIntoView(_items[i]);
                    break;
                }
            }
        }
        else
        {
            System.Windows.MessageBox.Show($"未找到 ID 为 {pageId} 的页面文本");
        }
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM page_text WHERE Id = @id", new[] { new MySqlParameter("@id", _currentItem.Id) });
            var q = cd.Rows.Count > 0 ? "UPDATE page_text SET Text = @t, NextPageId = @n, VerifiedBuild = @v WHERE Id = @id" : "INSERT INTO page_text (Id, Text, NextPageId, VerifiedBuild) VALUES (@id, @t, @n, @v)";
            await DatabaseService.ExecuteNonQueryAsync(q, new[] { new MySqlParameter("@id", _currentItem.Id), new MySqlParameter("@t", _currentItem.Text), new MySqlParameter("@n", _currentItem.NextPageId), new MySqlParameter("@v", _currentItem.VerifiedBuild) });
            System.Windows.MessageBox.Show("保存成功！");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        var sql = $"DELETE FROM page_text WHERE Id = {_currentItem.Id};\nINSERT INTO page_text (Id, Text, NextPageId, VerifiedBuild) VALUES ({_currentItem.Id}, '{_currentItem.Text.Replace("'", "''")}', {_currentItem.NextPageId}, {_currentItem.VerifiedBuild});\n";
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sql);
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class PageTextItem
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string TextLocale { get; set; } = string.Empty;
    public int NextPageId { get; set; }
    public int VerifiedBuild { get; set; }
    public string TextPreview => string.IsNullOrEmpty(Text) ? "" : (Text.Length > 40 ? Text.Substring(0, 40) + "..." : Text);
}
