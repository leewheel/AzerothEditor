using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;

namespace AzerothEditor.Views
{
    public partial class LootPreviewWindow : Window
    {
        public enum LootType { Creature, GameObject, Item }
        
        private readonly int _entry;
        private readonly LootType _lootType;
        private string _tableName = "";
        private string _entryColumn = "";
        private ObservableCollection<LootEntry> _lootItems = new();
        private ObservableCollection<MissingItem> _missingItems = new();
        private MissingItem? _selectedMissingItem;
        
        public double WindowLeft { get; set; } = 100;
        public double WindowTop { get; set; } = 100;

        public LootPreviewWindow(int entry, LootType lootType)
        {
            InitializeComponent();
            _entry = entry;
            _lootType = lootType;
            
            switch (_lootType)
            {
                case LootType.Creature:
                    _tableName = "creature_loot_template";
                    _entryColumn = "Entry";
                    txtTitle.Text = $"生物 {_entry} 掉落列表";
                    break;
                case LootType.GameObject:
                    _tableName = "gameobject_loot_template";
                    _entryColumn = "Entry";
                    txtTitle.Text = $"游戏对象 {_entry} 掉落列表";
                    break;
                case LootType.Item:
                    _tableName = "item_loot_template";
                    _entryColumn = "Entry";
                    txtTitle.Text = $"物品 {_entry} 掉落列表";
                    break;
            }
            
            Left = WindowLeft;
            Top = WindowTop;
            
            dgLoot.ItemsSource = _lootItems;
            dgMissing.ItemsSource = _missingItems;
            LoadLootData();
        }

        private async void LoadLootData()
        {
            _lootItems.Clear();
            _missingItems.Clear();
            
            try
            {
                var query = $@"SELECT l.Item, l.Reference, l.Chance, l.MinCount, l.MaxCount, l.GroupId,
                    i.name AS ItemNameEn, COALESCE(il.Name, '') AS ItemNameCn
                    FROM {_tableName} l
                    LEFT JOIN item_template i ON l.Reference = 0 AND l.Item = i.entry
                    LEFT JOIN item_template_locale il ON l.Reference = 0 AND l.Item = il.ID AND il.locale = 'zhCN'
                    WHERE l.{_entryColumn} = @entry
                    ORDER BY l.GroupId, l.Chance DESC";
                
                var dt = await DatabaseService.ExecuteQueryAsync(query, new MySqlParameter("@entry", _entry));
                
                foreach (DataRow row in dt.Rows)
                {
                    var reference = Convert.ToInt32(row["Reference"]);
                    var itemId = Convert.ToInt32(row["Item"]);
                    var isReference = reference > 0;
                    
                    if (isReference)
                    {
                        await AddReferenceLootItemsAsync(reference, Convert.ToSingle(row["Chance"]), 
                            Convert.ToInt32(row["GroupId"]));
                    }
                    else
                    {
                        var itemNameEn = row["ItemNameEn"]?.ToString() ?? "(未知物品)";
                        var itemNameCn = row["ItemNameCn"]?.ToString() ?? "";
                        var displayName = !string.IsNullOrWhiteSpace(itemNameCn) ? itemNameCn : itemNameEn;
                        
                        if (string.IsNullOrWhiteSpace(itemNameCn) && !string.IsNullOrWhiteSpace(itemNameEn) && itemNameEn != "(未知物品)")
                        {
                            _missingItems.Add(new MissingItem { ItemId = itemId, ItemNameEn = itemNameEn });
                        }
                        
                        _lootItems.Add(new LootEntry
                        {
                            ItemId = itemId,
                            Reference = 0,
                            DisplayName = displayName,
                            Chance = Convert.ToSingle(row["Chance"]),
                            MinCount = Convert.ToInt32(row["MinCount"]),
                            MaxCount = Convert.ToInt32(row["MaxCount"]),
                            GroupId = Convert.ToInt32(row["GroupId"])
                        });
                    }
                }
                
                txtMissingTitle.Text = $"缺少中文翻译的物品 ({_missingItems.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载掉落数据失败: {ex.Message}");
            }
        }
        
