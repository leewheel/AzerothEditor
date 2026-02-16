using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzerothEditor.Services;

namespace AzerothEditor.Views
{
    public class SaiCreatureItem
    {
        public int Entry { get; set; }
        public string NameEn { get; set; } = "";
        public string NameCn { get; set; } = "";
        public int EventCount { get; set; }
    }

    public partial class SaiCreaturePickerWindow : Window
    {
        private ObservableCollection<SaiCreatureItem> _allCreatures = new();
        private ObservableCollection<SaiCreatureItem> _filteredCreatures = new();
        private SaiCreatureItem? _selectedCreature;

        public int SelectedEntry { get; private set; }
        public string SelectedName { get; private set; } = "";

        public SaiCreaturePickerWindow()
        {
            InitializeComponent();
            LoadCreaturesAsync();
        }

        private async void LoadCreaturesAsync()
        {
            try
            {
                txtStatus.Text = "正在加载...";
                _allCreatures.Clear();
                _filteredCreatures.Clear();

                var sql = @"
                    SELECT DISTINCT ss.entryorguid AS entry, 
                           ct.name AS name_en,
                           COALESCE(ctl.Name, '') AS name_cn,
                           COUNT(DISTINCT ss.id) AS event_count
                    FROM smart_scripts ss
                    LEFT JOIN creature_template ct ON ct.entry = ss.entryorguid
                    LEFT JOIN creature_template_locale ctl ON ctl.entry = ct.entry AND ctl.Locale = 'zhCN'
                    WHERE ss.source_type = 0 AND ss.entryorguid > 0
                    GROUP BY ss.entryorguid, ct.name, ctl.Name
                    ORDER BY ss.entryorguid";

                var dt = await DatabaseService.ExecuteQueryAsync(sql);

                foreach (DataRow row in dt.Rows)
                {
                    _allCreatures.Add(new SaiCreatureItem
                    {
                        Entry = Convert.ToInt32(row["entry"]),
                        NameEn = row["name_en"]?.ToString() ?? "",
                        NameCn = row["name_cn"]?.ToString() ?? "",
                        EventCount = Convert.ToInt32(row["event_count"])
                    });
                }

                ApplyFilter("");
                txtStatus.Text = $"已加载 {_allCreatures.Count} 个具有SAI脚本的生物";
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"加载失败: {ex.Message}";
                MessageBox.Show($"加载失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter(string searchText)
        {
            _filteredCreatures.Clear();

            var query = _allCreatures.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lower = searchText.ToLower();
                query = query.Where(c => 
                    c.Entry.ToString().Contains(searchText) ||
                    c.NameEn.ToLower().Contains(lower) || 
                    c.NameCn.ToLower().Contains(lower));
            }

            foreach (var item in query)
                _filteredCreatures.Add(item);

            dgCreatures.ItemsSource = _filteredCreatures;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtPlaceholder.Visibility = string.IsNullOrEmpty(txtSearch.Text) ? Visibility.Visible : Visibility.Hidden;
            ApplyFilter(txtSearch.Text);
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadCreaturesAsync();
        }

        private void DgCreatures_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header = e.Row.GetIndex() + 1;
        }

        private void DgCreatures_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgCreatures.SelectedItem is SaiCreatureItem item)
            {
                SelectCreature(item);
            }
        }

        private void DgCreatures_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedCreature = dgCreatures.SelectedItem as SaiCreatureItem;
            btnSelect.IsEnabled = _selectedCreature != null;
        }

        private void BtnSelect_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCreature != null)
            {
                SelectCreature(_selectedCreature);
            }
        }

        private void SelectCreature(SaiCreatureItem item)
        {
            SelectedEntry = item.Entry;
            SelectedName = string.IsNullOrEmpty(item.NameCn) ? item.NameEn : $"{item.NameCn} ({item.NameEn})";
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
