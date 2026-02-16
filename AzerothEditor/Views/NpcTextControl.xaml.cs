using System.Windows.Controls;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;
using System.Text;

namespace AzerothEditor.Views;

public partial class NpcTextControl : UserControl
{
    private ObservableCollection<NpcTextItem> _items = new();
    private NpcTextItem? _currentItem;
    private int _currentPage = 0;
    private const int PageSize = 100;
    private bool _hasMoreData = false;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";

    public NpcTextControl() { InitializeComponent(); lstItems.ItemsSource = _items; }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e) { _currentItem = new NpcTextItem(); LoadToUI(); }
    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage = 0; _lastSearchText = txtSearch.Text.Trim(); _items.Clear(); await LoadAsync(); }
    private async void BtnLoadMore_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage++; await LoadAsync(); }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        try
        {
            var offset = _currentPage * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT * FROM npc_text ORDER BY Id LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT * FROM npc_text WHERE Id LIKE @s OR Text00 LIKE @s OR Text01 LIKE @s OR Text02 LIKE @s OR Text03 LIKE @s ORDER BY Id LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _items.Add(LoadFromRow(r));
            _hasMoreData = dt.Rows.Count == PageSize; btnLoadMore.Visibility = _hasMoreData ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        }
        catch { }
    }

    private NpcTextItem LoadFromRow(DataRow r)
    {
        return new NpcTextItem { Id = GetInt(r, "Id"), Text00 = GetStr(r, "Text00"), Text01 = GetStr(r, "Text01"), Text02 = GetStr(r, "Text02"), Text03 = GetStr(r, "Text03"), Text04 = GetStr(r, "Text04"), Text05 = GetStr(r, "Text05"), Text06 = GetStr(r, "Text06"), Text07 = GetStr(r, "Text07"), Lang0 = GetInt(r, "Lang0"), Lang1 = GetInt(r, "Lang1"), Lang2 = GetInt(r, "Lang2"), Lang3 = GetInt(r, "Lang3"), Lang4 = GetInt(r, "Lang4"), Lang5 = GetInt(r, "Lang5"), Lang6 = GetInt(r, "Lang6"), Lang7 = GetInt(r, "Lang7"), Probability0 = GetFloat(r, "Probability0"), Probability1 = GetFloat(r, "Probability1"), Probability2 = GetFloat(r, "Probability2"), Probability3 = GetFloat(r, "Probability3"), Probability4 = GetFloat(r, "Probability4"), Probability5 = GetFloat(r, "Probability5"), Probability6 = GetFloat(r, "Probability6"), Probability7 = GetFloat(r, "Probability7"), Em00 = GetInt(r, "Em00"), Em01 = GetInt(r, "Em01"), Em02 = GetInt(r, "Em02"), Em03 = GetInt(r, "Em03"), Em04 = GetInt(r, "Em04"), Em05 = GetInt(r, "Em05"), Em06 = GetInt(r, "Em06"), Em07 = GetInt(r, "Em07"), Em08 = GetInt(r, "Em08"), Em09 = GetInt(r, "Em09"), Em10 = GetInt(r, "Em10"), Em11 = GetInt(r, "Em11"), Em12 = GetInt(r, "Em12"), Em13 = GetInt(r, "Em13"), Em14 = GetInt(r, "Em14"), Em15 = GetInt(r, "Em15"), Em16 = GetInt(r, "Em16"), Em17 = GetInt(r, "Em17"), Em18 = GetInt(r, "Em18"), Em19 = GetInt(r, "Em19"), Em20 = GetInt(r, "Em20"), Em21 = GetInt(r, "Em21"), Em22 = GetInt(r, "Em22"), Em23 = GetInt(r, "Em23") };
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is NpcTextItem item) { var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM npc_text WHERE Id = @id", new[] { new MySqlParameter("@id", item.Id) });
            if (dt.Rows.Count > 0) { _currentItem = LoadFromRow(dt.Rows[0]); await LoadLocaleAsync(item.Id); LoadToUI(); } }
    }

    private async System.Threading.Tasks.Task LoadLocaleAsync(int id)
    {
        if (_currentItem == null) return;
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync($"SELECT * FROM npc_text_locale WHERE Id = @id AND locale = @locale", new[] { new MySqlParameter("@id", id), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                _currentItem.Text00Locale = GetStr(r, "Text00"); _currentItem.Text01Locale = GetStr(r, "Text01");
                _currentItem.Text02Locale = GetStr(r, "Text02"); _currentItem.Text03Locale = GetStr(r, "Text03");
            }
            else { _currentItem.Text00Locale = ""; _currentItem.Text01Locale = ""; _currentItem.Text02Locale = ""; _currentItem.Text03Locale = ""; }
        }
        catch { _currentItem.Text00Locale = ""; _currentItem.Text01Locale = ""; _currentItem.Text02Locale = ""; _currentItem.Text03Locale = ""; }
    }

    private void LoadToUI()
    {
        if (_currentItem == null) return;
        txtId.Text = _currentItem.Id.ToString();
        txtText00.Text = _currentItem.Text00; txtText01.Text = _currentItem.Text01; txtText02.Text = _currentItem.Text02; txtText03.Text = _currentItem.Text03;
        txtText00Locale.Text = _currentItem.Text00Locale; txtText01Locale.Text = _currentItem.Text01Locale;
        txtText02Locale.Text = _currentItem.Text02Locale; txtText03Locale.Text = _currentItem.Text03Locale;
        txtText04.Text = _currentItem.Text04; txtText05.Text = _currentItem.Text05; txtText06.Text = _currentItem.Text06; txtText07.Text = _currentItem.Text07;
        txtLang0.Text = _currentItem.Lang0.ToString(); txtLang1.Text = _currentItem.Lang1.ToString(); txtLang2.Text = _currentItem.Lang2.ToString(); txtLang3.Text = _currentItem.Lang3.ToString();
        txtLang4.Text = _currentItem.Lang4.ToString(); txtLang5.Text = _currentItem.Lang5.ToString(); txtLang6.Text = _currentItem.Lang6.ToString(); txtLang7.Text = _currentItem.Lang7.ToString();
        txtProb0.Text = _currentItem.Probability0.ToString(); txtProb1.Text = _currentItem.Probability1.ToString(); txtProb2.Text = _currentItem.Probability2.ToString(); txtProb3.Text = _currentItem.Probability3.ToString();
        txtProb4.Text = _currentItem.Probability4.ToString(); txtProb5.Text = _currentItem.Probability5.ToString(); txtProb6.Text = _currentItem.Probability6.ToString(); txtProb7.Text = _currentItem.Probability7.ToString();
        txtEm00.Text = _currentItem.Em00.ToString(); txtEm01.Text = _currentItem.Em01.ToString(); txtEm02.Text = _currentItem.Em02.ToString();
        txtEm03.Text = _currentItem.Em03.ToString(); txtEm04.Text = _currentItem.Em04.ToString(); txtEm05.Text = _currentItem.Em05.ToString();
        txtEm06.Text = _currentItem.Em06.ToString(); txtEm07.Text = _currentItem.Em07.ToString(); txtEm08.Text = _currentItem.Em08.ToString();
        txtEm09.Text = _currentItem.Em09.ToString(); txtEm10.Text = _currentItem.Em10.ToString(); txtEm11.Text = _currentItem.Em11.ToString();
    }

    private void SaveFromUI()
    {
        if (_currentItem == null) return;
        _currentItem.Id = int.TryParse(txtId.Text, out var id) ? id : 0;
        _currentItem.Text00 = txtText00.Text; _currentItem.Text01 = txtText01.Text; _currentItem.Text02 = txtText02.Text; _currentItem.Text03 = txtText03.Text;
        _currentItem.Text04 = txtText04.Text; _currentItem.Text05 = txtText05.Text; _currentItem.Text06 = txtText06.Text; _currentItem.Text07 = txtText07.Text;
        _currentItem.Lang0 = int.TryParse(txtLang0.Text, out var l0) ? l0 : 0; _currentItem.Lang1 = int.TryParse(txtLang1.Text, out var l1) ? l1 : 0;
        _currentItem.Lang2 = int.TryParse(txtLang2.Text, out var l2) ? l2 : 0; _currentItem.Lang3 = int.TryParse(txtLang3.Text, out var l3) ? l3 : 0;
        _currentItem.Lang4 = int.TryParse(txtLang4.Text, out var l4) ? l4 : 0; _currentItem.Lang5 = int.TryParse(txtLang5.Text, out var l5) ? l5 : 0;
        _currentItem.Lang6 = int.TryParse(txtLang6.Text, out var l6) ? l6 : 0; _currentItem.Lang7 = int.TryParse(txtLang7.Text, out var l7) ? l7 : 0;
        _currentItem.Probability0 = float.TryParse(txtProb0.Text, out var p0) ? p0 : 0; _currentItem.Probability1 = float.TryParse(txtProb1.Text, out var p1) ? p1 : 0;
        _currentItem.Probability2 = float.TryParse(txtProb2.Text, out var p2) ? p2 : 0; _currentItem.Probability3 = float.TryParse(txtProb3.Text, out var p3) ? p3 : 0;
        _currentItem.Probability4 = float.TryParse(txtProb4.Text, out var p4) ? p4 : 0; _currentItem.Probability5 = float.TryParse(txtProb5.Text, out var p5) ? p5 : 0;
        _currentItem.Probability6 = float.TryParse(txtProb6.Text, out var p6) ? p6 : 0; _currentItem.Probability7 = float.TryParse(txtProb7.Text, out var p7) ? p7 : 0;
        _currentItem.Em00 = int.TryParse(txtEm00.Text, out var e0) ? e0 : 0; _currentItem.Em01 = int.TryParse(txtEm01.Text, out var e1) ? e1 : 0; _currentItem.Em02 = int.TryParse(txtEm02.Text, out var e2) ? e2 : 0;
        _currentItem.Em03 = int.TryParse(txtEm03.Text, out var e3) ? e3 : 0; _currentItem.Em04 = int.TryParse(txtEm04.Text, out var e4) ? e4 : 0; _currentItem.Em05 = int.TryParse(txtEm05.Text, out var e5) ? e5 : 0;
        _currentItem.Em06 = int.TryParse(txtEm06.Text, out var e6) ? e6 : 0; _currentItem.Em07 = int.TryParse(txtEm07.Text, out var e7) ? e7 : 0; _currentItem.Em08 = int.TryParse(txtEm08.Text, out var e8) ? e8 : 0;
        _currentItem.Em09 = int.TryParse(txtEm09.Text, out var e9) ? e9 : 0; _currentItem.Em10 = int.TryParse(txtEm10.Text, out var e10) ? e10 : 0; _currentItem.Em11 = int.TryParse(txtEm11.Text, out var e11) ? e11 : 0;
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        try { var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM npc_text WHERE Id = @id", new[] { new MySqlParameter("@id", _currentItem.Id) });
            var q = cd.Rows.Count > 0 ? BuildUpdateQuery() : BuildInsertQuery();
            await DatabaseService.ExecuteNonQueryAsync(q, BuildParameters());
            System.Windows.MessageBox.Show("保存成功！");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private string BuildUpdateQuery() => "UPDATE npc_text SET Text00=@t00,Text01=@t01,Text02=@t02,Text03=@t03,Text04=@t04,Text05=@t05,Text06=@t06,Text07=@t07,Lang0=@l0,Lang1=@l1,Lang2=@l2,Lang3=@l3,Lang4=@l4,Lang5=@l5,Lang6=@l6,Lang7=@l7,Probability0=@p0,Probability1=@p1,Probability2=@p2,Probability3=@p3,Probability4=@p4,Probability5=@p5,Probability6=@p6,Probability7=@p7,Em00=@e00,Em01=@e01,Em02=@e02,Em03=@e03,Em04=@e04,Em05=@e05,Em06=@e06,Em07=@e07,Em08=@e08,Em09=@e09,Em10=@e10,Em11=@e11,Em12=@e12,Em13=@e13,Em14=@e14,Em15=@e15,Em16=@e16,Em17=@e17,Em18=@e18,Em19=@e19,Em20=@e20,Em21=@e21,Em22=@e22,Em23=@e23 WHERE Id=@id";
    private string BuildInsertQuery() => "INSERT INTO npc_text (Id,Text00,Text01,Text02,Text03,Text04,Text05,Text06,Text07,Lang0,Lang1,Lang2,Lang3,Lang4,Lang5,Lang6,Lang7,Probability0,Probability1,Probability2,Probability3,Probability4,Probability5,Probability6,Probability7,Em00,Em01,Em02,Em03,Em04,Em05,Em06,Em07,Em08,Em09,Em10,Em11,Em12,Em13,Em14,Em15,Em16,Em17,Em18,Em19,Em20,Em21,Em22,Em23) VALUES (@id,@t00,@t01,@t02,@t03,@t04,@t05,@t06,@t07,@l0,@l1,@l2,@l3,@l4,@l5,@l6,@l7,@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@e00,@e01,@e02,@e03,@e04,@e05,@e06,@e07,@e08,@e09,@e10,@e11,@e12,@e13,@e14,@e15,@e16,@e17,@e18,@e19,@e20,@e21,@e22,@e23)";
    private MySqlParameter[] BuildParameters() => new[] { new MySqlParameter("@id", _currentItem!.Id), new MySqlParameter("@t00", _currentItem.Text00), new MySqlParameter("@t01", _currentItem.Text01), new MySqlParameter("@t02", _currentItem.Text02), new MySqlParameter("@t03", _currentItem.Text03), new MySqlParameter("@t04", _currentItem.Text04), new MySqlParameter("@t05", _currentItem.Text05), new MySqlParameter("@t06", _currentItem.Text06), new MySqlParameter("@t07", _currentItem.Text07), new MySqlParameter("@l0", _currentItem.Lang0), new MySqlParameter("@l1", _currentItem.Lang1), new MySqlParameter("@l2", _currentItem.Lang2), new MySqlParameter("@l3", _currentItem.Lang3), new MySqlParameter("@l4", _currentItem.Lang4), new MySqlParameter("@l5", _currentItem.Lang5), new MySqlParameter("@l6", _currentItem.Lang6), new MySqlParameter("@l7", _currentItem.Lang7), new MySqlParameter("@p0", _currentItem.Probability0), new MySqlParameter("@p1", _currentItem.Probability1), new MySqlParameter("@p2", _currentItem.Probability2), new MySqlParameter("@p3", _currentItem.Probability3), new MySqlParameter("@p4", _currentItem.Probability4), new MySqlParameter("@p5", _currentItem.Probability5), new MySqlParameter("@p6", _currentItem.Probability6), new MySqlParameter("@p7", _currentItem.Probability7), new MySqlParameter("@e00", _currentItem.Em00), new MySqlParameter("@e01", _currentItem.Em01), new MySqlParameter("@e02", _currentItem.Em02), new MySqlParameter("@e03", _currentItem.Em03), new MySqlParameter("@e04", _currentItem.Em04), new MySqlParameter("@e05", _currentItem.Em05), new MySqlParameter("@e06", _currentItem.Em06), new MySqlParameter("@e07", _currentItem.Em07), new MySqlParameter("@e08", _currentItem.Em08), new MySqlParameter("@e09", _currentItem.Em09), new MySqlParameter("@e10", _currentItem.Em10), new MySqlParameter("@e11", _currentItem.Em11), new MySqlParameter("@e12", _currentItem.Em12), new MySqlParameter("@e13", _currentItem.Em13), new MySqlParameter("@e14", _currentItem.Em14), new MySqlParameter("@e15", _currentItem.Em15), new MySqlParameter("@e16", _currentItem.Em16), new MySqlParameter("@e17", _currentItem.Em17), new MySqlParameter("@e18", _currentItem.Em18), new MySqlParameter("@e19", _currentItem.Em19), new MySqlParameter("@e20", _currentItem.Em20), new MySqlParameter("@e21", _currentItem.Em21), new MySqlParameter("@e22", _currentItem.Em22), new MySqlParameter("@e23", _currentItem.Em23) };

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        var sb = new StringBuilder();
        sb.AppendLine($"DELETE FROM npc_text WHERE Id = {_currentItem.Id};");
        sb.AppendLine($"INSERT INTO npc_text (Id,Text00,Text01,Text02,Text03,Text04,Text05,Text06,Text07,Lang0,Lang1,Lang2,Lang3,Lang4,Lang5,Lang6,Lang7,Probability0,Probability1,Probability2,Probability3,Probability4,Probability5,Probability6,Probability7,Em00,Em01,Em02,Em03,Em04,Em05,Em06,Em07,Em08,Em09,Em10,Em11,Em12,Em13,Em14,Em15,Em16,Em17,Em18,Em19,Em20,Em21,Em22,Em23) VALUES");
        sb.AppendLine($"({_currentItem.Id},'{_currentItem.Text00.Replace("'","''")}','{_currentItem.Text01.Replace("'","''")}','{_currentItem.Text02.Replace("'","''")}','{_currentItem.Text03.Replace("'","''")}','{_currentItem.Text04.Replace("'","''")}','{_currentItem.Text05.Replace("'","''")}','{_currentItem.Text06.Replace("'","''")}','{_currentItem.Text07.Replace("'","''")}',{_currentItem.Lang0},{_currentItem.Lang1},{_currentItem.Lang2},{_currentItem.Lang3},{_currentItem.Lang4},{_currentItem.Lang5},{_currentItem.Lang6},{_currentItem.Lang7},{_currentItem.Probability0},{_currentItem.Probability1},{_currentItem.Probability2},{_currentItem.Probability3},{_currentItem.Probability4},{_currentItem.Probability5},{_currentItem.Probability6},{_currentItem.Probability7},{_currentItem.Em00},{_currentItem.Em01},{_currentItem.Em02},{_currentItem.Em03},{_currentItem.Em04},{_currentItem.Em05},{_currentItem.Em06},{_currentItem.Em07},{_currentItem.Em08},{_currentItem.Em09},{_currentItem.Em10},{_currentItem.Em11},{_currentItem.Em12},{_currentItem.Em13},{_currentItem.Em14},{_currentItem.Em15},{_currentItem.Em16},{_currentItem.Em17},{_currentItem.Em18},{_currentItem.Em19},{_currentItem.Em20},{_currentItem.Em21},{_currentItem.Em22},{_currentItem.Em23});");
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sb.ToString());
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private float GetFloat(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToSingle(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class NpcTextItem
{
    public int Id { get; set; }
    public string Text00 { get; set; } = string.Empty; public string Text01 { get; set; } = string.Empty;
    public string Text02 { get; set; } = string.Empty; public string Text03 { get; set; } = string.Empty;
    public string Text04 { get; set; } = string.Empty; public string Text05 { get; set; } = string.Empty;
    public string Text06 { get; set; } = string.Empty; public string Text07 { get; set; } = string.Empty;
    public string Text00Locale { get; set; } = string.Empty; public string Text01Locale { get; set; } = string.Empty;
    public string Text02Locale { get; set; } = string.Empty; public string Text03Locale { get; set; } = string.Empty;
    public int Lang0 { get; set; } public int Lang1 { get; set; } public int Lang2 { get; set; } public int Lang3 { get; set; }
    public int Lang4 { get; set; } public int Lang5 { get; set; } public int Lang6 { get; set; } public int Lang7 { get; set; }
    public float Probability0 { get; set; } public float Probability1 { get; set; } public float Probability2 { get; set; } public float Probability3 { get; set; }
    public float Probability4 { get; set; } public float Probability5 { get; set; } public float Probability6 { get; set; } public float Probability7 { get; set; }
    public int Em00 { get; set; } public int Em01 { get; set; } public int Em02 { get; set; }
    public int Em03 { get; set; } public int Em04 { get; set; } public int Em05 { get; set; }
    public int Em06 { get; set; } public int Em07 { get; set; } public int Em08 { get; set; }
    public int Em09 { get; set; } public int Em10 { get; set; } public int Em11 { get; set; }
    public int Em12 { get; set; } public int Em13 { get; set; } public int Em14 { get; set; }
    public int Em15 { get; set; } public int Em16 { get; set; } public int Em17 { get; set; }
    public int Em18 { get; set; } public int Em19 { get; set; } public int Em20 { get; set; }
    public int Em21 { get; set; } public int Em22 { get; set; } public int Em23 { get; set; }
    public string TextPreview => string.IsNullOrEmpty(Text00) ? (string.IsNullOrEmpty(Text01) ? $"ID:{Id}" : Text01) : Text00;
}
