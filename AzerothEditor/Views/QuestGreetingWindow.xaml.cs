using System.Windows;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class QuestGreetingWindow : Window
{
    private ObservableCollection<QuestGreetingItem> _items = new();
    private QuestGreetingItem? _currentItem;
    private int _currentIndex = 0;
    private const string LOCALE = "zhCN";

    public QuestGreetingWindow()
    {
        InitializeComponent();
        Loaded += QuestGreetingWindow_Loaded;
    }

    private async void QuestGreetingWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    private async System.Threading.Tasks.Task LoadDataAsync()
    {
        try
        {
            _items.Clear();
            var dt = await DatabaseService.ExecuteQueryAsync("SELECT * FROM quest_greeting ORDER BY ID, Type");
            foreach (DataRow r in dt.Rows)
            {
                _items.Add(new QuestGreetingItem
                {
                    Id = GetInt(r, "ID"),
                    Type = GetInt(r, "Type"),
                    GreetEmoteType = GetInt(r, "GreetEmoteType"),
                    GreetEmoteDelay = GetInt(r, "GreetEmoteDelay"),
                    Greeting = GetStr(r, "Greeting"),
                    VerifiedBuild = GetInt(r, "VerifiedBuild")
                });
            }

            if (_items.Count > 0)
            {
                _currentIndex = 0;
                await LoadCurrentItemAsync();
            }
            else
            {
                txtPageInfo.Text = "无数据";
                btnPrev.IsEnabled = false;
                btnNext.IsEnabled = false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载数据失败: {ex.Message}");
        }
    }

    private async System.Threading.Tasks.Task LoadCurrentItemAsync()
    {
        if (_items.Count == 0 || _currentIndex < 0 || _currentIndex >= _items.Count) return;

        _currentItem = _items[_currentIndex];
        txtId.Text = _currentItem.Id.ToString();
        txtType.Text = _currentItem.Type.ToString();
        txtEmoteType.Text = _currentItem.GreetEmoteType.ToString();
        txtEmoteDelay.Text = _currentItem.GreetEmoteDelay.ToString();
        txtGreeting.Text = _currentItem.Greeting;

        await LoadLocaleAsync();

        txtPageInfo.Text = $"第 {_currentIndex + 1} / {_items.Count} 条";
        btnPrev.IsEnabled = _currentIndex > 0;
        btnNext.IsEnabled = _currentIndex < _items.Count - 1;
    }

    private async System.Threading.Tasks.Task LoadLocaleAsync()
    {
        if (_currentItem == null) return;
        txtGreetingLocale.Text = "";
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(
                "SELECT Greeting FROM quest_greeting_locale WHERE ID = @id AND Type = @type AND locale = @locale",
                new MySqlParameter("@id", _currentItem.Id),
                new MySqlParameter("@type", _currentItem.Type),
                new MySqlParameter("@locale", LOCALE));
            if (dt.Rows.Count > 0)
            {
                txtGreetingLocale.Text = GetStr(dt.Rows[0], "Greeting");
            }
        }
        catch { }
    }

    private async void BtnPrev_Click(object sender, RoutedEventArgs e)
    {
        if (_currentIndex > 0)
        {
            _currentIndex--;
            await LoadCurrentItemAsync();
        }
    }

    private async void BtnNext_Click(object sender, RoutedEventArgs e)
    {
        if (_currentIndex < _items.Count - 1)
        {
            _currentIndex++;
            await LoadCurrentItemAsync();
        }
    }

    private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (_currentItem == null) return;

        SaveFromUI();

        try
        {
            await DatabaseService.ExecuteNonQueryAsync(
                "UPDATE quest_greeting SET Type=@t,GreetEmoteType=@et,GreetEmoteDelay=@ed,Greeting=@g WHERE ID=@id",
                new MySqlParameter("@id", _currentItem.Id),
                new MySqlParameter("@t", _currentItem.Type),
                new MySqlParameter("@et", _currentItem.GreetEmoteType),
                new MySqlParameter("@ed", _currentItem.GreetEmoteDelay),
                new MySqlParameter("@g", _currentItem.Greeting));

            var countObj = await DatabaseService.ExecuteScalarAsync(
                "SELECT COUNT(*) FROM quest_greeting_locale WHERE ID = @id AND Type = @type AND locale = @locale",
                new MySqlParameter("@id", _currentItem.Id),
                new MySqlParameter("@type", _currentItem.Type),
                new MySqlParameter("@locale", LOCALE));
            var count = Convert.ToInt32(countObj);

            if (!string.IsNullOrEmpty(_currentItem.GreetingLocale))
            {
                if (count > 0)
                {
                    await DatabaseService.ExecuteNonQueryAsync(
                        "UPDATE quest_greeting_locale SET Greeting=@g WHERE ID=@id AND Type=@type AND locale=@locale",
                        new MySqlParameter("@id", _currentItem.Id),
                        new MySqlParameter("@type", _currentItem.Type),
                        new MySqlParameter("@locale", LOCALE),
                        new MySqlParameter("@g", _currentItem.GreetingLocale));
                }
                else
                {
                    await DatabaseService.ExecuteNonQueryAsync(
                        "INSERT INTO quest_greeting_locale (ID, Type, locale, Greeting) VALUES (@id, @type, @locale, @g)",
                        new MySqlParameter("@id", _currentItem.Id),
                        new MySqlParameter("@type", _currentItem.Type),
                        new MySqlParameter("@locale", LOCALE),
                        new MySqlParameter("@g", _currentItem.GreetingLocale));
                }
            }

            MessageBox.Show("保存成功！");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存失败: {ex.Message}");
        }
    }

    private void SaveFromUI()
    {
        if (_currentItem == null) return;
        _currentItem.Type = int.TryParse(txtType.Text, out var t) ? t : 0;
        _currentItem.GreetEmoteType = int.TryParse(txtEmoteType.Text, out var et) ? et : 0;
        _currentItem.GreetEmoteDelay = int.TryParse(txtEmoteDelay.Text, out var ed) ? ed : 0;
        _currentItem.Greeting = txtGreeting.Text;
        _currentItem.GreetingLocale = txtGreetingLocale.Text;
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
    private string GetStr(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";
}

public class QuestGreetingItem
{
    public int Id { get; set; }
    public int Type { get; set; }
    public int GreetEmoteType { get; set; }
    public int GreetEmoteDelay { get; set; }
    public string Greeting { get; set; } = "";
    public string GreetingLocale { get; set; } = "";
    public int VerifiedBuild { get; set; }
}
