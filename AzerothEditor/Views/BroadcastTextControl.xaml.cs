using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class BroadcastTextControl : UserControl
{
    private ObservableCollection<BroadcastTextItem> _items = new();
    private BroadcastTextItem? _currentItem;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";

    public BroadcastTextControl() { InitializeComponent(); lstItems.ItemsSource = _items; }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e) { _currentItem = new BroadcastTextItem(); LoadToUI(); }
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
                ? "SELECT COUNT(*) FROM broadcast_text"
                : "SELECT COUNT(*) FROM broadcast_text WHERE Id LIKE @s OR Text LIKE @s OR Text1 LIKE @s";
            var countParams = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT * FROM broadcast_text ORDER BY Id LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT * FROM broadcast_text WHERE Id LIKE @s OR Text LIKE @s OR Text1 LIKE @s ORDER BY Id LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _items.Add(new BroadcastTextItem { Id = GetInt(r, "Id"), LanguageId = GetInt(r, "LanguageId"), Text = GetStr(r, "Text"), Text1 = GetStr(r, "Text1"), EmoteId1 = GetInt(r, "EmoteId1"), EmoteId2 = GetInt(r, "EmoteId2"), EmoteId3 = GetInt(r, "EmoteId3"), EmoteDelay1 = GetInt(r, "EmoteDelay1"), EmoteDelay2 = GetInt(r, "EmoteDelay2"), EmoteDelay3 = GetInt(r, "EmoteDelay3"), SoundEntriesId = GetInt(r, "SoundEntriesId"), SoundEntriesId1 = GetInt(r, "SoundEntriesId1"), BroadcastTextId = GetInt(r, "BroadcastTextId"), ChatBubbleDuration = GetInt(r, "ChatBubbleDuration"), EmotesId = GetInt(r, "EmotesId"), VerifiedBuild = GetStr(r, "VerifiedBuild") });
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch { }
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is BroadcastTextItem item) { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM broadcast_text WHERE Id = @id", new[] { new MySqlParameter("@id", item.Id) });
            if (dt.Rows.Count > 0) { var r = dt.Rows[0]; _currentItem = new BroadcastTextItem { Id = GetInt(r, "Id"), LanguageId = GetInt(r, "LanguageId"), Text = GetStr(r, "Text"), Text1 = GetStr(r, "Text1"), EmoteId1 = GetInt(r, "EmoteId1"), EmoteId2 = GetInt(r, "EmoteId2"), EmoteId3 = GetInt(r, "EmoteId3"), EmoteDelay1 = GetInt(r, "EmoteDelay1"), EmoteDelay2 = GetInt(r, "EmoteDelay2"), EmoteDelay3 = GetInt(r, "EmoteDelay3"), SoundEntriesId = GetInt(r, "SoundEntriesId"), SoundEntriesId1 = GetInt(r, "SoundEntriesId1"), BroadcastTextId = GetInt(r, "BroadcastTextId"), ChatBubbleDuration = GetInt(r, "ChatBubbleDuration"), EmotesId = GetInt(r, "EmotesId"), VerifiedBuild = GetStr(r, "VerifiedBuild") }; LoadToUI(); } }
    }

    private void LoadToUI() { if (_currentItem == null) return; txtId.Text = _currentItem.Id.ToString(); txtLanguageId.Text = _currentItem.LanguageId.ToString(); txtText.Text = _currentItem.Text; txtText1.Text = _currentItem.Text1; txtEmoteId1.Text = _currentItem.EmoteId1.ToString(); txtEmoteId2.Text = _currentItem.EmoteId2.ToString(); txtEmoteId3.Text = _currentItem.EmoteId3.ToString(); txtEmoteDelay1.Text = _currentItem.EmoteDelay1.ToString(); txtEmoteDelay2.Text = _currentItem.EmoteDelay2.ToString(); txtEmoteDelay3.Text = _currentItem.EmoteDelay3.ToString(); txtSoundEntriesId.Text = _currentItem.SoundEntriesId.ToString(); txtSoundEntriesId1.Text = _currentItem.SoundEntriesId1.ToString(); txtBroadcastTextId.Text = _currentItem.BroadcastTextId.ToString(); txtChatBubbleDuration.Text = _currentItem.ChatBubbleDuration.ToString(); txtEmotesId.Text = _currentItem.EmotesId.ToString(); txtVerifiedBuild.Text = _currentItem.VerifiedBuild; }
    private void SaveFromUI() { if (_currentItem == null) return; _currentItem.Id = int.TryParse(txtId.Text, out var id) ? id : 0; _currentItem.LanguageId = int.TryParse(txtLanguageId.Text, out var l) ? l : 0; _currentItem.Text = txtText.Text; _currentItem.Text1 = txtText1.Text; _currentItem.EmoteId1 = int.TryParse(txtEmoteId1.Text, out var e1) ? e1 : 0; _currentItem.EmoteId2 = int.TryParse(txtEmoteId2.Text, out var e2) ? e2 : 0; _currentItem.EmoteId3 = int.TryParse(txtEmoteId3.Text, out var e3) ? e3 : 0; _currentItem.EmoteDelay1 = int.TryParse(txtEmoteDelay1.Text, out var d1) ? d1 : 0; _currentItem.EmoteDelay2 = int.TryParse(txtEmoteDelay2.Text, out var d2) ? d2 : 0; _currentItem.EmoteDelay3 = int.TryParse(txtEmoteDelay3.Text, out var d3) ? d3 : 0; _currentItem.SoundEntriesId = int.TryParse(txtSoundEntriesId.Text, out var s1) ? s1 : 0; _currentItem.SoundEntriesId1 = int.TryParse(txtSoundEntriesId1.Text, out var s2) ? s2 : 0; _currentItem.BroadcastTextId = int.TryParse(txtBroadcastTextId.Text, out var b) ? b : 0; _currentItem.ChatBubbleDuration = int.TryParse(txtChatBubbleDuration.Text, out var c) ? c : 0; _currentItem.EmotesId = int.TryParse(txtEmotesId.Text, out var em) ? em : 0; _currentItem.VerifiedBuild = txtVerifiedBuild.Text; }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM broadcast_text WHERE Id = @id", new[] { new MySqlParameter("@id", _currentItem.Id) });
            var q = cd.Rows.Count > 0 ? "UPDATE broadcast_text SET LanguageId = @l, Text = @t, Text1 = @t1, EmoteId1 = @e1, EmoteId2 = @e2, EmoteId3 = @e3, EmoteDelay1 = @d1, EmoteDelay2 = @d2, EmoteDelay3 = @d3, SoundEntriesId = @s1, SoundEntriesId1 = @s2, BroadcastTextId = @b, ChatBubbleDuration = @c, EmotesId = @em, VerifiedBuild = @v WHERE Id = @id" : "INSERT INTO broadcast_text (Id, LanguageId, Text, Text1, EmoteId1, EmoteId2, EmoteId3, EmoteDelay1, EmoteDelay2, EmoteDelay3, SoundEntriesId, SoundEntriesId1, BroadcastTextId, ChatBubbleDuration, EmotesId, VerifiedBuild) VALUES (@id, @l, @t, @t1, @e1, @e2, @e3, @d1, @d2, @d3, @s1, @s2, @b, @c, @em, @v)";
            await DatabaseService.ExecuteNonQueryAsync(q, new[] { new MySqlParameter("@id", _currentItem.Id), new MySqlParameter("@l", _currentItem.LanguageId), new MySqlParameter("@t", _currentItem.Text), new MySqlParameter("@t1", _currentItem.Text1), new MySqlParameter("@e1", _currentItem.EmoteId1), new MySqlParameter("@e2", _currentItem.EmoteId2), new MySqlParameter("@e3", _currentItem.EmoteId3), new MySqlParameter("@d1", _currentItem.EmoteDelay1), new MySqlParameter("@d2", _currentItem.EmoteDelay2), new MySqlParameter("@d3", _currentItem.EmoteDelay3), new MySqlParameter("@s1", _currentItem.SoundEntriesId), new MySqlParameter("@s2", _currentItem.SoundEntriesId1), new MySqlParameter("@b", _currentItem.BroadcastTextId), new MySqlParameter("@c", _currentItem.ChatBubbleDuration), new MySqlParameter("@em", _currentItem.EmotesId), new MySqlParameter("@v", _currentItem.VerifiedBuild) });
            System.Windows.MessageBox.Show("保存成功！");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        var sql = $"DELETE FROM broadcast_text WHERE Id = {_currentItem.Id};\nINSERT INTO broadcast_text (Id, LanguageId, Text, Text1, EmoteId1, EmoteId2, EmoteId3, EmoteDelay1, EmoteDelay2, EmoteDelay3, SoundEntriesId, SoundEntriesId1, BroadcastTextId, ChatBubbleDuration, EmotesId, VerifiedBuild) VALUES ({_currentItem.Id}, {_currentItem.LanguageId}, '{_currentItem.Text.Replace("'", "''")}', '{_currentItem.Text1.Replace("'", "''")}', {_currentItem.EmoteId1}, {_currentItem.EmoteId2}, {_currentItem.EmoteId3}, {_currentItem.EmoteDelay1}, {_currentItem.EmoteDelay2}, {_currentItem.EmoteDelay3}, {_currentItem.SoundEntriesId}, {_currentItem.SoundEntriesId1}, {_currentItem.BroadcastTextId}, {_currentItem.ChatBubbleDuration}, {_currentItem.EmotesId}, '{_currentItem.VerifiedBuild}');\n";
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sql);
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class BroadcastTextItem
{
    public int Id { get; set; }
    public int LanguageId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Text1 { get; set; } = string.Empty;
    public int EmoteId1 { get; set; }
    public int EmoteId2 { get; set; }
    public int EmoteId3 { get; set; }
    public int EmoteDelay1 { get; set; }
    public int EmoteDelay2 { get; set; }
    public int EmoteDelay3 { get; set; }
    public int SoundEntriesId { get; set; }
    public int SoundEntriesId1 { get; set; }
    public int BroadcastTextId { get; set; }
    public int ChatBubbleDuration { get; set; }
    public int EmotesId { get; set; }
    public string VerifiedBuild { get; set; } = string.Empty;
    public string TextPreview => string.IsNullOrEmpty(Text) ? Text1 : (Text.Length > 30 ? Text.Substring(0, 30) + "..." : Text);
}
