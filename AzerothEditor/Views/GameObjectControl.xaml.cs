using System.Windows;
using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class GameObjectControl : UserControl
{
    private ObservableCollection<GameObjectTemplate> _gameObjects = new();
    private GameObjectTemplate? _currentGameObject;
    private GameObjectTemplateLocale? _currentGameObjectLocale;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 200;
    private bool _isLoading = false;
    private LootPreviewWindow? _lootWindow;

    public GameObjectControl()
    {
        InitializeComponent();
        lstGameObjects.ItemsSource = _gameObjects;
    }

    private async void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        _currentGameObject = new GameObjectTemplate
        {
            Entry = 900000,
            Size = 1
        };
        _currentGameObjectLocale = new GameObjectTemplateLocale
        {
            Entry = 900000,
            Locale = "zhCN",
            Name = string.Empty,
            CastBarCaption = string.Empty,
            Unk1 = string.Empty,
            VerifiedBuild = string.Empty
        };
        LoadGameObjectToUI(_currentGameObject, _currentGameObjectLocale);
    }

    private async void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        _currentPage = 1;
        await LoadGameObjectsAsync();
    }
    
    private async void BtnLoadMore_Click(object sender, RoutedEventArgs e)
    {
    }
    
    private async void BtnPrevPage_Click(object sender, RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            await LoadGameObjectsAsync();
        }
    }
    
    private async void BtnNextPage_Click(object sender, RoutedEventArgs e)
    {
        _currentPage++;
        await LoadGameObjectsAsync();
    }

    private async System.Threading.Tasks.Task LoadGameObjectsAsync()
    {
        if (_isLoading) return;
        
        try
        {
            _isLoading = true;
            _gameObjects.Clear();
            var searchText = txtSearch.Text.Trim();
            var showEmptyName = chkShowEmptyName.IsChecked == true;
            var offset = (_currentPage - 1) * PageSize;
            string query;
            string countQuery;
            
            var nameFilter = showEmptyName ? "" : " AND (g.name IS NOT NULL AND g.name != '')";
            
            if (string.IsNullOrEmpty(searchText))
            {
                countQuery = $"SELECT COUNT(*) FROM gameobject_template g WHERE 1=1{nameFilter}";
                query = $@"SELECT g.entry, g.name, COALESCE(l.Name, '') as NameLocale
                    FROM gameobject_template g
                    LEFT JOIN gameobject_template_locale l ON l.Entry = g.entry AND l.locale = 'zhCN'
                    WHERE 1=1{nameFilter}
                    ORDER BY g.entry
                    LIMIT {PageSize} OFFSET {offset}";
            }
            else
            {
                countQuery = $@"SELECT COUNT(*) FROM gameobject_template g
                    LEFT JOIN gameobject_template_locale l ON l.Entry = g.entry AND l.locale = 'zhCN'
                    WHERE (g.entry LIKE @search OR g.name LIKE @search OR l.Name LIKE @search){nameFilter}";
                query = $@"SELECT g.entry, g.name, COALESCE(l.Name, '') as NameLocale
                    FROM gameobject_template g
                    LEFT JOIN gameobject_template_locale l ON l.Entry = g.entry AND l.locale = 'zhCN'
                    WHERE (g.entry LIKE @search OR g.name LIKE @search OR l.Name LIKE @search){nameFilter}
                    ORDER BY g.entry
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
                var gameObject = new GameObjectTemplate
                {
                    Entry = Convert.ToInt32(row["entry"]),
                    Name = row["name"].ToString() ?? string.Empty,
                    DisplayName = row["NameLocale"].ToString() ?? string.Empty
                };
                _gameObjects.Add(gameObject);
            }
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载游戏对象列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async void lstGameObjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstGameObjects.SelectedItem is GameObjectTemplate selectedGameObject)
        {
            await LoadGameObjectDetailsAsync(selectedGameObject.Entry);
        }
    }

    private async System.Threading.Tasks.Task LoadGameObjectDetailsAsync(int entry)
    {
        try
        {
            var query = "SELECT * FROM gameobject_template WHERE entry = @entry";
            var parameters = new[]
            {
                new MySqlParameter("@entry", entry)
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentGameObject = new GameObjectTemplate
                {
                    Entry = GetInt32(row, "entry"),
                    Type = GetInt32(row, "type"),
                    DisplayId = GetInt32(row, "displayId"),
                    Name = GetString(row, "name"),
                    IconName = GetString(row, "IconName"),
                    CastBarCaption = GetString(row, "castBarCaption"),
                    Unk1 = GetString(row, "unk1"),
                    Size = GetSingle(row, "size"),
                    Data0 = GetInt32(row, "Data0"),
                    Data1 = GetInt32(row, "Data1"),
                    Data2 = GetInt32(row, "Data2"),
                    Data3 = GetInt32(row, "Data3"),
                    Data4 = GetInt32(row, "Data4"),
                    Data5 = GetInt32(row, "Data5"),
                    Data6 = GetInt32(row, "Data6"),
                    Data7 = GetInt32(row, "Data7"),
                    Data8 = GetInt32(row, "Data8"),
                    Data9 = GetInt32(row, "Data9"),
                    Data10 = GetInt32(row, "Data10"),
                    Data11 = GetInt32(row, "Data11"),
                    Data12 = GetInt32(row, "Data12"),
                    Data13 = GetInt32(row, "Data13"),
                    Data14 = GetInt32(row, "Data14"),
                    Data15 = GetInt32(row, "Data15"),
                    Data16 = GetInt32(row, "Data16"),
                    Data17 = GetInt32(row, "Data17"),
                    Data18 = GetInt32(row, "Data18"),
                    Data19 = GetInt32(row, "Data19"),
                    Data20 = GetInt32(row, "Data20"),
                    Data21 = GetInt32(row, "Data21"),
                    Data22 = GetInt32(row, "Data22"),
                    Data23 = GetInt32(row, "Data23"),
                    AiName = GetString(row, "AIName"),
                    ScriptName = GetString(row, "ScriptName"),
                    VerifiedBuild = GetInt32(row, "VerifiedBuild")
                };

                await LoadGameObjectLocaleAsync(entry);
                LoadGameObjectToUI(_currentGameObject, _currentGameObjectLocale);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载游戏对象详情失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    
    private int GetInt32(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return Convert.ToInt32(row[columnName]);
        }
        return 0;
    }
    
    private float GetSingle(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return Convert.ToSingle(row[columnName]);
        }
        return 0;
    }
    
    private string GetString(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return row[columnName].ToString() ?? string.Empty;
        }
        return string.Empty;
    }

    private async System.Threading.Tasks.Task LoadGameObjectLocaleAsync(int entry)
    {
        try
        {
            var query = "SELECT * FROM gameobject_template_locale WHERE Entry = @entry AND locale = @locale";
            var parameters = new[]
            {
                new MySqlParameter("@entry", entry),
                new MySqlParameter("@locale", "zhCN")
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                string nameValue = "";
                foreach (System.Data.DataColumn col in dt.Columns)
                {
                    if (col.ColumnName.ToLower() == "name")
                    {
                        nameValue = row[col].ToString() ?? "";
                        break;
                    }
                }
                
                _currentGameObjectLocale = new GameObjectTemplateLocale
                {
                    Entry = entry,
                    Locale = "zhCN",
                    Name = nameValue,
                    CastBarCaption = GetColumnValueIgnoreCase(row, "CastBarCaption"),
                    Unk1 = GetColumnValueIgnoreCase(row, "Unk1"),
                    VerifiedBuild = GetColumnValueIgnoreCase(row, "VerifiedBuild")
                };
            }
            else
            {
                _currentGameObjectLocale = new GameObjectTemplateLocale
                {
                    Entry = entry,
                    Locale = "zhCN",
                    Name = string.Empty,
                    CastBarCaption = string.Empty,
                    Unk1 = string.Empty,
                    VerifiedBuild = string.Empty
                };
            }
        }
        catch
        {
            _currentGameObjectLocale = new GameObjectTemplateLocale
            {
                Entry = entry,
                Locale = "zhCN",
                Name = string.Empty,
                CastBarCaption = string.Empty,
                Unk1 = string.Empty,
                VerifiedBuild = string.Empty
            };
        }
    }
    
    private string GetColumnValueIgnoreCase(System.Data.DataRow row, string columnName)
    {
        foreach (System.Data.DataColumn col in row.Table.Columns)
        {
            if (col.ColumnName.ToLower() == columnName.ToLower())
            {
                return row[col].ToString() ?? "";
            }
        }
        return "";
    }

    private void LoadGameObjectToUI(GameObjectTemplate gameObject, GameObjectTemplateLocale? gameObjectLocale = null)
    {
        txtEntry.Text = gameObject.Entry.ToString();
        txtName.Text = gameObject.Name;
        txtNameLocale.Text = gameObjectLocale?.Name ?? string.Empty;
        txtType.Text = gameObject.Type.ToString();
        txtDisplayId.Text = gameObject.DisplayId.ToString();
        txtIconName.Text = gameObject.IconName;
        txtCastBarCaption.Text = gameObject.CastBarCaption;
        txtCastBarCaptionLocale.Text = gameObjectLocale?.CastBarCaption ?? string.Empty;
        txtUnk1.Text = gameObject.Unk1;
        txtUnk1Locale.Text = gameObjectLocale?.Unk1 ?? string.Empty;
        txtSize.Text = gameObject.Size.ToString();
        txtData0.Text = gameObject.Data0.ToString();
        txtData1.Text = gameObject.Data1.ToString();
        txtData2.Text = gameObject.Data2.ToString();
        txtData3.Text = gameObject.Data3.ToString();
        txtData4.Text = gameObject.Data4.ToString();
        txtData5.Text = gameObject.Data5.ToString();
        txtData6.Text = gameObject.Data6.ToString();
        txtData7.Text = gameObject.Data7.ToString();
        txtData8.Text = gameObject.Data8.ToString();
        txtData9.Text = gameObject.Data9.ToString();
        txtData10.Text = gameObject.Data10.ToString();
        txtData11.Text = gameObject.Data11.ToString();
        txtData12.Text = gameObject.Data12.ToString();
        txtData13.Text = gameObject.Data13.ToString();
        txtData14.Text = gameObject.Data14.ToString();
        txtData15.Text = gameObject.Data15.ToString();
        txtData16.Text = gameObject.Data16.ToString();
        txtData17.Text = gameObject.Data17.ToString();
        txtData18.Text = gameObject.Data18.ToString();
        txtData19.Text = gameObject.Data19.ToString();
        txtData20.Text = gameObject.Data20.ToString();
        txtData21.Text = gameObject.Data21.ToString();
        txtData22.Text = gameObject.Data22.ToString();
        txtData23.Text = gameObject.Data23.ToString();
        txtAiName.Text = gameObject.AiName;
        txtScriptName.Text = gameObject.ScriptName;
        txtVerifiedBuild.Text = gameObject.VerifiedBuild.ToString();
    }

    private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (_currentGameObject == null)
        {
            MessageBox.Show("请先选择或新建一个游戏对象", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            SaveGameObjectFromUI();
            
            var checkQuery = "SELECT entry FROM gameobject_template WHERE entry = @entry";
            var checkParams = new[] { new MySqlParameter("@entry", _currentGameObject.Entry) };
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = @"UPDATE gameobject_template SET 
                    type = @type,
                    displayId = @displayId,
                    name = @name,
                    IconName = @IconName,
                    castBarCaption = @castBarCaption,
                    unk1 = @unk1,
                    size = @size,
                    Data0 = @Data0,
                    Data1 = @Data1,
                    Data2 = @Data2,
                    Data3 = @Data3,
                    Data4 = @Data4,
                    Data5 = @Data5,
                    Data6 = @Data6,
                    Data7 = @Data7,
                    Data8 = @Data8,
                    Data9 = @Data9,
                    Data10 = @Data10,
                    Data11 = @Data11,
                    Data12 = @Data12,
                    Data13 = @Data13,
                    Data14 = @Data14,
                    Data15 = @Data15,
                    Data16 = @Data16,
                    Data17 = @Data17,
                    Data18 = @Data18,
                    Data19 = @Data19,
                    Data20 = @Data20,
                    Data21 = @Data21,
                    Data22 = @Data22,
                    Data23 = @Data23,
                    AIName = @AIName,
                    ScriptName = @ScriptName,
                    VerifiedBuild = @VerifiedBuild
                    WHERE entry = @entry";
            }
            else
            {
                query = @"INSERT INTO gameobject_template (
                    entry, type, displayId, name, IconName, castBarCaption, unk1, size,
                    Data0, Data1, Data2, Data3, Data4, Data5, Data6, Data7, Data8, Data9,
                    Data10, Data11, Data12, Data13, Data14, Data15, Data16, Data17, Data18, Data19,
                    Data20, Data21, Data22, Data23, AIName, ScriptName, VerifiedBuild
                ) VALUES (
                    @entry, @type, @displayId, @name, @IconName, @castBarCaption, @unk1, @size,
                    @Data0, @Data1, @Data2, @Data3, @Data4, @Data5, @Data6, @Data7, @Data8, @Data9,
                    @Data10, @Data11, @Data12, @Data13, @Data14, @Data15, @Data16, @Data17, @Data18, @Data19,
                    @Data20, @Data21, @Data22, @Data23, @AIName, @ScriptName, @VerifiedBuild
                )";
            }

            var parameters = new[]
            {
                new MySqlParameter("@entry", _currentGameObject.Entry),
                new MySqlParameter("@type", _currentGameObject.Type),
                new MySqlParameter("@displayId", _currentGameObject.DisplayId),
                new MySqlParameter("@name", _currentGameObject.Name),
                new MySqlParameter("@IconName", _currentGameObject.IconName),
                new MySqlParameter("@castBarCaption", _currentGameObject.CastBarCaption),
                new MySqlParameter("@unk1", _currentGameObject.Unk1),
                new MySqlParameter("@size", _currentGameObject.Size),
                new MySqlParameter("@Data0", _currentGameObject.Data0),
                new MySqlParameter("@Data1", _currentGameObject.Data1),
                new MySqlParameter("@Data2", _currentGameObject.Data2),
                new MySqlParameter("@Data3", _currentGameObject.Data3),
                new MySqlParameter("@Data4", _currentGameObject.Data4),
                new MySqlParameter("@Data5", _currentGameObject.Data5),
                new MySqlParameter("@Data6", _currentGameObject.Data6),
                new MySqlParameter("@Data7", _currentGameObject.Data7),
                new MySqlParameter("@Data8", _currentGameObject.Data8),
                new MySqlParameter("@Data9", _currentGameObject.Data9),
                new MySqlParameter("@Data10", _currentGameObject.Data10),
                new MySqlParameter("@Data11", _currentGameObject.Data11),
                new MySqlParameter("@Data12", _currentGameObject.Data12),
                new MySqlParameter("@Data13", _currentGameObject.Data13),
                new MySqlParameter("@Data14", _currentGameObject.Data14),
                new MySqlParameter("@Data15", _currentGameObject.Data15),
                new MySqlParameter("@Data16", _currentGameObject.Data16),
                new MySqlParameter("@Data17", _currentGameObject.Data17),
                new MySqlParameter("@Data18", _currentGameObject.Data18),
                new MySqlParameter("@Data19", _currentGameObject.Data19),
                new MySqlParameter("@Data20", _currentGameObject.Data20),
                new MySqlParameter("@Data21", _currentGameObject.Data21),
                new MySqlParameter("@Data22", _currentGameObject.Data22),
                new MySqlParameter("@Data23", _currentGameObject.Data23),
                new MySqlParameter("@AIName", _currentGameObject.AiName),
                new MySqlParameter("@ScriptName", _currentGameObject.ScriptName),
                new MySqlParameter("@VerifiedBuild", _currentGameObject.VerifiedBuild)
            };

            await DatabaseService.ExecuteNonQueryAsync(query, parameters);
            
            if (_currentGameObjectLocale != null)
            {
                await SaveGameObjectLocaleAsync();
            }
            
            MessageBox.Show("保存成功！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async System.Threading.Tasks.Task SaveGameObjectLocaleAsync()
    {
        if (_currentGameObjectLocale == null) return;

        var checkQuery = "SELECT entry FROM gameobject_template_locale WHERE entry = @entry AND locale = @locale";
        var checkParams = new[]
        {
            new MySqlParameter("@entry", _currentGameObjectLocale.Entry),
            new MySqlParameter("@locale", "zhCN")
        };
        var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

        string query;
        if (checkDt.Rows.Count > 0)
        {
            query = @"UPDATE gameobject_template_locale SET 
                Name = @Name,
                CastBarCaption = @CastBarCaption,
                Unk1 = @Unk1,
                VerifiedBuild = @VerifiedBuild
                WHERE entry = @entry AND locale = @locale";
        }
        else
        {
            query = @"INSERT INTO gameobject_template_locale (entry, locale, Name, CastBarCaption, Unk1, VerifiedBuild) 
                VALUES (@entry, @locale, @Name, @CastBarCaption, @Unk1, @VerifiedBuild)";
        }

        var parameters = new[]
        {
            new MySqlParameter("@entry", _currentGameObjectLocale.Entry),
            new MySqlParameter("@locale", "zhCN"),
            new MySqlParameter("@Name", _currentGameObjectLocale.Name),
            new MySqlParameter("@CastBarCaption", _currentGameObjectLocale.CastBarCaption),
            new MySqlParameter("@Unk1", _currentGameObjectLocale.Unk1),
            new MySqlParameter("@VerifiedBuild", _currentGameObjectLocale.VerifiedBuild)
        };

        await DatabaseService.ExecuteNonQueryAsync(query, parameters);
    }

    private void SaveGameObjectFromUI()
    {
        if (_currentGameObject == null) return;

        _currentGameObject.Entry = int.TryParse(txtEntry.Text, out var entry) ? entry : 0;
        _currentGameObject.Name = txtName.Text;
        _currentGameObject.Type = int.TryParse(txtType.Text, out var type) ? type : 0;
        _currentGameObject.DisplayId = int.TryParse(txtDisplayId.Text, out var displayId) ? displayId : 0;
        _currentGameObject.IconName = txtIconName.Text;
        _currentGameObject.CastBarCaption = txtCastBarCaption.Text;
        _currentGameObject.Unk1 = txtUnk1.Text;
        _currentGameObject.Size = float.TryParse(txtSize.Text, out var size) ? size : 1;
        _currentGameObject.Data0 = int.TryParse(txtData0.Text, out var data0) ? data0 : 0;
        _currentGameObject.Data1 = int.TryParse(txtData1.Text, out var data1) ? data1 : 0;
        _currentGameObject.Data2 = int.TryParse(txtData2.Text, out var data2) ? data2 : 0;
        _currentGameObject.Data3 = int.TryParse(txtData3.Text, out var data3) ? data3 : 0;
        _currentGameObject.Data4 = int.TryParse(txtData4.Text, out var data4) ? data4 : 0;
        _currentGameObject.Data5 = int.TryParse(txtData5.Text, out var data5) ? data5 : 0;
        _currentGameObject.Data6 = int.TryParse(txtData6.Text, out var data6) ? data6 : 0;
        _currentGameObject.Data7 = int.TryParse(txtData7.Text, out var data7) ? data7 : 0;
        _currentGameObject.Data8 = int.TryParse(txtData8.Text, out var data8) ? data8 : 0;
        _currentGameObject.Data9 = int.TryParse(txtData9.Text, out var data9) ? data9 : 0;
        _currentGameObject.Data10 = int.TryParse(txtData10.Text, out var data10) ? data10 : 0;
        _currentGameObject.Data11 = int.TryParse(txtData11.Text, out var data11) ? data11 : 0;
        _currentGameObject.Data12 = int.TryParse(txtData12.Text, out var data12) ? data12 : 0;
        _currentGameObject.Data13 = int.TryParse(txtData13.Text, out var data13) ? data13 : 0;
        _currentGameObject.Data14 = int.TryParse(txtData14.Text, out var data14) ? data14 : 0;
        _currentGameObject.Data15 = int.TryParse(txtData15.Text, out var data15) ? data15 : 0;
        _currentGameObject.Data16 = int.TryParse(txtData16.Text, out var data16) ? data16 : 0;
        _currentGameObject.Data17 = int.TryParse(txtData17.Text, out var data17) ? data17 : 0;
        _currentGameObject.Data18 = int.TryParse(txtData18.Text, out var data18) ? data18 : 0;
        _currentGameObject.Data19 = int.TryParse(txtData19.Text, out var data19) ? data19 : 0;
        _currentGameObject.Data20 = int.TryParse(txtData20.Text, out var data20) ? data20 : 0;
        _currentGameObject.Data21 = int.TryParse(txtData21.Text, out var data21) ? data21 : 0;
        _currentGameObject.Data22 = int.TryParse(txtData22.Text, out var data22) ? data22 : 0;
        _currentGameObject.Data23 = int.TryParse(txtData23.Text, out var data23) ? data23 : 0;
        _currentGameObject.AiName = txtAiName.Text;
        _currentGameObject.ScriptName = txtScriptName.Text;
        _currentGameObject.VerifiedBuild = int.TryParse(txtVerifiedBuild.Text, out var verifiedBuild) ? verifiedBuild : 0;

        if (_currentGameObjectLocale != null)
        {
            _currentGameObjectLocale.Entry = _currentGameObject.Entry;
            _currentGameObjectLocale.Name = txtNameLocale.Text;
            _currentGameObjectLocale.CastBarCaption = txtCastBarCaptionLocale.Text;
            _currentGameObjectLocale.Unk1 = txtUnk1Locale.Text;
        }
    }

    private void BtnGenerateSql_Click(object sender, RoutedEventArgs e)
    {
        if (_currentGameObject == null)
        {
            MessageBox.Show("请先选择或新建一个游戏对象", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        SaveGameObjectFromUI();
        
        var sql = $@"-- 游戏对象模板 SQL
UPDATE gameobject_template SET 
    name = '{_currentGameObject.Name.Replace("'", "''")}',
    type = {_currentGameObject.Type},
    displayId = {_currentGameObject.DisplayId}
WHERE entry = {_currentGameObject.Entry};

";
        var parentWindow = Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow)
        {
            mainWindow.MainContent.Content = new SqlEditorControl(sql);
        }
    }

    private void BtnLootQuery_Click(object sender, RoutedEventArgs e)
    {
        if (_currentGameObject == null)
        {
            MessageBox.Show("请先选择一个游戏对象", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        
        if (_lootWindow == null || !_lootWindow.IsLoaded)
        {
            _lootWindow = new LootPreviewWindow(_currentGameObject.Entry, LootPreviewWindow.LootType.GameObject);
            _lootWindow.Closed += (s, args) => _lootWindow = null;
        }
        _lootWindow.Show();
        _lootWindow.Activate();
    }
}
