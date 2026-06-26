using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AzerothEditor.Services;

namespace AzerothEditor.Views
{
    public partial class SaiSpellPickerWindow : Window
    {
        public int SelectedSpellId { get; private set; }
        private List<SpellPickerItem> _allSpells = new();
        private List<SpellPickerItem> _filteredSpells = new();
        private int _currentPage = 1;
        private int _pageSize = 500;
        private int _totalPages = 1;

        public SaiSpellPickerWindow()
        {
            InitializeComponent();
            LoadSpells();
        }

        private void LoadSpells()
        {
            _allSpells.Clear();
            foreach (var spell in DbcStore.Spells.Values.OrderBy(s => s.Id))
            {
                _allSpells.Add(new SpellPickerItem
                {
                    Id = (int)spell.Id,
                    Name = spell.Name ?? ""
                });
            }
            _filteredSpells = _allSpells;
            UpdatePage();
        }

        private void UpdatePage()
        {
            _totalPages = (_filteredSpells.Count + _pageSize - 1) / _pageSize;
            if (_totalPages < 1) _totalPages = 1;
            if (_currentPage > _totalPages) _currentPage = _totalPages;
            if (_currentPage < 1) _currentPage = 1;
            
            var pageData = _filteredSpells
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();
            
            dgSpells.ItemsSource = pageData;
            txtPage.Text = $"第 {_currentPage}/{_totalPages} 页";
            txtCount.Text = $"共 {_filteredSpells.Count} 条";
            
            btnPrev.IsEnabled = _currentPage > 1;
            btnNext.IsEnabled = _currentPage < _totalPages;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var search = txtSearch.Text.Trim().ToLower();
            
            if (string.IsNullOrEmpty(search))
            {
                _filteredSpells = _allSpells;
            }
            else
            {
                _filteredSpells = _allSpells.Where(s => 
                    s.Id.ToString().Contains(search) ||
                    s.Name.ToLower().Contains(search)
                ).ToList();
            }
            
            _currentPage = 1;
            UpdatePage();
        }

        private void btnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                UpdatePage();
            }
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                UpdatePage();
            }
        }

        private void dgSpells_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgSpells.SelectedItem is SpellPickerItem item)
            {
                SelectedSpellId = item.Id;
                DialogResult = true;
                Close();
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (dgSpells.SelectedItem is SpellPickerItem item)
            {
                SelectedSpellId = item.Id;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("请选择一个法术");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    public class SpellPickerItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}
