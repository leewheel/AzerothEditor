using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.Views
{
    public partial class SmartConditionEditorDialog : Window
    {
        public int SelectedConditionId { get; private set; } = -1;
        public int ConditionTarget { get; private set; }
        public List<long> Parameters { get; } = new() { 0, 0, 0, 0 };
        public List<long> TargetParameters { get; } = new() { 0, 0, 0, 0 };

        private SmartCondition? _editingCondition;
        private SmartGenericJsonData? _selectedData;
        private readonly List<TextBox> _paramTextBoxes = new();
        private readonly List<TextBox> _targetParamTextBoxes = new();

        public SmartConditionEditorDialog()
        {
            InitializeComponent();
        }

        public SmartConditionEditorDialog(SmartCondition condition) : this()
        {
            _editingCondition = condition;
            SelectedConditionId = condition.ConditionType;
            ConditionTarget = condition.ConditionTarget;
            Parameters[0] = condition.ConditionValue1;
            Parameters[1] = condition.ConditionValue2;
            Parameters[2] = condition.ConditionValue3;
            SelectCondition(condition.ConditionType);
        }

        private void BtnSelectCondition_Click(object sender, RoutedEventArgs e)
        {
            var picker = new ParameterPickerWindow(SmartType.SmartAction, SelectedConditionId, "选择条件类型");
            if (picker.ShowDialog() == true && picker.SelectedId >= 0)
            {
                SelectCondition(picker.SelectedId);
            }
        }

        private void BtnClearCondition_Click(object sender, RoutedEventArgs e)
        {
            SelectedConditionId = -1;
            txtConditionName.Text = "点击选择条件类型...";
            txtConditionDescription.Text = "";
            btnOK.IsEnabled = false;
            gridParams.Children.Clear();
            gridParams.RowDefinitions.Clear();
            gridTargetParams.Children.Clear();
            gridTargetParams.RowDefinitions.Clear();
            _paramTextBoxes.Clear();
            _targetParamTextBoxes.Clear();
        }

        private void SelectCondition(int id)
        {
            _selectedData = SmartDataManager.Instance.GetById(SmartType.SmartAction, id);
            if (_selectedData == null) return;

            var cnName = SmartDataManager.Instance.GetCnReadableName(SmartType.SmartAction, id);
            var cnDesc = SmartDataManager.Instance.GetCnDescription(SmartType.SmartAction, id);

            txtConditionName.Text = !string.IsNullOrEmpty(cnName)
                ? $"[{id}] {cnName}"
                : $"[{id}] {_selectedData.NameReadable}";

            txtConditionDescription.Text = !string.IsNullOrEmpty(cnDesc)
                ? cnDesc
                : _selectedData.Description;

            SelectedConditionId = id;
            btnOK.IsEnabled = true;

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
                    sp.Children.Add(new TextBlock { Text = param.Name, Foreground = Brushes.Magenta, FontSize = 10 });
                    var tb = new TextBox
                    {
                        Background = new SolidColorBrush(Color.FromRgb(0x3C, 0x3C, 0x3C)),
                        Foreground = new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC)),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(0x55, 0x55, 0x55)),
                        BorderThickness = new Thickness(1),
                        Height = 26,
                        Text = Parameters.Count > i ? Parameters[i].ToString() : "0",
                        Padding = new Thickness(5, 0, 5, 0)
                    };
                    _paramTextBoxes.Add(tb);
                    sp.Children.Add(tb);
                    gridParams.Children.Add(sp);
                }
            }

            gridTargetParams.Children.Clear();
            gridTargetParams.RowDefinitions.Clear();
            _targetParamTextBoxes.Clear();

            for (int i = 0; i < 4; i++)
            {
                gridTargetParams.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var sp = new StackPanel { Margin = new Thickness(0, 0, 5, 5) };
                Grid.SetColumn(sp, i % 2);
                Grid.SetRow(sp, i / 2);
                sp.Children.Add(new TextBlock { Text = $"Target Param {i + 1}", Foreground = Brushes.Magenta, FontSize = 10 });
                var tb = new TextBox
                {
                    Background = new SolidColorBrush(Color.FromRgb(0x3C, 0x3C, 0x3C)),
                    Foreground = new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(0x55, 0x55, 0x55)),
                    BorderThickness = new Thickness(1),
                    Height = 26,
                    Text = TargetParameters.Count > i ? TargetParameters[i].ToString() : "0",
                    Padding = new Thickness(5, 0, 5, 0)
                };
                _targetParamTextBoxes.Add(tb);
                sp.Children.Add(tb);
                gridTargetParams.Children.Add(sp);
            }
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedConditionId < 0) { MessageBox.Show("请选择条件类型"); return; }
            for (int i = 0; i < _paramTextBoxes.Count && i < Parameters.Count; i++)
                Parameters[i] = long.TryParse(_paramTextBoxes[i].Text, out var v) ? v : 0;
            for (int i = 0; i < _targetParamTextBoxes.Count && i < TargetParameters.Count; i++)
                TargetParameters[i] = long.TryParse(_targetParamTextBoxes[i].Text, out var v) ? v : 0;
            DialogResult = true;
            Close();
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

        private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
                DragMove();
        }
    }
}
