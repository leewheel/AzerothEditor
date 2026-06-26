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
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";

    public NpcTextControl() { InitializeComponent(); lstItems.ItemsSource = _items; }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e) { _currentItem = new NpcTextItem(); LoadToUI(); }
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
                ? "SELECT COUNT(*) FROM npc_text"
                : "SELECT COUNT(*) FROM npc_text WHERE ID LIKE @s OR text0_0 LIKE @s OR text0_1 LIKE @s";
            var countParams = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT * FROM npc_text ORDER BY ID LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT * FROM npc_text WHERE ID LIKE @s OR text0_0 LIKE @s OR text0_1 LIKE @s ORDER BY ID LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _items.Add(LoadFromRow(r));
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch { }
    }

    private NpcTextItem LoadFromRow(DataRow r)
    {
        return new NpcTextItem
        {
            Id = GetInt(r, "ID"),
            Text0_0 = GetStr(r, "text0_0"), Text0_1 = GetStr(r, "text0_1"),
            Text1_0 = GetStr(r, "text1_0"), Text1_1 = GetStr(r, "text1_1"),
            Text2_0 = GetStr(r, "text2_0"), Text2_1 = GetStr(r, "text2_1"),
            Text3_0 = GetStr(r, "text3_0"), Text3_1 = GetStr(r, "text3_1"),
            Text4_0 = GetStr(r, "text4_0"), Text4_1 = GetStr(r, "text4_1"),
            Text5_0 = GetStr(r, "text5_0"), Text5_1 = GetStr(r, "text5_1"),
            Text6_0 = GetStr(r, "text6_0"), Text6_1 = GetStr(r, "text6_1"),
            Text7_0 = GetStr(r, "text7_0"), Text7_1 = GetStr(r, "text7_1"),
            Lang0 = GetInt(r, "lang0"), Lang1 = GetInt(r, "lang1"),
            Lang2 = GetInt(r, "lang2"), Lang3 = GetInt(r, "lang3"),
            Lang4 = GetInt(r, "lang4"), Lang5 = GetInt(r, "lang5"),
            Lang6 = GetInt(r, "lang6"), Lang7 = GetInt(r, "lang7"),
            Probability0 = GetFloat(r, "Probability0"), Probability1 = GetFloat(r, "Probability1"),
            Probability2 = GetFloat(r, "Probability2"), Probability3 = GetFloat(r, "Probability3"),
            Probability4 = GetFloat(r, "Probability4"), Probability5 = GetFloat(r, "Probability5"),
            Probability6 = GetFloat(r, "Probability6"), Probability7 = GetFloat(r, "Probability7")
        };
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is NpcTextItem item)
        {
            var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM npc_text WHERE ID = @id", new[] { new MySqlParameter("@id", item.Id) });
            if (dt.Rows.Count > 0)
            {
                _currentItem = LoadFromRow(dt.Rows[0]);
                await LoadLocaleAsync(item.Id);
                LoadToUI();
            }
        }
    }

    private async System.Threading.Tasks.Task LoadLocaleAsync(int id)
    {
        if (_currentItem == null) return;
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(
                "SELECT * FROM npc_text_locale WHERE ID = @id AND locale = @locale", 
                new[] { new MySqlParameter("@id", id), new MySqlParameter("@locale", LOCALE) });
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                _currentItem.Text0_0Cn = GetStr(r, "Text0_0");
                _currentItem.Text0_1Cn = GetStr(r, "Text0_1");
                _currentItem.Text1_0Cn = GetStr(r, "Text1_0");
                _currentItem.Text1_1Cn = GetStr(r, "Text1_1");
                _currentItem.Text2_0Cn = GetStr(r, "Text2_0");
                _currentItem.Text2_1Cn = GetStr(r, "Text2_1");
                _currentItem.Text3_0Cn = GetStr(r, "Text3_0");
                _currentItem.Text3_1Cn = GetStr(r, "Text3_1");
                _currentItem.Text4_0Cn = GetStr(r, "Text4_0");
                _currentItem.Text4_1Cn = GetStr(r, "Text4_1");
                _currentItem.Text5_0Cn = GetStr(r, "Text5_0");
                _currentItem.Text5_1Cn = GetStr(r, "Text5_1");
                _currentItem.Text6_0Cn = GetStr(r, "Text6_0");
                _currentItem.Text6_1Cn = GetStr(r, "Text6_1");
                _currentItem.Text7_0Cn = GetStr(r, "Text7_0");
                _currentItem.Text7_1Cn = GetStr(r, "Text7_1");
            }
            else
            {
                ClearLocale();
            }
        }
        catch
        {
            ClearLocale();
        }
    }

    private void ClearLocale()
    {
        if (_currentItem == null) return;
        _currentItem.Text0_0Cn = ""; _currentItem.Text0_1Cn = "";
        _currentItem.Text1_0Cn = ""; _currentItem.Text1_1Cn = "";
        _currentItem.Text2_0Cn = ""; _currentItem.Text2_1Cn = "";
        _currentItem.Text3_0Cn = ""; _currentItem.Text3_1Cn = "";
        _currentItem.Text4_0Cn = ""; _currentItem.Text4_1Cn = "";
        _currentItem.Text5_0Cn = ""; _currentItem.Text5_1Cn = "";
        _currentItem.Text6_0Cn = ""; _currentItem.Text6_1Cn = "";
        _currentItem.Text7_0Cn = ""; _currentItem.Text7_1Cn = "";
    }

    private void LoadToUI()
    {
        if (_currentItem == null) return;
        txtId.Text = _currentItem.Id.ToString();
        
        txtText00.Text = _currentItem.Text0_0; txtText00Cn.Text = _currentItem.Text0_0Cn;
        txtText01.Text = _currentItem.Text0_1; txtText01Cn.Text = _currentItem.Text0_1Cn;
        txtText10.Text = _currentItem.Text1_0; txtText10Cn.Text = _currentItem.Text1_0Cn;
        txtText11.Text = _currentItem.Text1_1; txtText11Cn.Text = _currentItem.Text1_1Cn;
        txtText20.Text = _currentItem.Text2_0; txtText20Cn.Text = _currentItem.Text2_0Cn;
        txtText21.Text = _currentItem.Text2_1; txtText21Cn.Text = _currentItem.Text2_1Cn;
        txtText30.Text = _currentItem.Text3_0; txtText30Cn.Text = _currentItem.Text3_0Cn;
        txtText31.Text = _currentItem.Text3_1; txtText31Cn.Text = _currentItem.Text3_1Cn;
        txtText40.Text = _currentItem.Text4_0; txtText40Cn.Text = _currentItem.Text4_0Cn;
        txtText41.Text = _currentItem.Text4_1; txtText41Cn.Text = _currentItem.Text4_1Cn;
        txtText50.Text = _currentItem.Text5_0; txtText50Cn.Text = _currentItem.Text5_0Cn;
        txtText51.Text = _currentItem.Text5_1; txtText51Cn.Text = _currentItem.Text5_1Cn;
        txtText60.Text = _currentItem.Text6_0; txtText60Cn.Text = _currentItem.Text6_0Cn;
        txtText61.Text = _currentItem.Text6_1; txtText61Cn.Text = _currentItem.Text6_1Cn;
        txtText70.Text = _currentItem.Text7_0; txtText70Cn.Text = _currentItem.Text7_0Cn;
        txtText71.Text = _currentItem.Text7_1; txtText71Cn.Text = _currentItem.Text7_1Cn;
        
        txtLang0.Text = _currentItem.Lang0.ToString(); txtLang1.Text = _currentItem.Lang1.ToString();
        txtLang2.Text = _currentItem.Lang2.ToString(); txtLang3.Text = _currentItem.Lang3.ToString();
        txtLang4.Text = _currentItem.Lang4.ToString(); txtLang5.Text = _currentItem.Lang5.ToString();
        txtLang6.Text = _currentItem.Lang6.ToString(); txtLang7.Text = _currentItem.Lang7.ToString();
        
        txtProb0.Text = _currentItem.Probability0.ToString(); txtProb1.Text = _currentItem.Probability1.ToString();
        txtProb2.Text = _currentItem.Probability2.ToString(); txtProb3.Text = _currentItem.Probability3.ToString();
        txtProb4.Text = _currentItem.Probability4.ToString(); txtProb5.Text = _currentItem.Probability5.ToString();
        txtProb6.Text = _currentItem.Probability6.ToString(); txtProb7.Text = _currentItem.Probability7.ToString();
    }

    private void SaveFromUI()
    {
        if (_currentItem == null) return;
        _currentItem.Id = int.TryParse(txtId.Text, out var id) ? id : 0;
        
        _currentItem.Text0_0 = txtText00.Text; _currentItem.Text0_0Cn = txtText00Cn.Text;
        _currentItem.Text0_1 = txtText01.Text; _currentItem.Text0_1Cn = txtText01Cn.Text;
        _currentItem.Text1_0 = txtText10.Text; _currentItem.Text1_0Cn = txtText10Cn.Text;
        _currentItem.Text1_1 = txtText11.Text; _currentItem.Text1_1Cn = txtText11Cn.Text;
        _currentItem.Text2_0 = txtText20.Text; _currentItem.Text2_0Cn = txtText20Cn.Text;
        _currentItem.Text2_1 = txtText21.Text; _currentItem.Text2_1Cn = txtText21Cn.Text;
        _currentItem.Text3_0 = txtText30.Text; _currentItem.Text3_0Cn = txtText30Cn.Text;
        _currentItem.Text3_1 = txtText31.Text; _currentItem.Text3_1Cn = txtText31Cn.Text;
        _currentItem.Text4_0 = txtText40.Text; _currentItem.Text4_0Cn = txtText40Cn.Text;
        _currentItem.Text4_1 = txtText41.Text; _currentItem.Text4_1Cn = txtText41Cn.Text;
        _currentItem.Text5_0 = txtText50.Text; _currentItem.Text5_0Cn = txtText50Cn.Text;
        _currentItem.Text5_1 = txtText51.Text; _currentItem.Text5_1Cn = txtText51Cn.Text;
        _currentItem.Text6_0 = txtText60.Text; _currentItem.Text6_0Cn = txtText60Cn.Text;
        _currentItem.Text6_1 = txtText61.Text; _currentItem.Text6_1Cn = txtText61Cn.Text;
        _currentItem.Text7_0 = txtText70.Text; _currentItem.Text7_0Cn = txtText70Cn.Text;
        _currentItem.Text7_1 = txtText71.Text; _currentItem.Text7_1Cn = txtText71Cn.Text;
        
        _currentItem.Lang0 = int.TryParse(txtLang0.Text, out var l0) ? l0 : 0;
        _currentItem.Lang1 = int.TryParse(txtLang1.Text, out var l1) ? l1 : 0;
        _currentItem.Lang2 = int.TryParse(txtLang2.Text, out var l2) ? l2 : 0;
        _currentItem.Lang3 = int.TryParse(txtLang3.Text, out var l3) ? l3 : 0;
        _currentItem.Lang4 = int.TryParse(txtLang4.Text, out var l4) ? l4 : 0;
        _currentItem.Lang5 = int.TryParse(txtLang5.Text, out var l5) ? l5 : 0;
        _currentItem.Lang6 = int.TryParse(txtLang6.Text, out var l6) ? l6 : 0;
        _currentItem.Lang7 = int.TryParse(txtLang7.Text, out var l7) ? l7 : 0;
        
        _currentItem.Probability0 = float.TryParse(txtProb0.Text, out var p0) ? p0 : 0;
        _currentItem.Probability1 = float.TryParse(txtProb1.Text, out var p1) ? p1 : 0;
        _currentItem.Probability2 = float.TryParse(txtProb2.Text, out var p2) ? p2 : 0;
        _currentItem.Probability3 = float.TryParse(txtProb3.Text, out var p3) ? p3 : 0;
        _currentItem.Probability4 = float.TryParse(txtProb4.Text, out var p4) ? p4 : 0;
        _currentItem.Probability5 = float.TryParse(txtProb5.Text, out var p5) ? p5 : 0;
        _currentItem.Probability6 = float.TryParse(txtProb6.Text, out var p6) ? p6 : 0;
        _currentItem.Probability7 = float.TryParse(txtProb7.Text, out var p7) ? p7 : 0;
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        try
        {
            var cd = await DatabaseService.ExecuteQueryAsync("SELECT 1 FROM npc_text WHERE ID = @id", new[] { new MySqlParameter("@id", _currentItem.Id) });
            var q = cd.Rows.Count > 0 ? BuildUpdateQuery() : BuildInsertQuery();
            await DatabaseService.ExecuteNonQueryAsync(q, BuildParameters());
            
            await SaveLocaleAsync();
            
            System.Windows.MessageBox.Show("保存成功！");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}"); }
    }

    private async System.Threading.Tasks.Task SaveLocaleAsync()
    {
        if (_currentItem == null) return;
        
        var hasLocale = await DatabaseService.ExecuteScalarAsync(
            "SELECT COUNT(*) FROM npc_text_locale WHERE ID = @id AND locale = @locale",
            new[] { new MySqlParameter("@id", _currentItem.Id), new MySqlParameter("@locale", LOCALE) });
        
        var count = Convert.ToInt32(hasLocale);
        var localeQuery = count > 0
            ? @"UPDATE npc_text_locale SET 
                Text0_0=@t00,Text0_1=@t01,Text1_0=@t10,Text1_1=@t11,
                Text2_0=@t20,Text2_1=@t21,Text3_0=@t30,Text3_1=@t31,
                Text4_0=@t40,Text4_1=@t41,Text5_0=@t50,Text5_1=@t51,
                Text6_0=@t60,Text6_1=@t61,Text7_0=@t70,Text7_1=@t71 
                WHERE ID=@id AND locale=@locale"
            : @"INSERT INTO npc_text_locale (ID,locale,
                Text0_0,Text0_1,Text1_0,Text1_1,Text2_0,Text2_1,Text3_0,Text3_1,
                Text4_0,Text4_1,Text5_0,Text5_1,Text6_0,Text6_1,Text7_0,Text7_1) 
                VALUES (@id,@locale,@t00,@t01,@t10,@t11,@t20,@t21,@t30,@t31,
                @t40,@t41,@t50,@t51,@t60,@t61,@t70,@t71)";
        
        await DatabaseService.ExecuteNonQueryAsync(localeQuery, new[]
        {
            new MySqlParameter("@id", _currentItem.Id),
            new MySqlParameter("@locale", LOCALE),
            new MySqlParameter("@t00", _currentItem.Text0_0Cn), new MySqlParameter("@t01", _currentItem.Text0_1Cn),
            new MySqlParameter("@t10", _currentItem.Text1_0Cn), new MySqlParameter("@t11", _currentItem.Text1_1Cn),
            new MySqlParameter("@t20", _currentItem.Text2_0Cn), new MySqlParameter("@t21", _currentItem.Text2_1Cn),
            new MySqlParameter("@t30", _currentItem.Text3_0Cn), new MySqlParameter("@t31", _currentItem.Text3_1Cn),
            new MySqlParameter("@t40", _currentItem.Text4_0Cn), new MySqlParameter("@t41", _currentItem.Text4_1Cn),
            new MySqlParameter("@t50", _currentItem.Text5_0Cn), new MySqlParameter("@t51", _currentItem.Text5_1Cn),
            new MySqlParameter("@t60", _currentItem.Text6_0Cn), new MySqlParameter("@t61", _currentItem.Text6_1Cn),
            new MySqlParameter("@t70", _currentItem.Text7_0Cn), new MySqlParameter("@t71", _currentItem.Text7_1Cn)
        });
    }

    private string BuildUpdateQuery() => @"UPDATE npc_text SET 
        text0_0=@t00,text0_1=@t01,text1_0=@t10,text1_1=@t11,
        text2_0=@t20,text2_1=@t21,text3_0=@t30,text3_1=@t31,
        text4_0=@t40,text4_1=@t41,text5_0=@t50,text5_1=@t51,
        text6_0=@t60,text6_1=@t61,text7_0=@t70,text7_1=@t71,
        lang0=@l0,lang1=@l1,lang2=@l2,lang3=@l3,lang4=@l4,lang5=@l5,lang6=@l6,lang7=@l7,
        Probability0=@p0,Probability1=@p1,Probability2=@p2,Probability3=@p3,
        Probability4=@p4,Probability5=@p5,Probability6=@p6,Probability7=@p7 WHERE ID=@id";
    
    private string BuildInsertQuery() => @"INSERT INTO npc_text (ID,
        text0_0,text0_1,text1_0,text1_1,text2_0,text2_1,text3_0,text3_1,
        text4_0,text4_1,text5_0,text5_1,text6_0,text6_1,text7_0,text7_1,
        lang0,lang1,lang2,lang3,lang4,lang5,lang6,lang7,
        Probability0,Probability1,Probability2,Probability3,Probability4,Probability5,Probability6,Probability7) 
        VALUES (@id,@t00,@t01,@t10,@t11,@t20,@t21,@t30,@t31,@t40,@t41,@t50,@t51,@t60,@t61,@t70,@t71,
        @l0,@l1,@l2,@l3,@l4,@l5,@l6,@l7,@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)";
    
    private MySqlParameter[] BuildParameters() => new[]
    {
        new MySqlParameter("@id", _currentItem!.Id),
        new MySqlParameter("@t00", _currentItem.Text0_0), new MySqlParameter("@t01", _currentItem.Text0_1),
        new MySqlParameter("@t10", _currentItem.Text1_0), new MySqlParameter("@t11", _currentItem.Text1_1),
        new MySqlParameter("@t20", _currentItem.Text2_0), new MySqlParameter("@t21", _currentItem.Text2_1),
        new MySqlParameter("@t30", _currentItem.Text3_0), new MySqlParameter("@t31", _currentItem.Text3_1),
        new MySqlParameter("@t40", _currentItem.Text4_0), new MySqlParameter("@t41", _currentItem.Text4_1),
        new MySqlParameter("@t50", _currentItem.Text5_0), new MySqlParameter("@t51", _currentItem.Text5_1),
        new MySqlParameter("@t60", _currentItem.Text6_0), new MySqlParameter("@t61", _currentItem.Text6_1),
        new MySqlParameter("@t70", _currentItem.Text7_0), new MySqlParameter("@t71", _currentItem.Text7_1),
        new MySqlParameter("@l0", _currentItem.Lang0), new MySqlParameter("@l1", _currentItem.Lang1),
        new MySqlParameter("@l2", _currentItem.Lang2), new MySqlParameter("@l3", _currentItem.Lang3),
        new MySqlParameter("@l4", _currentItem.Lang4), new MySqlParameter("@l5", _currentItem.Lang5),
        new MySqlParameter("@l6", _currentItem.Lang6), new MySqlParameter("@l7", _currentItem.Lang7),
        new MySqlParameter("@p0", _currentItem.Probability0), new MySqlParameter("@p1", _currentItem.Probability1),
        new MySqlParameter("@p2", _currentItem.Probability2), new MySqlParameter("@p3", _currentItem.Probability3),
        new MySqlParameter("@p4", _currentItem.Probability4), new MySqlParameter("@p5", _currentItem.Probability5),
        new MySqlParameter("@p6", _currentItem.Probability6), new MySqlParameter("@p7", _currentItem.Probability7)
    };

    private async void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择或新建"); return; }
        SaveFromUI();
        var sb = new StringBuilder();
        sb.AppendLine($"DELETE FROM npc_text WHERE ID = {_currentItem.Id};");
        sb.AppendLine($@"INSERT INTO npc_text (ID,text0_0,text0_1,text1_0,text1_1,text2_0,text2_1,text3_0,text3_1,
text4_0,text4_1,text5_0,text5_1,text6_0,text6_1,text7_0,text7_1,
lang0,lang1,lang2,lang3,lang4,lang5,lang6,lang7,
Probability0,Probability1,Probability2,Probability3,Probability4,Probability5,Probability6,Probability7) VALUES
({_currentItem.Id},'{Escape(_currentItem.Text0_0)}','{Escape(_currentItem.Text0_1)}',
'{Escape(_currentItem.Text1_0)}','{Escape(_currentItem.Text1_1)}',
'{Escape(_currentItem.Text2_0)}','{Escape(_currentItem.Text2_1)}',
'{Escape(_currentItem.Text3_0)}','{Escape(_currentItem.Text3_1)}',
'{Escape(_currentItem.Text4_0)}','{Escape(_currentItem.Text4_1)}',
'{Escape(_currentItem.Text5_0)}','{Escape(_currentItem.Text5_1)}',
'{Escape(_currentItem.Text6_0)}','{Escape(_currentItem.Text6_1)}',
'{Escape(_currentItem.Text7_0)}','{Escape(_currentItem.Text7_1)}',
{_currentItem.Lang0},{_currentItem.Lang1},{_currentItem.Lang2},{_currentItem.Lang3},
{_currentItem.Lang4},{_currentItem.Lang5},{_currentItem.Lang6},{_currentItem.Lang7},
{_currentItem.Probability0},{_currentItem.Probability1},{_currentItem.Probability2},{_currentItem.Probability3},
{_currentItem.Probability4},{_currentItem.Probability5},{_currentItem.Probability6},{_currentItem.Probability7});");
        
        sb.AppendLine();
        sb.AppendLine($"DELETE FROM npc_text_locale WHERE ID = {_currentItem.Id} AND locale = '{LOCALE}';");
        sb.AppendLine($@"INSERT INTO npc_text_locale (ID,locale,Text0_0,Text0_1,Text1_0,Text1_1,Text2_0,Text2_1,Text3_0,Text3_1,
Text4_0,Text4_1,Text5_0,Text5_1,Text6_0,Text6_1,Text7_0,Text7_1) VALUES
({_currentItem.Id},'{LOCALE}','{Escape(_currentItem.Text0_0Cn)}','{Escape(_currentItem.Text0_1Cn)}',
'{Escape(_currentItem.Text1_0Cn)}','{Escape(_currentItem.Text1_1Cn)}',
'{Escape(_currentItem.Text2_0Cn)}','{Escape(_currentItem.Text2_1Cn)}',
'{Escape(_currentItem.Text3_0Cn)}','{Escape(_currentItem.Text3_1Cn)}',
'{Escape(_currentItem.Text4_0Cn)}','{Escape(_currentItem.Text4_1Cn)}',
'{Escape(_currentItem.Text5_0Cn)}','{Escape(_currentItem.Text5_1Cn)}',
'{Escape(_currentItem.Text6_0Cn)}','{Escape(_currentItem.Text6_1Cn)}',
'{Escape(_currentItem.Text7_0Cn)}','{Escape(_currentItem.Text7_1Cn)}');");
        
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sb.ToString());
    }

    private string Escape(string s) => s.Replace("'", "''");
    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private float GetFloat(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToSingle(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class NpcTextItem
{
    public int Id { get; set; }
    public string Text0_0 { get; set; } = string.Empty;
    public string Text0_1 { get; set; } = string.Empty;
    public string Text1_0 { get; set; } = string.Empty;
    public string Text1_1 { get; set; } = string.Empty;
    public string Text2_0 { get; set; } = string.Empty;
    public string Text2_1 { get; set; } = string.Empty;
    public string Text3_0 { get; set; } = string.Empty;
    public string Text3_1 { get; set; } = string.Empty;
    public string Text4_0 { get; set; } = string.Empty;
    public string Text4_1 { get; set; } = string.Empty;
    public string Text5_0 { get; set; } = string.Empty;
    public string Text5_1 { get; set; } = string.Empty;
    public string Text6_0 { get; set; } = string.Empty;
    public string Text6_1 { get; set; } = string.Empty;
    public string Text7_0 { get; set; } = string.Empty;
    public string Text7_1 { get; set; } = string.Empty;
    
    public string Text0_0Cn { get; set; } = string.Empty;
    public string Text0_1Cn { get; set; } = string.Empty;
    public string Text1_0Cn { get; set; } = string.Empty;
    public string Text1_1Cn { get; set; } = string.Empty;
    public string Text2_0Cn { get; set; } = string.Empty;
    public string Text2_1Cn { get; set; } = string.Empty;
    public string Text3_0Cn { get; set; } = string.Empty;
    public string Text3_1Cn { get; set; } = string.Empty;
    public string Text4_0Cn { get; set; } = string.Empty;
    public string Text4_1Cn { get; set; } = string.Empty;
    public string Text5_0Cn { get; set; } = string.Empty;
    public string Text5_1Cn { get; set; } = string.Empty;
    public string Text6_0Cn { get; set; } = string.Empty;
    public string Text6_1Cn { get; set; } = string.Empty;
    public string Text7_0Cn { get; set; } = string.Empty;
    public string Text7_1Cn { get; set; } = string.Empty;
    
    public int Lang0 { get; set; } public int Lang1 { get; set; }
    public int Lang2 { get; set; } public int Lang3 { get; set; }
    public int Lang4 { get; set; } public int Lang5 { get; set; }
    public int Lang6 { get; set; } public int Lang7 { get; set; }
    public float Probability0 { get; set; } public float Probability1 { get; set; }
    public float Probability2 { get; set; } public float Probability3 { get; set; }
    public float Probability4 { get; set; } public float Probability5 { get; set; }
    public float Probability6 { get; set; } public float Probability7 { get; set; }
    public string TextPreview => string.IsNullOrEmpty(Text0_0) ? (string.IsNullOrEmpty(Text0_1) ? $"ID:{Id}" : Text0_1) : Text0_0;
}
