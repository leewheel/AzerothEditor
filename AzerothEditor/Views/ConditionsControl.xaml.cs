using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class ConditionsControl : UserControl
{
    private ObservableCollection<Conditions> _conditions = new();
    private Conditions? _currentCondition;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 100;
    private string _lastSearchText = "";

    public ConditionsControl()
    {
        InitializeComponent();
        lstConditions.ItemsSource = _conditions;
    }

    private void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentCondition = new Conditions();
        LoadConditionToUI(_currentCondition);
    }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage = 1;
        _lastSearchText = txtSearch.Text.Trim();
        _conditions.Clear();
        await LoadConditionsAsync();
    }

    private async void BtnPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            _conditions.Clear();
            await LoadConditionsAsync();
        }
    }

    private async void BtnNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var totalPages = (_totalCount + PageSize - 1) / PageSize;
        if (_currentPage < totalPages)
        {
            _currentPage++;
            _conditions.Clear();
            await LoadConditionsAsync();
        }
    }

    private async System.Threading.Tasks.Task LoadConditionsAsync()
    {
        try
        {
            var countQuery = string.IsNullOrEmpty(_lastSearchText)
                ? "SELECT COUNT(*) FROM conditions"
                : "SELECT COUNT(*) FROM conditions WHERE SourceTypeOrReferenceId LIKE @s OR SourceGroup LIKE @s OR SourceEntry LIKE @s";
            var countParams = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@s", $"%{_lastSearchText}%") };
            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, countParams);
            _totalCount = Convert.ToInt32(countResult);

            var offset = (_currentPage - 1) * PageSize;
            string query;

            if (string.IsNullOrEmpty(_lastSearchText))
            {
                query = $"SELECT * FROM conditions ORDER BY SourceTypeOrReferenceId, SourceGroup, SourceEntry, SourceId, ElseGroup LIMIT {PageSize} OFFSET {offset}";
            }
            else
            {
                query = $"SELECT * FROM conditions WHERE SourceTypeOrReferenceId LIKE @search OR SourceEntry LIKE @search OR Comment LIKE @search ORDER BY SourceTypeOrReferenceId, SourceGroup, SourceEntry LIMIT {PageSize} OFFSET {offset}";
            }

            var parameters = string.IsNullOrEmpty(_lastSearchText) ? Array.Empty<MySqlParameter>() : new[] { new MySqlParameter("@search", $"%{_lastSearchText}%") };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                _conditions.Add(new Conditions
                {
                    SourceTypeOrReferenceId = Convert.ToInt32(row["SourceTypeOrReferenceId"]),
                    SourceGroup = Convert.ToInt32(row["SourceGroup"]),
                    SourceEntry = Convert.ToInt32(row["SourceEntry"]),
                    SourceId = Convert.ToInt32(row["SourceId"]),
                    ElseGroup = Convert.ToInt32(row["ElseGroup"]),
                    ConditionTypeOrReference = Convert.ToInt32(row["ConditionTypeOrReference"]),
                    ConditionTarget = Convert.ToInt32(row["ConditionTarget"]),
                    ConditionValue1 = Convert.ToInt32(row["ConditionValue1"]),
                    ConditionValue2 = Convert.ToInt32(row["ConditionValue2"]),
                    ConditionValue3 = Convert.ToInt32(row["ConditionValue3"]),
                    NegativeCondition = Convert.ToInt32(row["NegativeCondition"]),
                    Comment = row["Comment"].ToString() ?? ""
                });
            }

            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载条件列表失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private async void lstConditions_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstConditions.SelectedItem is Conditions selected)
        {
            await LoadConditionDetailsAsync(selected.SourceTypeOrReferenceId, selected.SourceGroup, selected.SourceEntry, selected.SourceId, selected.ElseGroup);
        }
    }

    private async System.Threading.Tasks.Task LoadConditionDetailsAsync(int sourceType, int sourceGroup, int sourceEntry, int sourceId, int elseGroup)
    {
        try
        {
            var query = "SELECT * FROM conditions WHERE SourceTypeOrReferenceId = @st AND SourceGroup = @sg AND SourceEntry = @se AND SourceId = @si AND ElseGroup = @eg";
            var parameters = new[] { new MySqlParameter("@st", sourceType), new MySqlParameter("@sg", sourceGroup), new MySqlParameter("@se", sourceEntry), new MySqlParameter("@si", sourceId), new MySqlParameter("@eg", elseGroup) };
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentCondition = new Conditions
                {
                    SourceTypeOrReferenceId = Convert.ToInt32(row["SourceTypeOrReferenceId"]),
                    SourceGroup = Convert.ToInt32(row["SourceGroup"]),
                    SourceEntry = Convert.ToInt32(row["SourceEntry"]),
                    SourceId = Convert.ToInt32(row["SourceId"]),
                    ElseGroup = Convert.ToInt32(row["ElseGroup"]),
                    ConditionTypeOrReference = Convert.ToInt32(row["ConditionTypeOrReference"]),
                    ConditionTarget = Convert.ToInt32(row["ConditionTarget"]),
                    ConditionValue1 = Convert.ToInt32(row["ConditionValue1"]),
                    ConditionValue2 = Convert.ToInt32(row["ConditionValue2"]),
                    ConditionValue3 = Convert.ToInt32(row["ConditionValue3"]),
                    NegativeCondition = Convert.ToInt32(row["NegativeCondition"]),
                    Comment = row["Comment"].ToString() ?? ""
                };
                LoadConditionToUI(_currentCondition);
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载条件详情失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void LoadConditionToUI(Conditions c)
    {
        txtSourceTypeOrReferenceId.Text = c.SourceTypeOrReferenceId.ToString();
        txtSourceGroup.Text = c.SourceGroup.ToString();
        txtSourceEntry.Text = c.SourceEntry.ToString();
        txtSourceId.Text = c.SourceId.ToString();
        txtElseGroup.Text = c.ElseGroup.ToString();
        txtConditionTypeOrReference.Text = c.ConditionTypeOrReference.ToString();
        txtConditionTarget.Text = c.ConditionTarget.ToString();
        txtConditionValue1.Text = c.ConditionValue1.ToString();
        txtConditionValue2.Text = c.ConditionValue2.ToString();
        txtConditionValue3.Text = c.ConditionValue3.ToString();
        txtNegativeCondition.Text = c.NegativeCondition.ToString();
        txtComment.Text = c.Comment;
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentCondition == null) { System.Windows.MessageBox.Show("请先选择或新建一个条件", "提示"); return; }

        SaveConditionFromUI();

        try
        {
            var checkQuery = "SELECT 1 FROM conditions WHERE SourceTypeOrReferenceId = @st AND SourceGroup = @sg AND SourceEntry = @se AND SourceId = @si AND ElseGroup = @eg";
            var checkParams = new[] { new MySqlParameter("@st", _currentCondition.SourceTypeOrReferenceId), new MySqlParameter("@sg", _currentCondition.SourceGroup), new MySqlParameter("@se", _currentCondition.SourceEntry), new MySqlParameter("@si", _currentCondition.SourceId), new MySqlParameter("@eg", _currentCondition.ElseGroup) };
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = @"UPDATE conditions SET ConditionTypeOrReference = @ct, ConditionTarget = @ctg, ConditionValue1 = @cv1, ConditionValue2 = @cv2, ConditionValue3 = @cv3, NegativeCondition = @nc, Comment = @c WHERE SourceTypeOrReferenceId = @st AND SourceGroup = @sg AND SourceEntry = @se AND SourceId = @si AND ElseGroup = @eg";
            }
            else
            {
                query = @"INSERT INTO conditions (SourceTypeOrReferenceId, SourceGroup, SourceEntry, SourceId, ElseGroup, ConditionTypeOrReference, ConditionTarget, ConditionValue1, ConditionValue2, ConditionValue3, NegativeCondition, Comment) VALUES (@st, @sg, @se, @si, @eg, @ct, @ctg, @cv1, @cv2, @cv3, @nc, @c)";
            }

            var parameters = new[] {
                new MySqlParameter("@st", _currentCondition.SourceTypeOrReferenceId), new MySqlParameter("@sg", _currentCondition.SourceGroup),
                new MySqlParameter("@se", _currentCondition.SourceEntry), new MySqlParameter("@si", _currentCondition.SourceId),
                new MySqlParameter("@eg", _currentCondition.ElseGroup), new MySqlParameter("@ct", _currentCondition.ConditionTypeOrReference),
                new MySqlParameter("@ctg", _currentCondition.ConditionTarget), new MySqlParameter("@cv1", _currentCondition.ConditionValue1),
                new MySqlParameter("@cv2", _currentCondition.ConditionValue2), new MySqlParameter("@cv3", _currentCondition.ConditionValue3),
                new MySqlParameter("@nc", _currentCondition.NegativeCondition), new MySqlParameter("@c", _currentCondition.Comment)
            };

            await DatabaseService.ExecuteNonQueryAsync(query, parameters);
            System.Windows.MessageBox.Show("保存成功！", "提示");
        }
        catch (Exception ex) { System.Windows.MessageBox.Show($"保存失败: {ex.Message}", "错误"); }
    }

    private void SaveConditionFromUI()
    {
        if (_currentCondition == null) return;
        _currentCondition.SourceTypeOrReferenceId = int.TryParse(txtSourceTypeOrReferenceId.Text, out var st) ? st : 0;
        _currentCondition.SourceGroup = int.TryParse(txtSourceGroup.Text, out var sg) ? sg : 0;
        _currentCondition.SourceEntry = int.TryParse(txtSourceEntry.Text, out var se) ? se : 0;
        _currentCondition.SourceId = int.TryParse(txtSourceId.Text, out var si) ? si : 0;
        _currentCondition.ElseGroup = int.TryParse(txtElseGroup.Text, out var eg) ? eg : 0;
        _currentCondition.ConditionTypeOrReference = int.TryParse(txtConditionTypeOrReference.Text, out var ct) ? ct : 0;
        _currentCondition.ConditionTarget = int.TryParse(txtConditionTarget.Text, out var ctg) ? ctg : 0;
        _currentCondition.ConditionValue1 = int.TryParse(txtConditionValue1.Text, out var cv1) ? cv1 : 0;
        _currentCondition.ConditionValue2 = int.TryParse(txtConditionValue2.Text, out var cv2) ? cv2 : 0;
        _currentCondition.ConditionValue3 = int.TryParse(txtConditionValue3.Text, out var cv3) ? cv3 : 0;
        _currentCondition.NegativeCondition = int.TryParse(txtNegativeCondition.Text, out var nc) ? nc : 0;
        _currentCondition.Comment = txtComment.Text;
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentCondition == null) { System.Windows.MessageBox.Show("请先选择或新建一个条件", "提示"); return; }
        SaveConditionFromUI();

        var sql = $@"DELETE FROM conditions WHERE SourceTypeOrReferenceId = {_currentCondition.SourceTypeOrReferenceId} AND SourceGroup = {_currentCondition.SourceGroup} AND SourceEntry = {_currentCondition.SourceEntry} AND SourceId = {_currentCondition.SourceId} AND ElseGroup = {_currentCondition.ElseGroup};

INSERT INTO conditions (SourceTypeOrReferenceId, SourceGroup, SourceEntry, SourceId, ElseGroup, ConditionTypeOrReference, ConditionTarget, ConditionValue1, ConditionValue2, ConditionValue3, NegativeCondition, Comment)
VALUES ({_currentCondition.SourceTypeOrReferenceId}, {_currentCondition.SourceGroup}, {_currentCondition.SourceEntry}, {_currentCondition.SourceId}, {_currentCondition.ElseGroup}, {_currentCondition.ConditionTypeOrReference}, {_currentCondition.ConditionTarget}, {_currentCondition.ConditionValue1}, {_currentCondition.ConditionValue2}, {_currentCondition.ConditionValue3}, {_currentCondition.NegativeCondition}, '{_currentCondition.Comment.Replace("'", "''")}');
";

        if (System.Windows.Window.GetWindow(this) is MainWindow mainWindow) mainWindow.MainContent.Content = new SqlEditorControl(sql);
    }
}