        private async System.Threading.Tasks.Task AddReferenceLootItemsAsync(int referenceId, float parentChance, int groupId)
        {
            try
            {
                var query = $@"SELECT r.Item, r.Chance, r.MinCount, r.MaxCount,
                    i.name AS ItemNameEn, COALESCE(il.Name, '') AS ItemNameCn
                    FROM reference_loot_template r
                    LEFT JOIN item_template i ON r.Item = i.entry
                    LEFT JOIN item_template_locale il ON r.Item = il.ID AND il.locale = 'zhCN'
                    WHERE r.Entry = @refId
                    ORDER BY r.Chance DESC";
                
                var dt = await DatabaseService.ExecuteQueryAsync(query, new MySqlParameter("@refId", referenceId));
                
                foreach (DataRow row in dt.Rows)
                {
                    var itemId = Convert.ToInt32(row["Item"]);
                    var itemNameEn = row["ItemNameEn"]?.ToString() ?? "(未知)";
                    var itemNameCn = row["ItemNameCn"]?.ToString() ?? "";
                    var displayName = !string.IsNullOrWhiteSpace(itemNameCn) ? itemNameCn : itemNameEn;
                    
                    if (string.IsNullOrWhiteSpace(itemNameCn) && !string.IsNullOrWhiteSpace(itemNameEn) && itemNameEn != "(未知)")
                    {
                        _missingItems.Add(new MissingItem { ItemId = itemId, ItemNameEn = itemNameEn });
                    }
                    
                    _lootItems.Add(new LootEntry
                    {
                        ItemId = itemId,
                        Reference = referenceId,
                        DisplayName = displayName,
                        Chance = Convert.ToSingle(row["Chance"]),
                        MinCount = Convert.ToInt32(row["MinCount"]),
                        MaxCount = Convert.ToInt32(row["MaxCount"]),
                        GroupId = groupId
                    });
                }
            }
            catch
            {
            }
        }

