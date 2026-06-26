using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace AzerothEditor.Views;

public class SmartTypeItem : INotifyPropertyChanged
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    public string Description { get; set; } = "";
    public string DescriptionCn { get; set; } = "";
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
    public string DisplayDescription => !string.IsNullOrEmpty(DescriptionCn) ? DescriptionCn : Description;
    
    public string DisplayText => $"{Id}: {DisplayName}";
    public string FullDisplayText => $"{Id}: {DisplayName}\n{DisplayDescription}";
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public partial class SmartTypePickerWindow : Window
{
    private ObservableCollection<SmartTypeItem> _allItems = new();
    private ICollectionView? _collectionView;
    private SmartTypeItem? _selectedItem;
    
    public SmartTypeItem? SelectedItem => _selectedItem;
    public int? SelectedId => _selectedItem?.Id;
    
    private string _title = "选择类型";
    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(nameof(Title)); }
    }
    
    public SmartTypePickerWindow()
    {
        InitializeComponent();
        DataContext = this;
    }
    
    public SmartTypePickerWindow(string title, IEnumerable<SmartTypeItem> items) : this()
    {
        Title = title;
        SetItems(items);
    }
    
    public void SetItems(IEnumerable<SmartTypeItem> items)
    {
        _allItems.Clear();
        foreach (var item in items)
            _allItems.Add(item);
        
        _collectionView = CollectionViewSource.GetDefaultView(_allItems);
        dgItems.ItemsSource = _collectionView;
        txtCount.Text = $"共 {_allItems.Count} 条记录";
    }
    
    private void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        txtSearch.Focus();
    }
    
    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }
    
    private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        var search = txtSearch.Text.Trim().ToLower();
        txtPlaceholder.Visibility = string.IsNullOrEmpty(search) ? Visibility.Visible : Visibility.Collapsed;
        
        if (_collectionView != null)
        {
            _collectionView.Filter = obj =>
            {
                if (string.IsNullOrEmpty(search))
                    return true;
                
                if (obj is SmartTypeItem item)
                {
                    return item.Id.ToString().Contains(search) ||
                           item.Name.ToLower().Contains(search) ||
                           item.NameCn.ToLower().Contains(search) ||
                           item.Description.ToLower().Contains(search) ||
                           item.DescriptionCn.ToLower().Contains(search);
                }
                return false;
            };
            _collectionView.Refresh();
            
            var count = _collectionView.Cast<object>().Count();
            txtCount.Text = $"共 {count} / {_allItems.Count} 条记录";
        }
    }
    
    private void DgItems_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (dgItems.SelectedItem is SmartTypeItem item)
        {
            _selectedItem = item;
            DialogResult = true;
            Close();
        }
    }
    
    private void DgItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        btnOK.IsEnabled = dgItems.SelectedItem != null;
        _selectedItem = dgItems.SelectedItem as SmartTypeItem;
        
        if (_selectedItem != null)
        {
            txtDescription.Text = _selectedItem.FullDisplayText;
        }
        else
        {
            txtDescription.Text = "";
        }
    }
    
    private void DgItems_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && dgItems.SelectedItem is SmartTypeItem item)
        {
            _selectedItem = item;
            DialogResult = true;
            Close();
        }
    }
    
    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
    
    private void BtnOK_Click(object sender, RoutedEventArgs e)
    {
        if (dgItems.SelectedItem is SmartTypeItem item)
        {
            _selectedItem = item;
            DialogResult = true;
            Close();
        }
    }
    
    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
    
    public static int? Pick(string title, IEnumerable<SmartTypeItem> items)
    {
        var window = new SmartTypePickerWindow(title, items);
        if (window.ShowDialog() == true)
            return window.SelectedId;
        return null;
    }
}
