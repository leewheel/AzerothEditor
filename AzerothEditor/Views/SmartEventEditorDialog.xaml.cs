using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.Views
{
    public class EventGroupViewModel
    {
        public string Name { get; set; } = "";
        public List<EventItemViewModel> Events { get; set; } = new();
    }

    public class EventItemViewModel
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = "";
    }

    public partial class SmartEventEditorDialog : Window
    {
        public int SelectedEventId { get; private set; } = -1;
        public int EventId { get; private set; }
        public int Chance { get; private set; } = 100;
        public int Phases { get; private set; }
        public int Flags { get; private set; }
        public List<long> Parameters { get; } = new() { 0, 0, 0, 0, 0, 0 };

        private SmartEvent? _editingEvent;
        private SmartGenericJsonData? _selectedData;
        private List<TextBox> _paramTextBoxes = new();

        public SmartEventEditorDialog()
        {
            InitializeComponent();
            LoadGroups();
        }

        public SmartEventEditorDialog(SmartEvent ev) : this()
        {
            _editingEvent = ev;
            SelectedEventId = ev.Id;
            EventId = ev.Id;
            Chance = ev.Chance;
            Phases = ev.Phases;
            Flags = ev.Flags;
            for (int i = 0; i < Math.Min(6, ev.ParametersCount); i++)
                Parameters[i] = ev.GetParameter(i);
            txtChance.Text = Chance.ToString();
            txtPhases.Text = Phases.ToString();
            txtFlags.Text = Flags.ToString();
            SelectEvent(ev.Id);
        }

        private void LoadGroups()
        {
            var groups = SmartDataManager.Instance.EventGroups;
            var allEvents = SmartDataManager.Instance.Events;
            var viewModels = new List<EventGroupViewModel>();

            foreach (var group in groups)
            {
                var vm = new EventGroupViewModel { Name = group.Name };
                foreach (var memberName in group.Members)
                {
                    var evt = allEvents.FirstOrDefault(e => e.Name == memberName);
                    if (evt != null)
                    {
                        var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartEvent, evt.Id);
                        vm.Events.Add(new EventItemViewModel 
                        { 
                            Id = evt.Id, 
                            DisplayName = !string.IsNullOrEmpty(cnName) ? $"[{evt.Id}] {cnName}" : $"[{evt.Id}] {evt.NameReadable}"
                        });
                    }
                }
                if (vm.Events.Count > 0) viewModels.Add(vm);
            }

            var uncategorized = new EventGroupViewModel { Name = "其他 / Other" };
            var categorizedNames = groups.SelectMany(g => g.Members).ToHashSet();
            foreach (var evt in allEvents.Where(e => !categorizedNames.Contains(e.Name)))
            {
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartEvent, evt.Id);
                uncategorized.Events.Add(new EventItemViewModel 
                { 
                    Id = evt.Id, 
                    DisplayName = !string.IsNullOrEmpty(cnName) ? $"[{evt.Id}] {cnName}" : $"[{evt.Id}] {evt.NameReadable}"
                });
            }
            if (uncategorized.Events.Count > 0) viewModels.Add(uncategorized);

            icGroups.ItemsSource = viewModels;
        }

        private void SelectEvent(int id)
        {
            _selectedData = SmartDataManager.Instance.GetById(SmartScript.Data.SmartType.SmartEvent, id);
            if (_selectedData == null) return;

            var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartEvent, id);
            var cnDesc = SmartDataManager.Instance.GetCnDescription(SmartScript.Data.SmartType.SmartEvent, id);
            
            if (!string.IsNullOrEmpty(cnName))
                txtEventName.Text = $"[{id}] {cnName}";
            else
                txtEventName.Text = $"[{id}] {_selectedData.NameReadable}";
            
            if (!string.IsNullOrEmpty(cnDesc))
                txtEventDescription.Text = cnDesc;
            else
                txtEventDescription.Text = _selectedData.Description;
            
            SelectedEventId = id;

            gridParams.Children.Clear();
            gridParams.RowDefinitions.Clear();
            _paramTextBoxes.Clear();

            if (_selectedData.Parameters != null && _selectedData.Parameters.Count > 0)
            {
                for (int i = 0; i < _selectedData.Parameters.Count; i++)
                {
                    gridParams.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    var param = _selectedData.Parameters[i];
                    var sp = new StackPanel { Margin = new Thickness(0, 0, 5, 5) };
                    Grid.SetColumn(sp, i % 2);
                    Grid.SetRow(sp, i / 2);
                    sp.Children.Add(new TextBlock { Text = $"{param.Name}", Foreground = System.Windows.Media.Brushes.Cyan, FontSize = 11 });
                    var tb = new TextBox { Style = (Style)FindResource("SciFiTextBox"), Height = 26, Text = Parameters.Count > i ? Parameters[i].ToString() : "0" };
                    _paramTextBoxes.Add(tb);
                    sp.Children.Add(tb);
                    gridParams.Children.Add(sp);
                }
            }
        }

        private void btnEvent_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
                SelectEvent(id);
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var search = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(search)) { LoadGroups(); return; }
            var allEvents = SmartDataManager.Instance.Events.Where(ev => ev.Name.ToLower().Contains(search) || ev.NameReadable.ToLower().Contains(search) || ev.Id.ToString() == search).ToList();
            var items = allEvents.Select(ev => 
            {
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartEvent, ev.Id);
                return new EventItemViewModel
                {
                    Id = ev.Id,
                    DisplayName = !string.IsNullOrEmpty(cnName) ? $"[{ev.Id}] {cnName}" : $"[{ev.Id}] {ev.NameReadable}"
                };
            }).ToList();
            icGroups.ItemsSource = new List<EventGroupViewModel> { new EventGroupViewModel { Name = "搜索结果", Events = items } };
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedEventId < 0) { MessageBox.Show("请选择事件类型"); return; }
            Chance = int.TryParse(txtChance.Text, out var c) ? c : 100;
            Phases = int.TryParse(txtPhases.Text, out var p) ? p : 0;
            Flags = int.TryParse(txtFlags.Text, out var f) ? f : 0;
            for (int i = 0; i < _paramTextBoxes.Count && i < Parameters.Count; i++)
                Parameters[i] = long.TryParse(_paramTextBoxes[i].Text, out var v) ? v : 0;
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}
