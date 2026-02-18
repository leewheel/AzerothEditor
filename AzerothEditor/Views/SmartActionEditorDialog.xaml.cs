using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.Views
{
    public class ActionGroupViewModel
    {
        public string Name { get; set; } = "";
        public List<ActionItemViewModel> Actions { get; set; } = new();
    }

    public class ActionItemViewModel
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = "";
    }

    public partial class SmartActionEditorDialog : Window
    {
        public int SelectedActionId { get; private set; } = -1;
        public int SelectedTargetId { get; private set; } = 0;
        public string Comment { get; private set; } = "";
        public float TargetX { get; private set; }
        public float TargetY { get; private set; }
        public float TargetZ { get; private set; }
        public float TargetO { get; private set; }
        public List<long> Parameters { get; } = new() { 0, 0, 0, 0, 0, 0, 0 };
        public List<long> TargetParameters { get; } = new() { 0, 0, 0, 0 };

        private SmartAction? _editingAction;
        private SmartGenericJsonData? _selectedData;
        private SmartGenericJsonData? _selectedTarget;
        private List<TextBox> _paramTextBoxes = new();
        private List<TextBox> _targetParamTextBoxes = new();

        public SmartActionEditorDialog()
        {
            InitializeComponent();
            LoadGroups();
            LoadTargets();
        }

        public SmartActionEditorDialog(SmartAction action) : this()
        {
            _editingAction = action;
            SelectedActionId = action.Id;
            SelectedTargetId = action.Target.Id;
            Comment = action.Comment;
            TargetX = action.Target.X;
            TargetY = action.Target.Y;
            TargetZ = action.Target.Z;
            TargetO = action.Target.O;
            for (int i = 0; i < Math.Min(7, action.ParametersCount); i++)
                Parameters[i] = action.GetParameter(i);
            for (int i = 0; i < Math.Min(4, action.Target.ParametersCount); i++)
                TargetParameters[i] = action.Target.GetParameter(i);
            txtComment.Text = Comment;
            txtTargetX.Text = TargetX.ToString();
            txtTargetY.Text = TargetY.ToString();
            txtTargetZ.Text = TargetZ.ToString();
            txtTargetO.Text = TargetO.ToString();
            SelectAction(action.Id);
            SelectTarget(action.Target.Id);
        }

        private void LoadGroups()
        {
            var groups = SmartDataManager.Instance.ActionGroups;
            var allActions = SmartDataManager.Instance.Actions;
            var viewModels = new List<ActionGroupViewModel>();

            foreach (var group in groups)
            {
                var vm = new ActionGroupViewModel { Name = group.Name };
                foreach (var memberName in group.Members)
                {
                    var act = allActions.FirstOrDefault(a => a.Name == memberName);
                    if (act != null)
                    {
                        var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartAction, act.Id);
                        vm.Actions.Add(new ActionItemViewModel
                        {
                            Id = act.Id,
                            DisplayName = !string.IsNullOrEmpty(cnName) ? $"[{act.Id}] {cnName}" : $"[{act.Id}] {act.NameReadable}"
                        });
                    }
                }
                if (vm.Actions.Count > 0) viewModels.Add(vm);
            }

            var uncategorized = new ActionGroupViewModel { Name = "其他 / Other" };
            var categorizedNames = groups.SelectMany(g => g.Members).ToHashSet();
            foreach (var act in allActions.Where(a => !categorizedNames.Contains(a.Name)))
            {
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartAction, act.Id);
                uncategorized.Actions.Add(new ActionItemViewModel
                {
                    Id = act.Id,
                    DisplayName = !string.IsNullOrEmpty(cnName) ? $"[{act.Id}] {cnName}" : $"[{act.Id}] {act.NameReadable}"
                });
            }
            if (uncategorized.Actions.Count > 0) viewModels.Add(uncategorized);

            icGroups.ItemsSource = viewModels;
        }

        private void LoadTargets()
        {
            cboTarget.Items.Add(new ComboBoxItem { Content = "-- 选择目标 --", Tag = -1 });
            foreach (var t in SmartDataManager.Instance.Targets.OrderBy(t => t.Id))
            {
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartTarget, t.Id);
                var displayName = !string.IsNullOrEmpty(cnName) ? $"[{t.Id}] {cnName}" : $"[{t.Id}] {t.NameReadable}";
                cboTarget.Items.Add(new ComboBoxItem { Content = displayName, Tag = t.Id });
            }
            cboTarget.SelectedIndex = 0;
        }

        private void SelectAction(int id)
        {
            _selectedData = SmartDataManager.Instance.GetById(SmartScript.Data.SmartType.SmartAction, id);
            if (_selectedData == null) return;

            var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartAction, id);
            var cnDesc = SmartDataManager.Instance.GetCnDescription(SmartScript.Data.SmartType.SmartAction, id);
            
            if (!string.IsNullOrEmpty(cnName))
                txtActionName.Text = $"[{id}] {cnName}";
            else
                txtActionName.Text = $"[{id}] {_selectedData.NameReadable}";
            
            if (!string.IsNullOrEmpty(cnDesc))
                txtActionDescription.Text = cnDesc;
            else
                txtActionDescription.Text = _selectedData.Description;
            
            SelectedActionId = id;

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
                    sp.Children.Add(new TextBlock { Text = param.Name, Foreground = System.Windows.Media.Brushes.Cyan, FontSize = 10 });
                    var tb = new TextBox { Style = (Style)FindResource("SciFiTextBox"), Height = 26, Text = Parameters.Count > i ? Parameters[i].ToString() : "0" };
                    _paramTextBoxes.Add(tb);
                    sp.Children.Add(tb);
                    gridParams.Children.Add(sp);
                }
            }
        }

        private void SelectTarget(int id)
        {
            _selectedTarget = SmartDataManager.Instance.GetById(SmartScript.Data.SmartType.SmartTarget, id);
            if (_selectedTarget == null) return;

            SelectedTargetId = id;
            var cnDesc = SmartDataManager.Instance.GetCnDescription(SmartScript.Data.SmartType.SmartTarget, id);
            if (!string.IsNullOrEmpty(cnDesc))
                txtTargetDescription.Text = cnDesc;
            else
                txtTargetDescription.Text = _selectedTarget.Description;

            gridTargetParams.Children.Clear();
            gridTargetParams.RowDefinitions.Clear();
            _targetParamTextBoxes.Clear();

            if (_selectedTarget.Parameters != null && _selectedTarget.Parameters.Count > 0)
            {
                for (int i = 0; i < _selectedTarget.Parameters.Count; i++)
                {
                    gridTargetParams.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    var param = _selectedTarget.Parameters[i];
                    var sp = new StackPanel { Margin = new Thickness(0, 0, 5, 5) };
                    Grid.SetColumn(sp, i % 4);
                    Grid.SetRow(sp, i / 4);
                    sp.Children.Add(new TextBlock { Text = param.Name, Foreground = System.Windows.Media.Brushes.Cyan, FontSize = 9 });
                    var tb = new TextBox { Style = (Style)FindResource("SciFiTextBox"), Height = 24, Text = TargetParameters.Count > i ? TargetParameters[i].ToString() : "0", FontSize = 11 };
                    _targetParamTextBoxes.Add(tb);
                    sp.Children.Add(tb);
                    gridTargetParams.Children.Add(sp);
                }
            }
        }

        private void btnAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
                SelectAction(id);
        }

        private void cboTarget_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboTarget.SelectedItem is ComboBoxItem item && item.Tag is int id && id >= 0)
                SelectTarget(id);
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var search = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(search)) { LoadGroups(); return; }
            var allActions = SmartDataManager.Instance.Actions.Where(a => a.Name.ToLower().Contains(search) || a.NameReadable.ToLower().Contains(search) || a.Id.ToString() == search).ToList();
            var items = allActions.Select(a => 
            {
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartScript.Data.SmartType.SmartAction, a.Id);
                return new ActionItemViewModel
                {
                    Id = a.Id,
                    DisplayName = !string.IsNullOrEmpty(cnName) ? $"[{a.Id}] {cnName}" : $"[{a.Id}] {a.NameReadable}"
                };
            }).ToList();
            icGroups.ItemsSource = new List<ActionGroupViewModel> { new ActionGroupViewModel { Name = "搜索结果", Actions = items } };
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedActionId < 0) { MessageBox.Show("请选择动作类型"); return; }
            Comment = txtComment.Text;
            TargetX = float.TryParse(txtTargetX.Text, out var x) ? x : 0;
            TargetY = float.TryParse(txtTargetY.Text, out var y) ? y : 0;
            TargetZ = float.TryParse(txtTargetZ.Text, out var z) ? z : 0;
            TargetO = float.TryParse(txtTargetO.Text, out var o) ? o : 0;
            for (int i = 0; i < _paramTextBoxes.Count && i < Parameters.Count; i++)
                Parameters[i] = long.TryParse(_paramTextBoxes[i].Text, out var v) ? v : 0;
            for (int i = 0; i < _targetParamTextBoxes.Count && i < TargetParameters.Count; i++)
                TargetParameters[i] = long.TryParse(_targetParamTextBoxes[i].Text, out var v) ? v : 0;
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}