        private async void btnAddLoot_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtNewItem.Text.Trim(), out int itemId))
            {
                MessageBox.Show("请输入有效的物品ID");
                return;
            }
            
            if (!float.TryParse(txtNewChance.Text.Trim(), out float chance))
            {
                MessageBox.Show("请输入有效的掉落几率");
                return;
            }
            
            try
            {
                var checkQuery = "SELECT entry, name FROM item_template WHERE entry = @itemId";
                var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, new MySqlParameter("@itemId", itemId));
                
                if (checkDt.Rows.Count == 0)
                {
                    MessageBox.Show($"物品ID {itemId} 不存在");
                    return;
                }
                
                var itemNameEn = checkDt.Rows[0]["name"]?.ToString() ?? "";
                
                var localeQuery = "SELECT Name FROM item_template_locale WHERE ID = @itemId AND locale = 'zhCN'";
                var localeDt = await DatabaseService.ExecuteQueryAsync(localeQuery, new MySqlParameter("@itemId", itemId));
                var itemNameCn = localeDt.Rows.Count > 0 ? localeDt.Rows[0]["Name"]?.ToString() ?? "" : "";
                
                var insertQuery = $@"INSERT INTO {_tableName} ({_entryColumn}, Item, Reference, Chance, MinCount, MaxCount, GroupId) 
                    VALUES (@entry, @item, 0, @chance, 1, 1, 0)";
                
                await DatabaseService.ExecuteNonQueryAsync(insertQuery,
                    new MySqlParameter("@entry", _entry),
                    new MySqlParameter("@item", itemId),
                    new MySqlParameter("@chance", chance));
                
                var displayName = !string.IsNullOrWhiteSpace(itemNameCn) ? itemNameCn : itemNameEn;
                
                _lootItems.Add(new LootEntry
                {
                    ItemId = itemId,
                    Reference = 0,
                    DisplayName = displayName,
                    Chance = chance,
                    MinCount = 1,
                    MaxCount = 1,
                    GroupId = 0
                });
                
                if (string.IsNullOrWhiteSpace(itemNameCn) && !string.IsNullOrWhiteSpace(itemNameEn))
                {
                    _missingItems.Add(new MissingItem { ItemId = itemId, ItemNameEn = itemNameEn });
                    txtMissingTitle.Text = $"缺少中文翻译的物品 ({_missingItems.Count})";
                }
                
                txtNewItem.Text = "";
                txtNewChance.Text = "100";
                MessageBox.Show("添加成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加失败: {ex.Message}");
            }
        }

        private async void btnDeleteLoot_Click(object sender, RoutedEventArgs e)
        {
            if (dgLoot.SelectedItem is not LootEntry selected)
            {
                MessageBox.Show("请先选择要删除的掉落项");
                return;
            }
            
            if (MessageBox.Show($"确定要删除物品 {selected.ItemId} 吗？", "确认删除", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;
            
            try
            {
                var deleteQuery = $@"DELETE FROM {_tableName} WHERE {_entryColumn} = @entry AND Item = @item";
                await DatabaseService.ExecuteNonQueryAsync(deleteQuery,
                    new MySqlParameter("@entry", _entry),
                    new MySqlParameter("@item", selected.ItemId));
                
                _lootItems.Remove(selected);
                
                var missing = _missingItems.FirstOrDefault(m => m.ItemId == selected.ItemId);
                if (missing != null)
                {
                    _missingItems.Remove(missing);
                    txtMissingTitle.Text = $"缺少中文翻译的物品 ({_missingItems.Count})";
                }
                
                MessageBox.Show("删除成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除失败: {ex.Message}");
            }
        }

        private void dgLoot_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
        }
        
        private void dgMissing_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgMissing.SelectedItem is MissingItem item)
            {
                _selectedMissingItem = item;
                txtTranslateCn.Text = "";
            }
        }
        
        private async void btnSaveTranslate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMissingItem == null)
            {
                MessageBox.Show("请先选择一个缺少中文翻译的物品");
                return;
            }
            
            var cnName = txtTranslateCn.Text.Trim();
            if (string.IsNullOrWhiteSpace(cnName))
            {
                MessageBox.Show("请输入中文名称");
                return;
            }
            
            try
            {
                var checkQuery = "SELECT COUNT(*) FROM item_template_locale WHERE ID = @id AND locale = 'zhCN'";
                var count = await DatabaseService.ExecuteScalarAsync(checkQuery, 
                    new MySqlParameter("@id", _selectedMissingItem.ItemId));
                
                int exists = Convert.ToInt32(count);
                
                if (exists > 0)
                {
                    var updateQuery = "UPDATE item_template_locale SET Name = @name WHERE ID = @id AND locale = 'zhCN'";
                    await DatabaseService.ExecuteNonQueryAsync(updateQuery,
                        new MySqlParameter("@name", cnName),
                        new MySqlParameter("@id", _selectedMissingItem.ItemId));
                }
                else
                {
                    var insertQuery = "INSERT INTO item_template_locale (ID, locale, Name) VALUES (@id, 'zhCN', @name)";
                    await DatabaseService.ExecuteNonQueryAsync(insertQuery,
                        new MySqlParameter("@name", cnName),
                        new MySqlParameter("@id", _selectedMissingItem.ItemId));
                }
                
                var lootItem = _lootItems.FirstOrDefault(l => l.ItemId == _selectedMissingItem.ItemId);
                if (lootItem != null)
                {
                    lootItem.DisplayName = cnName;
                }
                
                _missingItems.Remove(_selectedMissingItem);
                txtMissingTitle.Text = $"缺少中文翻译的物品 ({_missingItems.Count})";
                txtTranslateCn.Text = "";
                _selectedMissingItem = null;
                
                dgLoot.Items.Refresh();
                
                MessageBox.Show("保存成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}");
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_LocationChanged(object sender, EventArgs e)
        {
            WindowLeft = Left;
            WindowTop = Top;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class LootEntry
    {
        public int ItemId { get; set; }
        public int Reference { get; set; }
        public string DisplayName { get; set; } = "";
        public float Chance { get; set; }
        public int MinCount { get; set; }
        public int MaxCount { get; set; }
        public int GroupId { get; set; }
    }
    
    public class MissingItem
    {
        public int ItemId { get; set; }
        public string ItemNameEn { get; set; } = "";
    }
}
