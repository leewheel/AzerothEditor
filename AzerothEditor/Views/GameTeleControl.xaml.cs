using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class GameTeleControl : UserControl
{
    private ObservableCollection<GameTele> _gameTeles = new();
    private GameTele? _currentGameTele;

    public GameTeleControl()
    {
        InitializeComponent();
        lstGameTeles.ItemsSource = _gameTeles;
    }

    private async void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentGameTele = new GameTele
        {
            Id = 900000,
            Name = string.Empty,
            PositionX = 0,
            PositionY = 0,
            PositionZ = 0,
            Orientation = 0,
            MapId = 0,
            Comment = string.Empty
        };
        LoadGameTeleToUI(_currentGameTele);
    }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        await LoadGameTelesAsync();
    }

    private async System.Threading.Tasks.Task LoadGameTelesAsync()
    {
        try
        {
            _gameTeles.Clear();
            var searchText = txtSearch.Text.Trim();
            string query;
            
            if (string.IsNullOrEmpty(searchText))
            {
                query = "SELECT id, name, position_x, position_y, position_z, orientation, map FROM game_tele LIMIT 100";
            }
            else
            {
                query = "SELECT id, name, position_x, position_y, position_z, orientation, map FROM game_tele WHERE id LIKE @search OR name LIKE @search LIMIT 100";
            }

            var parameters = string.IsNullOrEmpty(searchText) ? Array.Empty<MySqlParameter>() : new[]
            {
                new MySqlParameter("@search", $"%{searchText}%")
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            foreach (DataRow row in dt.Rows)
            {
                var gameTele = new GameTele
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString() ?? string.Empty,
                    PositionX = Convert.ToSingle(row["position_x"]),
                    PositionY = Convert.ToSingle(row["position_y"]),
                    PositionZ = Convert.ToSingle(row["position_z"]),
                    Orientation = Convert.ToSingle(row["orientation"]),
                    MapId = Convert.ToInt32(row["map"]),
                    Comment = ""
                };
                _gameTeles.Add(gameTele);
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载传送点列表失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private async void lstGameTeles_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstGameTeles.SelectedItem is GameTele selectedGameTele)
        {
            await LoadGameTeleDetailsAsync(selectedGameTele.Id);
        }
    }

    private async System.Threading.Tasks.Task LoadGameTeleDetailsAsync(int id)
    {
        try
        {
            var query = "SELECT id, name, position_x, position_y, position_z, orientation, map FROM game_tele WHERE id = @id";
            var parameters = new[]
            {
                new MySqlParameter("@id", id)
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentGameTele = new GameTele
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString() ?? string.Empty,
                    PositionX = Convert.ToSingle(row["position_x"]),
                    PositionY = Convert.ToSingle(row["position_y"]),
                    PositionZ = Convert.ToSingle(row["position_z"]),
                    Orientation = Convert.ToSingle(row["orientation"]),
                    MapId = Convert.ToInt32(row["map"]),
                    Comment = ""
                };
                LoadGameTeleToUI(_currentGameTele);
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载传送点详情失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void LoadGameTeleToUI(GameTele gameTele)
    {
        txtId.Text = gameTele.Id.ToString();
        txtName.Text = gameTele.Name;
        txtMapId.Text = gameTele.MapId.ToString();
        txtPositionX.Text = gameTele.PositionX.ToString();
        txtPositionY.Text = gameTele.PositionY.ToString();
        txtPositionZ.Text = gameTele.PositionZ.ToString();
        txtOrientation.Text = gameTele.Orientation.ToString();
        txtComment.Text = gameTele.Comment;
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentGameTele == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个传送点", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        try
        {
            SaveGameTeleFromUI();
            
            var checkQuery = "SELECT id FROM game_tele WHERE id = @id";
            var checkParams = new[] { new MySqlParameter("@id", _currentGameTele.Id) };
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = @"UPDATE game_tele SET 
                    name = @name,
                    position_x = @position_x,
                    position_y = @position_y,
                    position_z = @position_z,
                    orientation = @orientation,
                    map = @map
                    WHERE id = @id";
            }
            else
            {
                query = @"INSERT INTO game_tele (id, name, position_x, position_y, position_z, orientation, map) 
                    VALUES (@id, @name, @position_x, @position_y, @position_z, @orientation, @map)";
            }

            var parameters = new[]
            {
                new MySqlParameter("@id", _currentGameTele.Id),
                new MySqlParameter("@name", _currentGameTele.Name),
                new MySqlParameter("@position_x", _currentGameTele.PositionX),
                new MySqlParameter("@position_y", _currentGameTele.PositionY),
                new MySqlParameter("@position_z", _currentGameTele.PositionZ),
                new MySqlParameter("@orientation", _currentGameTele.Orientation),
                new MySqlParameter("@map", _currentGameTele.MapId)
            };

            await DatabaseService.ExecuteNonQueryAsync(query, parameters);
            System.Windows.MessageBox.Show("保存成功！", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"保存失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void SaveGameTeleFromUI()
    {
        if (_currentGameTele == null) return;

        _currentGameTele.Id = int.TryParse(txtId.Text, out var id) ? id : 0;
        _currentGameTele.Name = txtName.Text;
        _currentGameTele.MapId = int.TryParse(txtMapId.Text, out var mapId) ? mapId : 0;
        _currentGameTele.PositionX = float.TryParse(txtPositionX.Text, out var positionX) ? positionX : 0;
        _currentGameTele.PositionY = float.TryParse(txtPositionY.Text, out var positionY) ? positionY : 0;
        _currentGameTele.PositionZ = float.TryParse(txtPositionZ.Text, out var positionZ) ? positionZ : 0;
        _currentGameTele.Orientation = float.TryParse(txtOrientation.Text, out var orientation) ? orientation : 0;
        _currentGameTele.Comment = txtComment.Text;
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentGameTele == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个传送点", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        SaveGameTeleFromUI();
        
        var sql = $@"-- 传送点 SQL
DELETE FROM game_tele WHERE id = {_currentGameTele.Id};
INSERT INTO game_tele (id, name, position_x, position_y, position_z, orientation, map) 
VALUES ({_currentGameTele.Id}, '{_currentGameTele.Name.Replace("'", "''")}', {_currentGameTele.PositionX}, {_currentGameTele.PositionY}, {_currentGameTele.PositionZ}, {_currentGameTele.Orientation}, {_currentGameTele.MapId});

";
        var parentWindow = System.Windows.Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow)
        {
            mainWindow.MainContent.Content = new SqlEditorControl(sql);
        }
    }
}
