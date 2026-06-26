using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;

namespace AzerothEditor.Views
{
    public partial class SaiCreatureTextPickerWindow : Window, INotifyPropertyChanged
    {
        public int SelectedGroupId { get; private set; } = -1;
        private uint _entry;
        private ObservableCollection<CreatureTextItem> _texts = new();
        private CreatureTextItem? _selectedItem;
        
        public ObservableCollection<CreatureTextItem> Texts
        {
            get => _texts;
            set { _texts = value; OnPropertyChanged(nameof(Texts)); }
        }

        public SaiCreatureTextPickerWindow(uint entry)
        {
            InitializeComponent();
            DataContext = this;
            _entry = entry;
            LoadTexts();
        }

        private async void LoadTexts()
        {
            _texts.Clear();
            
            if (!GameDataService.Instance.CreatureTexts.TryGetValue(_entry, out var texts))
            {
                await GameDataService.Instance.LoadCreatureTextsAsync(_entry);
                GameDataService.Instance.CreatureTexts.TryGetValue(_entry, out texts);
            }
            
            if (texts == null || texts.Count == 0)
            {
                txtStatus.Text = $"生物 {_entry} 没有creature_text数据";
                dgTexts.ItemsSource = _texts;
                return;
            }
            
            txtStatus.Text = $"生物 {_entry} 共有 {texts.Count} 条文本";
            
            foreach (var text in texts.OrderBy(t => t.GroupId).ThenBy(t => t.Id))
            {
                var textCn = text.TextCn ?? "";
                var displayText = text.Text ?? "";
                
                if (string.IsNullOrWhiteSpace(displayText))
                    displayText = "[空文本]";
                
                _texts.Add(new CreatureTextItem
                {
                    CreatureId = _entry,
                    GroupId = (int)text.GroupId,
                    Id = (int)text.Id,
                    Text = displayText,
                    TextCn = textCn,
                    Type = text.Type.ToString(),
                    Language = text.Language.ToString(),
                    Emote = text.Emote
                });
            }
            
            dgTexts.ItemsSource = _texts;
        }

        private void dgTexts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgTexts.SelectedItem is CreatureTextItem item)
            {
                _selectedItem = item;
                txtEditCn.Text = item.TextCn;
                txtEditTarget.Text = $" - 生物 {item.CreatureId}, 组 {item.GroupId}, ID {item.Id}";
            }
            else
            {
                _selectedItem = null;
                txtEditCn.Text = "";
                txtEditTarget.Text = " - 请先选择一条文本";
            }
        }

        private async void btnSaveCn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
            {
                MessageBox.Show("请先选择一条文本");
                return;
            }
            
            var newCnText = txtEditCn.Text.Trim();
            
            try
            {
                var checkDt = await DatabaseService.ExecuteQueryAsync(
                    "SELECT 1 FROM creature_text_locale WHERE CreatureId = @cid AND GroupId = @gid AND ID = @id AND locale = 'zhCN' LIMIT 1",
                    new MySqlParameter("@cid", _selectedItem.CreatureId),
                    new MySqlParameter("@gid", _selectedItem.GroupId),
                    new MySqlParameter("@id", _selectedItem.Id)
                );
                
                if (checkDt.Rows.Count > 0)
                {
                    await DatabaseService.ExecuteNonQueryAsync(
                        "UPDATE creature_text_locale SET Text = @text WHERE CreatureId = @cid AND GroupId = @gid AND ID = @id AND locale = 'zhCN'",
                        new MySqlParameter("@text", newCnText),
                        new MySqlParameter("@cid", _selectedItem.CreatureId),
                        new MySqlParameter("@gid", _selectedItem.GroupId),
                        new MySqlParameter("@id", _selectedItem.Id)
                    );
                }
                else
                {
                    await DatabaseService.ExecuteNonQueryAsync(
                        "INSERT INTO creature_text_locale (CreatureId, GroupId, ID, locale, Text) VALUES (@cid, @gid, @id, 'zhCN', @text)",
                        new MySqlParameter("@text", newCnText),
                        new MySqlParameter("@cid", _selectedItem.CreatureId),
                        new MySqlParameter("@gid", _selectedItem.GroupId),
                        new MySqlParameter("@id", _selectedItem.Id)
                    );
                }
                
                _selectedItem.TextCn = newCnText;
                dgTexts.Items.Refresh();
                
                if (GameDataService.Instance.CreatureTexts.TryGetValue(_entry, out var texts))
                {
                    var entry = texts.FirstOrDefault(t => t.GroupId == _selectedItem.GroupId && t.Id == _selectedItem.Id);
                    if (entry != null)
                        entry.TextCn = newCnText;
                }
                
                MessageBox.Show("保存成功！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}");
            }
        }

        private void dgTexts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgTexts.SelectedItem is CreatureTextItem item)
            {
                SelectedGroupId = item.GroupId;
                DialogResult = true;
                Close();
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (dgTexts.SelectedItem is CreatureTextItem item)
            {
                SelectedGroupId = item.GroupId;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("请选择一个文本");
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

    public class CreatureTextItem : INotifyPropertyChanged
    {
        public uint CreatureId { get; set; }
        public int GroupId { get; set; }
        public int Id { get; set; }
        public string Text { get; set; } = "";
        
        private string _textCn = "";
        public string TextCn 
        { 
            get => _textCn; 
            set { _textCn = value; OnPropertyChanged(nameof(TextCn)); }
        }
        
        public string Type { get; set; } = "";
        public string Language { get; set; } = "";
        public int Emote { get; set; }
        
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
