using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AzerothEditor.SmartScript.Data;

namespace AzerothEditor.Views
{
    public class ParameterPickerItem
    {
        public int Id { get; set; }
        public string NameCn { get; set; } = "";
        public string NameEn { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public partial class ParameterPickerWindow : Window
    {
        public int SelectedId { get; private set; } = -1;
        private readonly SmartType _smartType;
        private readonly List<ParameterPickerItem> _allItems = new();
        private readonly ObservableCollection<ParameterPickerItem> _filteredItems = new();

        public ParameterPickerWindow(SmartType smartType, string title = "选择参数")
        {
            InitializeComponent();
            Title = title;
            _smartType = smartType;
            LoadItems();
            lbItems.ItemsSource = _filteredItems;
        }

        public ParameterPickerWindow(SmartType smartType, int currentId, string title = "选择参数") : this(smartType, title)
        {
            SelectedId = currentId;
            var item = _allItems.FirstOrDefault(i => i.Id == currentId);
            if (item != null)
            {
                lbItems.SelectedItem = item;
                lbItems.ScrollIntoView(item);
            }
        }

        private void LoadItems()
        {
            IReadOnlyList<SmartGenericJsonData> items = _smartType switch
            {
                SmartType.SmartEvent => SmartDataManager.Instance.Events,
                SmartType.SmartAction => SmartDataManager.Instance.Actions,
                SmartType.SmartTarget => SmartDataManager.Instance.Targets,
                _ => new List<SmartGenericJsonData>()
            };

            foreach (var item in items.OrderBy(i => i.Id))
            {
                var cnName = SmartDataManager.Instance.GetCnReadableName(_smartType, item.Id);
                var cnDesc = SmartDataManager.Instance.GetCnDescription(_smartType, item.Id);
                _allItems.Add(new ParameterPickerItem
                {
                    Id = item.Id,
                    NameCn = !string.IsNullOrEmpty(cnName) ? cnName : item.NameReadable,
                    NameEn = item.Name,
                    Description = !string.IsNullOrEmpty(cnDesc) ? cnDesc : item.Description
                });
            }

            _filteredItems.Clear();
            foreach (var item in _allItems)
                _filteredItems.Add(item);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var search = txtSearch.Text.Trim().ToLower();
            txtSearchPlaceholder.Visibility = string.IsNullOrEmpty(search) ? Visibility.Visible : Visibility.Collapsed;

            _filteredItems.Clear();
            var filtered = string.IsNullOrEmpty(search)
                ? _allItems
                : _allItems.Where(i =>
                    i.NameCn.ToLower().Contains(search) ||
                    i.NameEn.ToLower().Contains(search) ||
                    i.Id.ToString() == search).ToList();

            foreach (var item in filtered)
                _filteredItems.Add(item);
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
        }

        private void LbItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbItems.SelectedItem is ParameterPickerItem item)
            {
                SelectedId = item.Id;
                txtDescription.Text = item.Description;
                btnOK.IsEnabled = true;
            }
            else
            {
                SelectedId = -1;
                txtDescription.Text = "";
                btnOK.IsEnabled = false;
            }
        }

        private void LbItems_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lbItems.SelectedItem is ParameterPickerItem)
            {
                DialogResult = true;
                Close();
            }
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedId >= 0)
            {
                DialogResult = true;
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
