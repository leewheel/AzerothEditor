using System.Windows;
using MySql.Data.MySqlClient;

namespace AzerothEditor.Views;

public partial class ConnectionWindow : Window
{
    public bool IsConnected { get; private set; }
    public string ConnectionString { get; private set; } = string.Empty;

    public ConnectionWindow()
    {
        InitializeComponent();
        LoadConfig();
    }

    private void LoadConfig()
    {
        var config = Services.ConfigManager.LoadConnectionConfig();
        if (config != null)
        {
            txtHost.Text = config.Host;
            txtPort.Text = config.Port.ToString();
            txtUsername.Text = config.Username;
            txtPassword.Password = config.Password;
            txtDatabase.Text = config.Database;
        }
    }

    private void SaveConfig()
    {
        if (chkSaveConfig.IsChecked == true)
        {
            var config = new Models.ConnectionConfig
            {
                Host = txtHost.Text,
                Port = int.TryParse(txtPort.Text, out var port) ? port : 3306,
                Username = txtUsername.Text,
                Password = txtPassword.Password,
                Database = txtDatabase.Text
            };
            Services.ConfigManager.SaveConnectionConfig(config);
        }
    }

    private string BuildConnectionString()
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = txtHost.Text,
            Port = uint.TryParse(txtPort.Text, out var port) ? port : 3306,
            UserID = txtUsername.Text,
            Password = txtPassword.Password,
            Database = txtDatabase.Text,
            CharacterSet = "utf8mb4",
            ConnectionTimeout = 10
        };
        return builder.ConnectionString;
    }

    private async void BtnTest_Click(object sender, RoutedEventArgs e)
    {
        txtStatus.Text = "正在测试连接...";
        btnTest.IsEnabled = false;
        btnConnect.IsEnabled = false;

        try
        {
            var connString = BuildConnectionString();
            using var conn = new MySqlConnection(connString);
            await conn.OpenAsync();
            txtStatus.Text = "连接成功！";
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
        }
        catch (Exception ex)
        {
            txtStatus.Text = $"连接失败：{ex.Message}";
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
        }
        finally
        {
            btnTest.IsEnabled = true;
            btnConnect.IsEnabled = true;
        }
    }

    private async void BtnConnect_Click(object sender, RoutedEventArgs e)
    {
        txtStatus.Text = "正在连接...";
        btnTest.IsEnabled = false;
        btnConnect.IsEnabled = false;

        try
        {
            ConnectionString = BuildConnectionString();
            await Services.DatabaseService.ConnectAsync(ConnectionString);
            SaveConfig();
            IsConnected = true;
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            txtStatus.Text = $"连接失败：{ex.Message}";
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
            btnTest.IsEnabled = true;
            btnConnect.IsEnabled = true;
        }
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
