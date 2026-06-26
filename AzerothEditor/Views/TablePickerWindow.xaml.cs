using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace AzerothEditor.Views;

public class TableColumn
{
    public string Header { get; set; } = "";
    public string BindingPath { get; set; } = "";
    public int Width { get; set; } = 100;
    public bool IsReadOnly { get; set; } = true;
}

public class TablePickerViewModel : INotifyPropertyChanged
{
    private string _title = "选择数据";
    private string _searchText = "";
    private int _recordCount;
    private object? _selectedItem;
    
    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(nameof(Title)); }
    }
    
    public string SearchText
    {
        get => _searchText;
        set 
        { 
            _searchText = value; 
            OnPropertyChanged(nameof(SearchText));
            FilterItems();
        }
    }
    
    public int RecordCount
    {
        get => _recordCount;
        set { _recordCount = value; OnPropertyChanged(nameof(RecordCount)); }
    }
    
    public object? SelectedItem
    {
        get => _selectedItem;
        set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); }
    }
    
    public ObservableCollection<object> Items { get; } = new();
    public ObservableCollection<object> FilteredItems { get; } = new();
    public List<TableColumn> Columns { get; } = new();
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    
    private void FilterItems()
    {
        FilteredItems.Clear();
        var search = _searchText.ToLower().Trim();
        
        foreach (var item in Items)
        {
            if (string.IsNullOrEmpty(search))
            {
                FilteredItems.Add(item);
                continue;
            }
            
            var type = item.GetType();
            foreach (var prop in type.GetProperties())
            {
                var val = prop.GetValue(item);
                if (val != null && val.ToString()!.ToLower().Contains(search))
                {
                    FilteredItems.Add(item);
                    break;
                }
            }
        }
        
        RecordCount = FilteredItems.Count;
    }
    
    public void SetItems(IEnumerable<object> items, IEnumerable<TableColumn> columns)
    {
        Items.Clear();
        Columns.Clear();
        
        foreach (var col in columns)
            Columns.Add(col);
        
        foreach (var item in items)
            Items.Add(item);
        
        FilterItems();
    }
}

public partial class TablePickerWindow : Window
{
    private TablePickerViewModel _vm = new();
    private object? _result;
    private ICollectionView? _collectionView;
    
    public object? Result => _result;
    
    public TablePickerWindow()
    {
        InitializeComponent();
        DataContext = _vm;
    }
    
    public TablePickerWindow(string title, IEnumerable<object> items, IEnumerable<TableColumn> columns) : this()
    {
        _vm.Title = title;
        _vm.SetItems(items, columns);
        SetupDataGrid();
    }
    
    private void SetupDataGrid()
    {
        dgData.Columns.Clear();
        
        foreach (var col in _vm.Columns)
        {
            var column = new DataGridTextColumn
            {
                Header = col.Header,
                Binding = new Binding(col.BindingPath),
                Width = new DataGridLength(col.Width),
                IsReadOnly = col.IsReadOnly
            };
            dgData.Columns.Add(column);
        }
        
        _collectionView = CollectionViewSource.GetDefaultView(_vm.FilteredItems);
        dgData.ItemsSource = _collectionView;
        _vm.RecordCount = _vm.FilteredItems.Count;
    }
    
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        txtSearch.Focus();
    }
    
    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            _result = null;
            DialogResult = false;
            Close();
        }
        else if (e.Key == Key.Enter)
        {
            if (dgData.SelectedItem != null)
            {
                _result = dgData.SelectedItem;
                DialogResult = true;
                Close();
            }
        }
    }
    
    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }
    
    private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        var search = txtSearch.Text.Trim();
        txtSearchPlaceholder.Visibility = string.IsNullOrEmpty(search) ? Visibility.Visible : Visibility.Collapsed;
        
        _vm.SearchText = search;
        
        if (_collectionView != null)
            _collectionView.Refresh();
    }
    
    private void DgData_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (dgData.SelectedItem != null)
        {
            _result = dgData.SelectedItem;
            DialogResult = true;
            Close();
        }
    }
    
    private void DgData_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        btnOK.IsEnabled = dgData.SelectedItem != null;
        _vm.SelectedItem = dgData.SelectedItem;
    }
    
    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        _result = null;
        DialogResult = false;
        Close();
    }
    
    private void BtnOK_Click(object sender, RoutedEventArgs e)
    {
        if (dgData.SelectedItem != null)
        {
            _result = dgData.SelectedItem;
            DialogResult = true;
            Close();
        }
    }
    
    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        _result = null;
        DialogResult = false;
        Close();
    }
    
    public static T? Pick<T>(string title, IEnumerable<T> items, IEnumerable<TableColumn> columns) where T : class
    {
        var window = new TablePickerWindow(title, items.Cast<object>(), columns);
        var result = window.ShowDialog();
        if (result == true && window.Result is T t)
            return t;
        return null;
    }
    
    public static uint? PickId<T>(string title, IEnumerable<T> items, IEnumerable<TableColumn> columns, Func<T, uint> getId) where T : class
    {
        var result = Pick(title, items, columns);
        return result != null ? getId(result) : null;
    }
}
