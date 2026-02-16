using System.Windows.Controls;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class SpellControl : UserControl
{
    private ObservableCollection<SpellItem> _items = new();
    private SpellItem? _currentItem;
    private int _currentPage = 0;
    private const int PageSize = 100;
    private bool _hasMoreData = false;
    private string _lastSearchText = "";

    public SpellControl() { InitializeComponent(); lstItems.ItemsSource = _items; }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage = 0; _lastSearchText = txtSearch.Text.Trim(); _items.Clear(); await LoadAsync(); }
    private async void BtnLoadMore_Click(object sender, System.Windows.RoutedEventArgs e) { _currentPage++; await LoadAsync(); }

    private async System.Threading.Tasks.Task LoadAsync()
    {
        try
        {
            var offset = _currentPage * PageSize;
            var query = string.IsNullOrEmpty(_lastSearchText)
                ? $"SELECT Id, Name, NameSubtext, Description, Tooltip, Category, DispelType, Mechanic, Attributes, AttributesEx, AttributesEx2, AttributesEx3, PowerType, ManaCost, Level, SpellLevel, CastingTimeIndex, DurationIndex, SpellClassSet, MaxTargets FROM spell_dbc ORDER BY Id LIMIT {PageSize} OFFSET {offset}"
                : $"SELECT Id, Name, NameSubtext, Description, Tooltip, Category, DispelType, Mechanic, Attributes, AttributesEx, AttributesEx2, AttributesEx3, PowerType, ManaCost, Level, SpellLevel, CastingTimeIndex, DurationIndex, SpellClassSet, MaxTargets FROM spell_dbc WHERE Id LIKE @s OR Name LIKE @s ORDER BY Id LIMIT {PageSize} OFFSET {offset}";
            var p = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%"), new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, p);
            foreach (DataRow r in dt.Rows) _items.Add(new SpellItem { Id = GetInt(r, "Id"), Name = GetStr(r, "Name"), NameSubtext = GetStr(r, "NameSubtext"), Description = GetStr(r, "Description"), Tooltip = GetStr(r, "Tooltip"), Category = GetInt(r, "Category"), DispelType = GetInt(r, "DispelType"), Mechanic = GetInt(r, "Mechanic"), Attributes = GetInt(r, "Attributes"), AttributesEx = GetInt(r, "AttributesEx"), AttributesEx2 = GetInt(r, "AttributesEx2"), AttributesEx3 = GetInt(r, "AttributesEx3"), PowerType = GetInt(r, "PowerType"), ManaCost = GetInt(r, "ManaCost"), Level = GetInt(r, "Level"), SpellLevel = GetInt(r, "SpellLevel"), CastingTimeIndex = GetInt(r, "CastingTimeIndex"), DurationIndex = GetInt(r, "DurationIndex"), SpellClassSet = GetInt(r, "SpellClassSet"), MaxTargets = GetInt(r, "MaxTargets") });
            _hasMoreData = dt.Rows.Count == PageSize; btnLoadMore.Visibility = _hasMoreData ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        }
        catch { }
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is SpellItem item) { var dt = await DatabaseService.ExecuteQueryAsync("SELECT Id, Name, NameSubtext, Description, Tooltip, Category, DispelType, Mechanic, Attributes, AttributesEx, AttributesEx2, AttributesEx3, PowerType, ManaCost, Level, SpellLevel, CastingTimeIndex, DurationIndex, SpellClassSet, MaxTargets FROM spell_dbc WHERE Id = @id", new[] { new MySqlParameter("@id", item.Id) });
            if (dt.Rows.Count > 0) { var r = dt.Rows[0]; _currentItem = new SpellItem { Id = GetInt(r, "Id"), Name = GetStr(r, "Name"), NameSubtext = GetStr(r, "NameSubtext"), Description = GetStr(r, "Description"), Tooltip = GetStr(r, "Tooltip"), Category = GetInt(r, "Category"), DispelType = GetInt(r, "DispelType"), Mechanic = GetInt(r, "Mechanic"), Attributes = GetInt(r, "Attributes"), AttributesEx = GetInt(r, "AttributesEx"), AttributesEx2 = GetInt(r, "AttributesEx2"), AttributesEx3 = GetInt(r, "AttributesEx3"), PowerType = GetInt(r, "PowerType"), ManaCost = GetInt(r, "ManaCost"), Level = GetInt(r, "Level"), SpellLevel = GetInt(r, "SpellLevel"), CastingTimeIndex = GetInt(r, "CastingTimeIndex"), DurationIndex = GetInt(r, "DurationIndex"), SpellClassSet = GetInt(r, "SpellClassSet"), MaxTargets = GetInt(r, "MaxTargets") }; LoadToUI(); } }
    }

    private void LoadToUI() { if (_currentItem == null) return; txtId.Text = _currentItem.Id.ToString(); txtName.Text = _currentItem.Name; txtNameSubtext.Text = _currentItem.NameSubtext; txtDescription.Text = _currentItem.Description; txtTooltip.Text = _currentItem.Tooltip; txtCategory.Text = _currentItem.Category.ToString(); txtDispelType.Text = _currentItem.DispelType.ToString(); txtMechanic.Text = _currentItem.Mechanic.ToString(); txtAttributes.Text = _currentItem.Attributes.ToString(); txtAttributesEx.Text = _currentItem.AttributesEx.ToString(); txtAttributesEx2.Text = _currentItem.AttributesEx2.ToString(); txtAttributesEx3.Text = _currentItem.AttributesEx3.ToString(); txtPowerType.Text = _currentItem.PowerType.ToString(); txtManaCost.Text = _currentItem.ManaCost.ToString(); txtLevel.Text = _currentItem.Level.ToString(); txtSpellLevel.Text = _currentItem.SpellLevel.ToString(); txtCastingTimeIndex.Text = _currentItem.CastingTimeIndex.ToString(); txtDurationIndex.Text = _currentItem.DurationIndex.ToString(); txtSpellClassSet.Text = _currentItem.SpellClassSet.ToString(); txtMaxTargets.Text = _currentItem.MaxTargets.ToString(); }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null) { System.Windows.MessageBox.Show("请先选择法术"); return; }
        var sql = $"-- 法术查询: ID = {_currentItem.Id}\nSELECT * FROM spell_dbc WHERE Id = {_currentItem.Id};\n";
        if (System.Windows.Window.GetWindow(this) is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sql);
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class SpellItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameSubtext { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Tooltip { get; set; } = string.Empty;
    public int Category { get; set; }
    public int DispelType { get; set; }
    public int Mechanic { get; set; }
    public int Attributes { get; set; }
    public int AttributesEx { get; set; }
    public int AttributesEx2 { get; set; }
    public int AttributesEx3 { get; set; }
    public int PowerType { get; set; }
    public int ManaCost { get; set; }
    public int Level { get; set; }
    public int SpellLevel { get; set; }
    public int CastingTimeIndex { get; set; }
    public int DurationIndex { get; set; }
    public int SpellClassSet { get; set; }
    public int MaxTargets { get; set; }
}
