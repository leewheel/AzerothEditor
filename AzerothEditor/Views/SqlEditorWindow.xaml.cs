using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using AzerothEditor.Services;

namespace AzerothEditor.Views;

public partial class SqlEditorWindow : Window
{
    public SqlEditorWindow()
    {
        InitializeComponent();
    }

    public SqlEditorWindow(string initialSql) : this()
    {
        txtSql.Text = initialSql;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
        }
        else
        {
            WindowState = WindowState.Maximized;
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void BtnExecute_Click(object sender, RoutedEventArgs e)
    {
        var sql = txtSql.Text.Trim();
        if (string.IsNullOrEmpty(sql))
        {
            MessageBox.Show("请输入 SQL 语句", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            if (sql.Trim().ToUpper().StartsWith("SELECT"))
            {
                var dt = await DatabaseService.ExecuteQueryAsync(sql);
                dgResults.ItemsSource = dt.DefaultView;
                MessageBox.Show($"查询成功，共 {dt.Rows.Count} 行", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                var affected = await DatabaseService.ExecuteNonQueryAsync(sql);
                MessageBox.Show($"执行成功，影响 {affected} 行", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"执行失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnClear_Click(object sender, RoutedEventArgs e)
    {
        txtSql.Clear();
        dgResults.ItemsSource = null;
    }

    private void BtnExport_Click(object sender, RoutedEventArgs e)
    {
        if (dgResults.ItemsSource == null)
        {
            MessageBox.Show("没有可导出的数据", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "CSV 文件 (*.csv)|*.csv|所有文件 (*.*)|*.*",
            Title = "导出查询结果"
        };

        if (dialog.ShowDialog() == true)
        {
            MessageBox.Show("导出功能开发中...", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
