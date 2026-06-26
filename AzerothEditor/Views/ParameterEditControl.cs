using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AzerothEditor.Parameters;

namespace AzerothEditor.Views;

public class ParameterEditControl : Control
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(uint), typeof(ParameterEditControl),
            new FrameworkPropertyMetadata((uint)0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));
    
    public static readonly DependencyProperty ParameterTypeProperty =
        DependencyProperty.Register(nameof(ParameterType), typeof(ParameterType), typeof(ParameterEditControl),
            new PropertyMetadata(ParameterType.Generic));
    
    public static readonly DependencyProperty ParameterNameProperty =
        DependencyProperty.Register(nameof(ParameterName), typeof(string), typeof(ParameterEditControl),
            new PropertyMetadata(""));
    
    public static readonly DependencyProperty ContextIdProperty =
        DependencyProperty.Register(nameof(ContextId), typeof(uint), typeof(ParameterEditControl),
            new PropertyMetadata((uint)0));
    
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(ParameterEditControl),
            new PropertyMetadata(false));
    
    public uint Value
    {
        get => (uint)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    public ParameterType ParameterType
    {
        get => (ParameterType)GetValue(ParameterTypeProperty);
        set => SetValue(ParameterTypeProperty, value);
    }
    
    public string ParameterName
    {
        get => (string)GetValue(ParameterNameProperty);
        set => SetValue(ParameterNameProperty, value);
    }
    
    public uint ContextId
    {
        get => (uint)GetValue(ContextIdProperty);
        set => SetValue(ContextIdProperty, value);
    }
    
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }
    
    private string _displayText = "";
    public string DisplayText
    {
        get => _displayText;
        private set
        {
            _displayText = value;
            if (PART_TextBlock != null)
                PART_TextBlock.Text = value;
        }
    }
    
    private Border? PART_Border;
    private TextBlock? PART_TextBlock;
    private TextBox? PART_TextBox;
    private bool _isEditing = false;
    
    static ParameterEditControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ParameterEditControl),
            new FrameworkPropertyMetadata(typeof(ParameterEditControl)));
    }
    
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        
        PART_Border = GetTemplateChild("PART_Border") as Border;
        PART_TextBlock = GetTemplateChild("PART_TextBlock") as TextBlock;
        PART_TextBox = GetTemplateChild("PART_TextBox") as TextBox;
        
        if (PART_Border != null)
        {
            PART_Border.MouseLeftButtonDown += OnBorderClick;
            PART_Border.MouseEnter += OnBorderMouseEnter;
            PART_Border.MouseLeave += OnBorderMouseLeave;
        }
        
        if (PART_TextBox != null)
        {
            PART_TextBox.KeyDown += OnTextBoxKeyDown;
            PART_TextBox.LostFocus += OnTextBoxLostFocus;
        }
        
        UpdateDisplayText();
    }
    
    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ParameterEditControl control)
        {
            control.UpdateDisplayText();
        }
    }
    
    private void UpdateDisplayText()
    {
        if (Value == 0)
        {
            DisplayText = "0";
            return;
        }
        
        DisplayText = ParameterType switch
        {
            ParameterType.Spell => $"{ParameterPicker.GetSpellName(Value)} ({Value})",
            ParameterType.Item => $"{ParameterPicker.GetItemName(Value)} ({Value})",
            ParameterType.Area => $"{ParameterPicker.GetAreaName(Value)} ({Value})",
            ParameterType.Emote => $"{ParameterPicker.GetEmoteName(Value)} ({Value})",
            ParameterType.Map => $"{ParameterPicker.GetMapName(Value)} ({Value})",
            _ => Value.ToString()
        };
    }
    
    private void OnBorderClick(object sender, MouseButtonEventArgs e)
    {
        if (IsReadOnly) return;
        
        if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            StartEditing();
        }
        else
        {
            OpenPicker();
        }
    }
    
    private void OnBorderMouseEnter(object sender, MouseEventArgs e)
    {
        if (PART_Border != null && !IsReadOnly)
        {
            PART_Border.Background = new SolidColorBrush(Color.FromRgb(0x26, 0x4F, 0x78));
            Cursor = Cursors.Hand;
        }
    }
    
    private void OnBorderMouseLeave(object sender, MouseEventArgs e)
    {
        if (PART_Border != null)
        {
            PART_Border.Background = new SolidColorBrush(Color.FromRgb(0x3C, 0x3C, 0x3C));
            Cursor = Cursors.Arrow;
        }
    }
    
    private void StartEditing()
    {
        if (PART_TextBlock == null || PART_TextBox == null) return;
        
        _isEditing = true;
        PART_TextBlock.Visibility = Visibility.Collapsed;
        PART_TextBox.Visibility = Visibility.Visible;
        PART_TextBox.Text = Value.ToString();
        PART_TextBox.Focus();
        PART_TextBox.SelectAll();
    }
    
    private void EndEditing(bool save = true)
    {
        if (PART_TextBlock == null || PART_TextBox == null) return;
        
        if (save && uint.TryParse(PART_TextBox.Text, out var newValue))
        {
            Value = newValue;
        }
        
        _isEditing = false;
        PART_TextBox.Visibility = Visibility.Collapsed;
        PART_TextBlock.Visibility = Visibility.Visible;
        UpdateDisplayText();
    }
    
    private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            EndEditing(true);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            EndEditing(false);
            e.Handled = true;
        }
    }
    
    private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
    {
        EndEditing(true);
    }
    
    private void OpenPicker()
    {
        uint? result = ParameterType switch
        {
            ParameterType.Spell => ParameterPicker.PickSpell(Value),
            ParameterType.Item => ParameterPicker.PickItem(Value),
            ParameterType.Area => ParameterPicker.PickArea(Value),
            ParameterType.Emote => ParameterPicker.PickEmote(Value),
            ParameterType.Map => ParameterPicker.PickMap(Value),
            ParameterType.Faction => ParameterPicker.PickFaction(Value),
            ParameterType.Skill => ParameterPicker.PickSkill(Value),
            ParameterType.Achievement => ParameterPicker.PickAchievement(Value),
            ParameterType.Creature => ParameterPicker.PickCreatureAsync(Value).Result,
            ParameterType.Quest => ParameterPicker.PickQuestAsync(Value).Result,
            ParameterType.CreatureText => ParameterPicker.PickCreatureTextGroupAsync(ContextId, Value).Result,
            _ => null
        };
        
        if (result.HasValue)
        {
            Value = result.Value;
            UpdateDisplayText();
        }
    }
}

public class ParameterEditorControl : Control
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(uint), typeof(ParameterEditorControl),
            new FrameworkPropertyMetadata((uint)0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
    
    public static readonly DependencyProperty ParameterTypeProperty =
        DependencyProperty.Register(nameof(ParameterType), typeof(ParameterType), typeof(ParameterEditorControl),
            new PropertyMetadata(ParameterType.Generic));
    
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(ParameterEditorControl),
            new PropertyMetadata(""));
    
    public static readonly DependencyProperty ContextIdProperty =
        DependencyProperty.Register(nameof(ContextId), typeof(uint), typeof(ParameterEditorControl),
            new PropertyMetadata((uint)0));
    
    public uint Value
    {
        get => (uint)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    public ParameterType ParameterType
    {
        get => (ParameterType)GetValue(ParameterTypeProperty);
        set => SetValue(ParameterTypeProperty, value);
    }
    
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }
    
    public uint ContextId
    {
        get => (uint)GetValue(ContextIdProperty);
        set => SetValue(ContextIdProperty, value);
    }
    
    static ParameterEditorControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ParameterEditorControl),
            new FrameworkPropertyMetadata(typeof(ParameterEditorControl)));
    }
}
