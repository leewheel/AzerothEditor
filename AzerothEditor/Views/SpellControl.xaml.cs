using System.Windows.Controls;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;
using System.Text;

namespace AzerothEditor.Views;

public partial class SpellControl : UserControl
{
    private ObservableCollection<SpellItem> _items = new();
    private SpellItem? _currentItem;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";

    public SpellControl() { InitializeComponent(); lstItems.ItemsSource = _items; }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e) 
    { 
        _currentPage = 1; 
        _lastSearchText = txtSearch.Text.Trim(); 
        _items.Clear(); 
        await LoadAsync(); 
    }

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
            var countResult = await DatabaseService.ExecuteScalarAsync("SELECT COUNT(*) FROM spell_dbc");
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            var query = $"SELECT ID, Name_Lang_enUS FROM spell_dbc ORDER BY ID LIMIT {PageSize} OFFSET {offset}";
            
            if (!string.IsNullOrEmpty(_lastSearchText))
            {
                countResult = await DatabaseService.ExecuteScalarAsync(
                    "SELECT COUNT(*) FROM spell_dbc WHERE ID LIKE @s OR Name_Lang_enUS LIKE @s",
                    new MySqlParameter("@s", $"%{_lastSearchText}%"));
                _totalCount = Convert.ToInt32(countResult);
                query = $"SELECT ID, Name_Lang_enUS FROM spell_dbc WHERE ID LIKE @s OR Name_Lang_enUS LIKE @s ORDER BY ID LIMIT {PageSize} OFFSET {offset}";
            }
            
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            
            foreach (DataRow r in dt.Rows)
            {
                var item = new SpellItem { Id = GetInt(r, "ID"), Name = GetStr(r, "Name_Lang_enUS") };
                try
                {
                    var dtCn = await DatabaseService.ExecuteQueryAsync(
                        "SELECT SpellName FROM spell_dbc_12340 WHERE ID = @id LIMIT 1",
                        new MySqlParameter("@id", item.Id));
                    if (dtCn.Rows.Count > 0) item.NameCn = GetStr(dtCn.Rows[0], "SpellName");
                }
                catch { }
                _items.Add(item);
            }
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"加载失败: {ex.Message}"); }
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is SpellItem item)
        {
            await LoadDetailAsync(item.Id);
        }
    }

    private async System.Threading.Tasks.Task LoadDetailAsync(int spellId)
    {
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(
                "SELECT * FROM spell_dbc WHERE ID = @id", 
                new MySqlParameter("@id", spellId));
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                _currentItem = new SpellItem
                {
                    Id = GetInt(r, "ID"),
                    Name = GetStr(r, "Name_Lang_enUS"),
                    Category = GetInt(r, "Category"),
                    DispelType = GetInt(r, "DispelType"),
                    Mechanic = GetInt(r, "Mechanic"),
                    Attributes = GetLong(r, "Attributes"),
                    AttributesEx = GetLong(r, "AttributesEx"),
                    PowerType = GetInt(r, "PowerType"),
                    ManaCost = GetInt(r, "ManaCost"),
                    Level = GetInt(r, "Level"),
                    CastingTimeIndex = GetInt(r, "CastingTimeIndex"),
                    DurationIndex = GetInt(r, "DurationIndex"),
                    RangeIndex = GetInt(r, "RangeIndex"),
                    RecoveryTime = GetInt(r, "RecoveryTime"),
                    Effect1 = GetInt(r, "Effect_1"),
                    Effect2 = GetInt(r, "Effect_2"),
                    Effect3 = GetInt(r, "Effect_3"),
                    Aura1 = GetInt(r, "EffectAura_1"),
                    Aura2 = GetInt(r, "EffectAura_2"),
                    Aura3 = GetInt(r, "EffectAura_3"),
                    BasePoints1 = GetInt(r, "EffectBasePoints_1"),
                    BasePoints2 = GetInt(r, "EffectBasePoints_2"),
                    BasePoints3 = GetInt(r, "EffectBasePoints_3"),
                    TriggerSpell1 = GetInt(r, "EffectTriggerSpell_1"),
                    TriggerSpell2 = GetInt(r, "EffectTriggerSpell_2"),
                    TriggerSpell3 = GetInt(r, "EffectTriggerSpell_3"),
                    NameSubtext = GetStr(r, "NameSubtext_Lang_enUS"),
                    Description = GetStr(r, "Description_Lang_enUS"),
                    AuraDescription = GetStr(r, "AuraDescription_Lang_enUS")
                };
                
                try
                {
                    var dtCn = await DatabaseService.ExecuteQueryAsync(
                        "SELECT SpellName, SpellNameSub, Description, AuraDescription FROM spell_dbc_12340 WHERE ID = @id LIMIT 1",
                        new MySqlParameter("@id", spellId));
                    if (dtCn.Rows.Count > 0)
                    {
                        var rc = dtCn.Rows[0];
                        _currentItem.NameCn = GetStr(rc, "SpellName");
                        _currentItem.NameSubtextCn = GetStr(rc, "SpellNameSub");
                        _currentItem.DescriptionCn = GetStr(rc, "Description");
                        _currentItem.AuraDescriptionCn = GetStr(rc, "AuraDescription");
                    }
                }
                catch { }
                
                LoadToUI();
            }
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"加载详情失败: {ex.Message}"); }
    }

    private void LoadToUI()
    {
        if (_currentItem == null) return;
        txtId.Text = _currentItem.Id.ToString();
        txtCategory.Text = _currentItem.Category.ToString();
        txtDispelType.Text = _currentItem.DispelType.ToString();
        txtMechanic.Text = _currentItem.Mechanic.ToString();
        
        txtName.Text = _currentItem.Name;
        txtNameCn.Text = _currentItem.NameCn;
        txtNameSubtext.Text = _currentItem.NameSubtext;
        txtNameSubtextCn.Text = _currentItem.NameSubtextCn;
        txtDescription.Text = _currentItem.Description;
        txtDescriptionCn.Text = _currentItem.DescriptionCn;
        txtAuraDescription.Text = _currentItem.AuraDescription;
        txtAuraDescriptionCn.Text = _currentItem.AuraDescriptionCn;
        
        txtPowerType.Text = _currentItem.PowerType.ToString();
        txtManaCost.Text = _currentItem.ManaCost.ToString();
        txtLevel.Text = _currentItem.Level.ToString();
        txtCastingTimeIndex.Text = _currentItem.CastingTimeIndex.ToString();
        txtDurationIndex.Text = _currentItem.DurationIndex.ToString();
        txtRangeIndex.Text = _currentItem.RangeIndex.ToString();
        txtRecoveryTime.Text = _currentItem.RecoveryTime.ToString();
        
        txtEffect1.Text = _currentItem.Effect1.ToString();
        txtEffect2.Text = _currentItem.Effect2.ToString();
        txtEffect3.Text = _currentItem.Effect3.ToString();
        txtAura1.Text = _currentItem.Aura1.ToString();
        txtAura2.Text = _currentItem.Aura2.ToString();
        txtAura3.Text = _currentItem.Aura3.ToString();
        txtBasePoints1.Text = _currentItem.BasePoints1.ToString();
        txtBasePoints2.Text = _currentItem.BasePoints2.ToString();
        txtBasePoints3.Text = _currentItem.BasePoints3.ToString();
        txtTriggerSpell1.Text = _currentItem.TriggerSpell1.ToString();
        txtTriggerSpell2.Text = _currentItem.TriggerSpell2.ToString();
        txtTriggerSpell3.Text = _currentItem.TriggerSpell3.ToString();
        
        txtAttributes.Text = _currentItem.Attributes.ToString();
        txtAttributesEx.Text = _currentItem.AttributesEx.ToString();
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择法术"); return; }
        var sql = new StringBuilder();
        sql.AppendLine($"-- 法术查询: ID = {_currentItem.Id}");
        sql.AppendLine($"SELECT * FROM spell_dbc WHERE ID = {_currentItem.Id};");
        sql.AppendLine($"SELECT * FROM spell_dbc_12340 WHERE ID = {_currentItem.Id};");
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sql.ToString());
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private long GetLong(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt64(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class SpellItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    public int Category { get; set; }
    public int DispelType { get; set; }
    public int Mechanic { get; set; }
    public long Attributes { get; set; }
    public long AttributesEx { get; set; }
    public int PowerType { get; set; }
    public int ManaCost { get; set; }
    public int Level { get; set; }
    public int CastingTimeIndex { get; set; }
    public int DurationIndex { get; set; }
    public int RangeIndex { get; set; }
    public int RecoveryTime { get; set; }
    public int Effect1 { get; set; }
    public int Effect2 { get; set; }
    public int Effect3 { get; set; }
    public int Aura1 { get; set; }
    public int Aura2 { get; set; }
    public int Aura3 { get; set; }
    public int BasePoints1 { get; set; }
    public int BasePoints2 { get; set; }
    public int BasePoints3 { get; set; }
    public int TriggerSpell1 { get; set; }
    public int TriggerSpell2 { get; set; }
    public int TriggerSpell3 { get; set; }
    public string NameSubtext { get; set; } = "";
    public string NameSubtextCn { get; set; } = "";
    public string Description { get; set; } = "";
    public string DescriptionCn { get; set; } = "";
    public string AuraDescription { get; set; } = "";
    public string AuraDescriptionCn { get; set; } = "";
}
