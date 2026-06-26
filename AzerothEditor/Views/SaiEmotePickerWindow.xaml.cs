using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AzerothEditor.Services;

namespace AzerothEditor.Views
{
    public partial class SaiEmotePickerWindow : Window, INotifyPropertyChanged
    {
        public int SelectedEmoteId { get; private set; } = -1;
        private ObservableCollection<EmoteItem> _allEmotes = new();
        private ObservableCollection<EmoteItem> _filteredEmotes = new();
        
        public ObservableCollection<EmoteItem> FilteredEmotes
        {
            get => _filteredEmotes;
            set { _filteredEmotes = value; OnPropertyChanged(nameof(FilteredEmotes)); }
        }
        
        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; FilterEmotes(); }
        }

        public SaiEmotePickerWindow()
        {
            InitializeComponent();
            DataContext = this;
            LoadEmotes();
        }

        private void LoadEmotes()
        {
            _allEmotes.Clear();
            foreach (var emote in DbcStore.Emotes.Values.OrderBy(e => e.Id))
            {
                _allEmotes.Add(new EmoteItem
                {
                    Id = (int)emote.Id,
                    Name = emote.Name ?? ""
                });
            }
            FilteredEmotes = new ObservableCollection<EmoteItem>(_allEmotes);
        }

        private void FilterEmotes()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredEmotes = new ObservableCollection<EmoteItem>(_allEmotes);
            }
            else
            {
                var search = SearchText.ToLower();
                FilteredEmotes = new ObservableCollection<EmoteItem>(
                    _allEmotes.Where(e => 
                        e.Id.ToString().Contains(search) ||
                        e.Name.ToLower().Contains(search)
                    ));
            }
        }

        private void dgEmotes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgEmotes.SelectedItem is EmoteItem item)
            {
                SelectedEmoteId = item.Id;
                DialogResult = true;
                Close();
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmotes.SelectedItem is EmoteItem item)
            {
                SelectedEmoteId = item.Id;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("请选择一个表情");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class EmoteItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}
