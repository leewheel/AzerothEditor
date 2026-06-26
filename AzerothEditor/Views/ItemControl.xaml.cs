using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class ItemControl : UserControl
{
    private ObservableCollection<ItemTemplate> _items = new();
    private ItemTemplate? _currentItem;
    private ItemTemplateLocale? _currentItemLocale;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private bool _isLoading = false;
    private string _lastSearchText = "";
    private const string LOCALE = "zhCN";
    private LootPreviewWindow? _lootWindow;

    public ItemControl()
    {
        InitializeComponent();
        lstItems.ItemsSource = _items;
    }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentItem = new ItemTemplate
        {
            Entry = 0,
            Class = 0,
            Subclass = 0,
            Name = "",
            Quality = 0,
            Stackable = 1,
            Delay = 1000
        };
        _currentItemLocale = null;
        LoadItemToUI(_currentItem, _currentItemLocale);
    }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage = 1;
        _lastSearchText = txtSearch.Text.Trim();
        await LoadItemsAsync();
    }

    private async void BtnLoadMore_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage++;
        await LoadItemsAsync();
    }
    
    private async void BtnPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            await LoadItemsAsync();
        }
    }
    
    private async void BtnNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage++;
        await LoadItemsAsync();
    }

    private async System.Threading.Tasks.Task LoadItemsAsync()
    {
        if (_isLoading) return;
        
        try
        {
            _isLoading = true;
            _items.Clear();
            var searchText = _lastSearchText;
            var offset = (_currentPage - 1) * PageSize;
            string query;
            string countQuery;

            if (string.IsNullOrEmpty(searchText))
            {
                countQuery = "SELECT COUNT(*) FROM item_template";
                query = $@"SELECT i.entry, i.name, i.class, i.subclass, i.quality, i.ItemLevel, i.RequiredLevel,
                    COALESCE(l.Name, '') as NameLocale
                    FROM item_template i
                    LEFT JOIN item_template_locale l ON i.entry = l.ID AND l.locale = '{LOCALE}'
                    ORDER BY i.entry
                    LIMIT {PageSize} OFFSET {offset}";
            }
            else
            {
                countQuery = $@"SELECT COUNT(*) FROM item_template i
                    LEFT JOIN item_template_locale l ON i.entry = l.ID AND l.locale = '{LOCALE}'
                    WHERE i.entry LIKE @search OR i.name LIKE @search OR l.Name LIKE @search";
                query = $@"SELECT i.entry, i.name, i.class, i.subclass, i.quality, i.ItemLevel, i.RequiredLevel,
                    COALESCE(l.Name, '') as NameLocale
                    FROM item_template i
                    LEFT JOIN item_template_locale l ON i.entry = l.ID AND l.locale = '{LOCALE}'
                    WHERE i.entry LIKE @search OR i.name LIKE @search OR l.Name LIKE @search
                    ORDER BY i.entry
                    LIMIT {PageSize} OFFSET {offset}";
            }

            var parameters = string.IsNullOrEmpty(searchText) ? Array.Empty<MySqlParameter>() : new[]
            {
                new MySqlParameter("@search", $"%{searchText}%")
            };

            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, parameters);
            _totalCount = Convert.ToInt32(countResult);

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                var item = new ItemTemplate
                {
                    Entry = Convert.ToInt32(row["entry"]),
                    Name = Convert.ToString(row["name"]) ?? "",
                    Class = Convert.ToInt32(row["class"]),
                    Subclass = Convert.ToInt32(row["subclass"]),
                    Quality = Convert.ToInt32(row["quality"]),
                    ItemLevel = Convert.ToInt32(row["ItemLevel"]),
                    RequiredLevel = Convert.ToInt32(row["RequiredLevel"]),
                    DisplayName = Convert.ToString(row["NameLocale"]) ?? ""
                };
                _items.Add(item);
            }

            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载物品列表失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstItems.SelectedItem is ItemTemplate selectedItem)
        {
            await LoadItemDetailsAsync(selectedItem.Entry);
        }
    }

    private async System.Threading.Tasks.Task LoadItemDetailsAsync(int entry)
    {
        try
        {
            var query = "SELECT * FROM item_template WHERE entry = @entry";
            var dt = await DatabaseService.ExecuteQueryAsync(query, new[] { new MySqlParameter("@entry", entry) });

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentItem = new ItemTemplate
                {
                    Entry = GetInt32(row, "entry"),
                    Class = GetInt32(row, "class"),
                    Subclass = GetInt32(row, "subclass"),
                    SoundOverrideSubclass = GetInt32(row, "SoundOverrideSubclass"),
                    Name = GetString(row, "name"),
                    Displayid = GetInt32(row, "displayid"),
                    Quality = GetInt32(row, "Quality"),
                    Flags = GetInt32(row, "Flags"),
                    FlagsExtra = GetInt32(row, "FlagsExtra"),
                    BuyCount = GetInt32(row, "BuyCount"),
                    BuyPrice = GetInt64(row, "BuyPrice"),
                    SellPrice = GetInt64(row, "SellPrice"),
                    InventoryType = GetInt32(row, "InventoryType"),
                    AllowableClass = GetInt32(row, "AllowableClass"),
                    AllowableRace = GetInt32(row, "AllowableRace"),
                    ItemLevel = GetInt32(row, "ItemLevel"),
                    RequiredLevel = GetInt32(row, "RequiredLevel"),
                    RequiredSkill = GetInt32(row, "RequiredSkill"),
                    RequiredSkillRank = GetInt32(row, "RequiredSkillRank"),
                    RequiredSpell = GetInt32(row, "requiredspell"),
                    RequiredHonorRank = GetInt32(row, "requiredhonorrank"),
                    RequiredCityRank = GetInt32(row, "RequiredCityRank"),
                    RequiredReputationFaction = GetInt32(row, "RequiredReputationFaction"),
                    RequiredReputationRank = GetInt32(row, "RequiredReputationRank"),
                    Maxcount = GetInt32(row, "maxcount"),
                    Stackable = GetInt32(row, "stackable"),
                    ContainerSlots = GetInt32(row, "ContainerSlots"),
                    StatType1 = GetInt32(row, "stat_type1"),
                    StatValue1 = GetInt32(row, "stat_value1"),
                    StatType2 = GetInt32(row, "stat_type2"),
                    StatValue2 = GetInt32(row, "stat_value2"),
                    StatType3 = GetInt32(row, "stat_type3"),
                    StatValue3 = GetInt32(row, "stat_value3"),
                    StatType4 = GetInt32(row, "stat_type4"),
                    StatValue4 = GetInt32(row, "stat_value4"),
                    StatType5 = GetInt32(row, "stat_type5"),
                    StatValue5 = GetInt32(row, "stat_value5"),
                    StatType6 = GetInt32(row, "stat_type6"),
                    StatValue6 = GetInt32(row, "stat_value6"),
                    StatType7 = GetInt32(row, "stat_type7"),
                    StatValue7 = GetInt32(row, "stat_value7"),
                    StatType8 = GetInt32(row, "stat_type8"),
                    StatValue8 = GetInt32(row, "stat_value8"),
                    DmgMin1 = GetSingle(row, "dmg_min1"),
                    DmgMax1 = GetSingle(row, "dmg_max1"),
                    DmgType1 = GetInt32(row, "dmg_type1"),
                    DmgMin2 = GetSingle(row, "dmg_min2"),
                    DmgMax2 = GetSingle(row, "dmg_max2"),
                    DmgType2 = GetInt32(row, "dmg_type2"),
                    Armor = GetInt32(row, "armor"),
                    Delay = GetInt32(row, "delay"),
                    Block = GetInt32(row, "block"),
                    Bonding = GetInt32(row, "bonding"),
                    Description = GetString(row, "description")
                };

                var localeQuery = "SELECT * FROM item_template_locale WHERE ID = @id AND locale = @locale";
                var localeDt = await DatabaseService.ExecuteQueryAsync(localeQuery, new[]
                {
                    new MySqlParameter("@id", entry),
                    new MySqlParameter("@locale", LOCALE)
                });

                if (localeDt.Rows.Count > 0)
                {
                    _currentItemLocale = new ItemTemplateLocale
                    {
                        ID = entry,
                        Locale = LOCALE,
                        Name = GetString(localeDt.Rows[0], "Name"),
                        Description = GetString(localeDt.Rows[0], "Description")
                    };
                }
                else
                {
                    _currentItemLocale = null;
                }

                LoadItemToUI(_currentItem, _currentItemLocale);
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载物品详情失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void LoadItemToUI(ItemTemplate item, ItemTemplateLocale? locale)
    {
        txtEntry.Text = item.Entry.ToString();
        txtName.Text = item.Name;
        txtNameLocale.Text = locale?.Name ?? "";
        txtClass.Text = item.Class.ToString();
        txtSubclass.Text = item.Subclass.ToString();
        txtQuality.Text = item.Quality.ToString();
        txtDisplayid.Text = item.Displayid.ToString();
        txtInventoryType.Text = item.InventoryType.ToString();
        txtItemLevel.Text = item.ItemLevel.ToString();
        txtRequiredLevel.Text = item.RequiredLevel.ToString();
        txtBuyPrice.Text = item.BuyPrice.ToString();
        txtSellPrice.Text = item.SellPrice.ToString();
        txtStackable.Text = item.Stackable.ToString();
        txtMaxcount.Text = item.Maxcount.ToString();
        txtBonding.Text = item.Bonding.ToString();
        txtFlags.Text = item.Flags.ToString();

        txtRequiredSkill.Text = item.RequiredSkill.ToString();
        txtRequiredSkillRank.Text = item.RequiredSkillRank.ToString();
        txtRequiredSpell.Text = item.RequiredSpell.ToString();
        txtAllowableClass.Text = item.AllowableClass.ToString();
        txtAllowableRace.Text = item.AllowableRace.ToString();
        txtRequiredReputationFaction.Text = item.RequiredReputationFaction.ToString();
        txtRequiredReputationRank.Text = item.RequiredReputationRank.ToString();

        txtStatType1.Text = item.StatType1.ToString();
        txtStatValue1.Text = item.StatValue1.ToString();
        txtStatType2.Text = item.StatType2.ToString();
        txtStatValue2.Text = item.StatValue2.ToString();
        txtStatType3.Text = item.StatType3.ToString();
        txtStatValue3.Text = item.StatValue3.ToString();
        txtStatType4.Text = item.StatType4.ToString();
        txtStatValue4.Text = item.StatValue4.ToString();
        txtStatType5.Text = item.StatType5.ToString();
        txtStatValue5.Text = item.StatValue5.ToString();
        txtStatType6.Text = item.StatType6.ToString();
        txtStatValue6.Text = item.StatValue6.ToString();
        txtStatType7.Text = item.StatType7.ToString();
        txtStatValue7.Text = item.StatValue7.ToString();
        txtStatType8.Text = item.StatType8.ToString();
        txtStatValue8.Text = item.StatValue8.ToString();

        txtDmgMin1.Text = item.DmgMin1.ToString();
        txtDmgMax1.Text = item.DmgMax1.ToString();
        txtDmgType1.Text = item.DmgType1.ToString();
        txtDmgMin2.Text = item.DmgMin2.ToString();
        txtDmgMax2.Text = item.DmgMax2.ToString();
        txtDmgType2.Text = item.DmgType2.ToString();
        txtArmor.Text = item.Armor.ToString();
        txtBlock.Text = item.Block.ToString();
        txtDelay.Text = item.Delay.ToString();

        txtDescription.Text = item.Description;
        txtDescriptionLocale.Text = locale?.Description ?? "";
    }

    private int GetInt32(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
            return Convert.ToInt32(row[columnName]);
        return 0;
    }

    private long GetInt64(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
            return Convert.ToInt64(row[columnName]);
        return 0;
    }

    private float GetSingle(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
            return Convert.ToSingle(row[columnName]);
        return 0;
    }

    private string GetString(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
            return row[columnName].ToString() ?? "";
        return "";
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个物品", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        try
        {
            SaveItemFromUI();

            var checkQuery = "SELECT entry FROM item_template WHERE entry = @entry";
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, new[] { new MySqlParameter("@entry", _currentItem.Entry) });

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = @"UPDATE item_template SET 
                    class = @class, subclass = @subclass, name = @name, displayid = @displayid,
                    Quality = @Quality, Flags = @Flags, BuyCount = @BuyCount, BuyPrice = @BuyPrice,
                    SellPrice = @SellPrice, InventoryType = @InventoryType, AllowableClass = @AllowableClass,
                    AllowableRace = @AllowableRace, ItemLevel = @ItemLevel, RequiredLevel = @RequiredLevel,
                    RequiredSkill = @RequiredSkill, RequiredSkillRank = @RequiredSkillRank,
                    requiredspell = @requiredspell, maxcount = @maxcount, stackable = @stackable,
                    stat_type1 = @stat_type1, stat_value1 = @stat_value1, stat_type2 = @stat_type2, stat_value2 = @stat_value2,
                    stat_type3 = @stat_type3, stat_value3 = @stat_value3, stat_type4 = @stat_type4, stat_value4 = @stat_value4,
                    dmg_min1 = @dmg_min1, dmg_max1 = @dmg_max1, dmg_type1 = @dmg_type1,
                    dmg_min2 = @dmg_min2, dmg_max2 = @dmg_max2, dmg_type2 = @dmg_type2,
                    armor = @armor, delay = @delay, block = @block, bonding = @bonding, description = @description
                    WHERE entry = @entry";
            }
            else
            {
                query = @"INSERT INTO item_template (entry, class, subclass, name, displayid, Quality, Flags, BuyCount, BuyPrice, SellPrice, InventoryType, AllowableClass, AllowableRace, ItemLevel, RequiredLevel, RequiredSkill, RequiredSkillRank, requiredspell, maxcount, stackable, stat_type1, stat_value1, stat_type2, stat_value2, stat_type3, stat_value3, stat_type4, stat_value4, dmg_min1, dmg_max1, dmg_type1, dmg_min2, dmg_max2, dmg_type2, armor, delay, block, bonding, description)
                    VALUES (@entry, @class, @subclass, @name, @displayid, @Quality, @Flags, @BuyCount, @BuyPrice, @SellPrice, @InventoryType, @AllowableClass, @AllowableRace, @ItemLevel, @RequiredLevel, @RequiredSkill, @RequiredSkillRank, @requiredspell, @maxcount, @stackable, @stat_type1, @stat_value1, @stat_type2, @stat_value2, @stat_type3, @stat_value3, @stat_type4, @stat_value4, @dmg_min1, @dmg_max1, @dmg_type1, @dmg_min2, @dmg_max2, @dmg_type2, @armor, @delay, @block, @bonding, @description)";
            }

            var parameters = new[]
            {
                new MySqlParameter("@entry", _currentItem.Entry),
                new MySqlParameter("@class", _currentItem.Class),
                new MySqlParameter("@subclass", _currentItem.Subclass),
                new MySqlParameter("@name", _currentItem.Name),
                new MySqlParameter("@displayid", _currentItem.Displayid),
                new MySqlParameter("@Quality", _currentItem.Quality),
                new MySqlParameter("@Flags", _currentItem.Flags),
                new MySqlParameter("@BuyCount", _currentItem.BuyCount),
                new MySqlParameter("@BuyPrice", _currentItem.BuyPrice),
                new MySqlParameter("@SellPrice", _currentItem.SellPrice),
                new MySqlParameter("@InventoryType", _currentItem.InventoryType),
                new MySqlParameter("@AllowableClass", _currentItem.AllowableClass),
                new MySqlParameter("@AllowableRace", _currentItem.AllowableRace),
                new MySqlParameter("@ItemLevel", _currentItem.ItemLevel),
                new MySqlParameter("@RequiredLevel", _currentItem.RequiredLevel),
                new MySqlParameter("@RequiredSkill", _currentItem.RequiredSkill),
                new MySqlParameter("@RequiredSkillRank", _currentItem.RequiredSkillRank),
                new MySqlParameter("@requiredspell", _currentItem.RequiredSpell),
                new MySqlParameter("@maxcount", _currentItem.Maxcount),
                new MySqlParameter("@stackable", _currentItem.Stackable),
                new MySqlParameter("@stat_type1", _currentItem.StatType1),
                new MySqlParameter("@stat_value1", _currentItem.StatValue1),
                new MySqlParameter("@stat_type2", _currentItem.StatType2),
                new MySqlParameter("@stat_value2", _currentItem.StatValue2),
                new MySqlParameter("@stat_type3", _currentItem.StatType3),
                new MySqlParameter("@stat_value3", _currentItem.StatValue3),
                new MySqlParameter("@stat_type4", _currentItem.StatType4),
                new MySqlParameter("@stat_value4", _currentItem.StatValue4),
                new MySqlParameter("@dmg_min1", _currentItem.DmgMin1),
                new MySqlParameter("@dmg_max1", _currentItem.DmgMax1),
                new MySqlParameter("@dmg_type1", _currentItem.DmgType1),
                new MySqlParameter("@dmg_min2", _currentItem.DmgMin2),
                new MySqlParameter("@dmg_max2", _currentItem.DmgMax2),
                new MySqlParameter("@dmg_type2", _currentItem.DmgType2),
                new MySqlParameter("@armor", _currentItem.Armor),
                new MySqlParameter("@delay", _currentItem.Delay),
                new MySqlParameter("@block", _currentItem.Block),
                new MySqlParameter("@bonding", _currentItem.Bonding),
                new MySqlParameter("@description", _currentItem.Description)
            };

            await DatabaseService.ExecuteNonQueryAsync(query, parameters);

            if (!string.IsNullOrEmpty(txtNameLocale.Text) || !string.IsNullOrEmpty(txtDescriptionLocale.Text))
            {
                var localeCheckQuery = "SELECT ID FROM item_template_locale WHERE ID = @id AND locale = @locale";
                var localeCheckDt = await DatabaseService.ExecuteQueryAsync(localeCheckQuery, new[]
                {
                    new MySqlParameter("@id", _currentItem.Entry),
                    new MySqlParameter("@locale", LOCALE)
                });

                string localeQuery;
                if (localeCheckDt.Rows.Count > 0)
                {
                    localeQuery = "UPDATE item_template_locale SET Name = @Name, Description = @Description WHERE ID = @ID AND locale = @locale";
                }
                else
                {
                    localeQuery = "INSERT INTO item_template_locale (ID, locale, Name, Description) VALUES (@ID, @locale, @Name, @Description)";
                }

                await DatabaseService.ExecuteNonQueryAsync(localeQuery, new[]
                {
                    new MySqlParameter("@ID", _currentItem.Entry),
                    new MySqlParameter("@locale", LOCALE),
                    new MySqlParameter("@Name", txtNameLocale.Text),
                    new MySqlParameter("@Description", txtDescriptionLocale.Text)
                });
            }

            System.Windows.MessageBox.Show("保存成功！", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"保存失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void SaveItemFromUI()
    {
        if (_currentItem == null) return;

        _currentItem.Entry = int.TryParse(txtEntry.Text, out var entry) ? entry : 0;
        _currentItem.Name = txtName.Text;
        _currentItem.Class = int.TryParse(txtClass.Text, out var classVal) ? classVal : 0;
        _currentItem.Subclass = int.TryParse(txtSubclass.Text, out var subclass) ? subclass : 0;
        _currentItem.Quality = int.TryParse(txtQuality.Text, out var quality) ? quality : 0;
        _currentItem.Displayid = int.TryParse(txtDisplayid.Text, out var displayid) ? displayid : 0;
        _currentItem.InventoryType = int.TryParse(txtInventoryType.Text, out var invType) ? invType : 0;
        _currentItem.ItemLevel = int.TryParse(txtItemLevel.Text, out var itemLevel) ? itemLevel : 0;
        _currentItem.RequiredLevel = int.TryParse(txtRequiredLevel.Text, out var reqLevel) ? reqLevel : 0;
        _currentItem.BuyPrice = long.TryParse(txtBuyPrice.Text, out var buyPrice) ? buyPrice : 0;
        _currentItem.SellPrice = long.TryParse(txtSellPrice.Text, out var sellPrice) ? sellPrice : 0;
        _currentItem.Stackable = int.TryParse(txtStackable.Text, out var stackable) ? stackable : 1;
        _currentItem.Maxcount = int.TryParse(txtMaxcount.Text, out var maxcount) ? maxcount : 0;
        _currentItem.Bonding = int.TryParse(txtBonding.Text, out var bonding) ? bonding : 0;
        _currentItem.Flags = int.TryParse(txtFlags.Text, out var flags) ? flags : 0;

        _currentItem.RequiredSkill = int.TryParse(txtRequiredSkill.Text, out var reqSkill) ? reqSkill : 0;
        _currentItem.RequiredSkillRank = int.TryParse(txtRequiredSkillRank.Text, out var reqSkillRank) ? reqSkillRank : 0;
        _currentItem.RequiredSpell = int.TryParse(txtRequiredSpell.Text, out var reqSpell) ? reqSpell : 0;
        _currentItem.AllowableClass = int.TryParse(txtAllowableClass.Text, out var allowClass) ? allowClass : -1;
        _currentItem.AllowableRace = int.TryParse(txtAllowableRace.Text, out var allowRace) ? allowRace : -1;
        _currentItem.RequiredReputationFaction = int.TryParse(txtRequiredReputationFaction.Text, out var repFaction) ? repFaction : 0;
        _currentItem.RequiredReputationRank = int.TryParse(txtRequiredReputationRank.Text, out var repRank) ? repRank : 0;

        _currentItem.StatType1 = int.TryParse(txtStatType1.Text, out var st1) ? st1 : 0;
        _currentItem.StatValue1 = int.TryParse(txtStatValue1.Text, out var sv1) ? sv1 : 0;
        _currentItem.StatType2 = int.TryParse(txtStatType2.Text, out var st2) ? st2 : 0;
        _currentItem.StatValue2 = int.TryParse(txtStatValue2.Text, out var sv2) ? sv2 : 0;
        _currentItem.StatType3 = int.TryParse(txtStatType3.Text, out var st3) ? st3 : 0;
        _currentItem.StatValue3 = int.TryParse(txtStatValue3.Text, out var sv3) ? sv3 : 0;
        _currentItem.StatType4 = int.TryParse(txtStatType4.Text, out var st4) ? st4 : 0;
        _currentItem.StatValue4 = int.TryParse(txtStatValue4.Text, out var sv4) ? sv4 : 0;
        _currentItem.StatType5 = int.TryParse(txtStatType5.Text, out var st5) ? st5 : 0;
        _currentItem.StatValue5 = int.TryParse(txtStatValue5.Text, out var sv5) ? sv5 : 0;
        _currentItem.StatType6 = int.TryParse(txtStatType6.Text, out var st6) ? st6 : 0;
        _currentItem.StatValue6 = int.TryParse(txtStatValue6.Text, out var sv6) ? sv6 : 0;
        _currentItem.StatType7 = int.TryParse(txtStatType7.Text, out var st7) ? st7 : 0;
        _currentItem.StatValue7 = int.TryParse(txtStatValue7.Text, out var sv7) ? sv7 : 0;
        _currentItem.StatType8 = int.TryParse(txtStatType8.Text, out var st8) ? st8 : 0;
        _currentItem.StatValue8 = int.TryParse(txtStatValue8.Text, out var sv8) ? sv8 : 0;

        _currentItem.DmgMin1 = float.TryParse(txtDmgMin1.Text, out var dmgMin1) ? dmgMin1 : 0;
        _currentItem.DmgMax1 = float.TryParse(txtDmgMax1.Text, out var dmgMax1) ? dmgMax1 : 0;
        _currentItem.DmgType1 = int.TryParse(txtDmgType1.Text, out var dmgType1) ? dmgType1 : 0;
        _currentItem.DmgMin2 = float.TryParse(txtDmgMin2.Text, out var dmgMin2) ? dmgMin2 : 0;
        _currentItem.DmgMax2 = float.TryParse(txtDmgMax2.Text, out var dmgMax2) ? dmgMax2 : 0;
        _currentItem.DmgType2 = int.TryParse(txtDmgType2.Text, out var dmgType2) ? dmgType2 : 0;
        _currentItem.Armor = int.TryParse(txtArmor.Text, out var armor) ? armor : 0;
        _currentItem.Block = int.TryParse(txtBlock.Text, out var block) ? block : 0;
        _currentItem.Delay = int.TryParse(txtDelay.Text, out var delay) ? delay : 1000;

        _currentItem.Description = txtDescription.Text;
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个物品", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        SaveItemFromUI();

        var sql = $@"-- Item Template SQL
UPDATE item_template SET 
    class = {_currentItem.Class},
    subclass = {_currentItem.Subclass},
    name = '{_currentItem.Name.Replace("'", "''")}',
    displayid = {_currentItem.Displayid},
    Quality = {_currentItem.Quality},
    Flags = {_currentItem.Flags},
    BuyCount = {_currentItem.BuyCount},
    BuyPrice = {_currentItem.BuyPrice},
    SellPrice = {_currentItem.SellPrice},
    InventoryType = {_currentItem.InventoryType},
    AllowableClass = {_currentItem.AllowableClass},
    AllowableRace = {_currentItem.AllowableRace},
    ItemLevel = {_currentItem.ItemLevel},
    RequiredLevel = {_currentItem.RequiredLevel},
    RequiredSkill = {_currentItem.RequiredSkill},
    RequiredSkillRank = {_currentItem.RequiredSkillRank},
    requiredspell = {_currentItem.RequiredSpell},
    maxcount = {_currentItem.Maxcount},
    stackable = {_currentItem.Stackable},
    stat_type1 = {_currentItem.StatType1},
    stat_value1 = {_currentItem.StatValue1},
    dmg_min1 = {_currentItem.DmgMin1},
    dmg_max1 = {_currentItem.DmgMax1},
    dmg_type1 = {_currentItem.DmgType1},
    armor = {_currentItem.Armor},
    delay = {_currentItem.Delay},
    block = {_currentItem.Block},
    bonding = {_currentItem.Bonding},
    description = '{_currentItem.Description.Replace("'", "''")}'
WHERE entry = {_currentItem.Entry};

";

        var parentWindow = System.Windows.Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow)
        {
            mainWindow.MainContent.Content = new SqlEditorControl(sql);
        }
    }

    private void BtnLootQuery_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentItem == null)
        {
            System.Windows.MessageBox.Show("请先选择一个物品", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }
        
        if (_lootWindow == null || !_lootWindow.IsLoaded)
        {
            _lootWindow = new LootPreviewWindow(_currentItem.Entry, LootPreviewWindow.LootType.Item);
            _lootWindow.Closed += (s, args) => _lootWindow = null;
        }
        _lootWindow.Show();
        _lootWindow.Activate();
    }
}
