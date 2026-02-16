using System.Collections.Generic;
using System.Windows;
using AzerothEditor.Models;

namespace AzerothEditor.Views;

public partial class FlagsSelectorWindow : Window
{
    private List<Flag> _flags = new();
    public int Result { get; private set; }

    public FlagsSelectorWindow(string title, List<Flag> flags, int currentValue)
    {
        InitializeComponent();
        txtTitle.Text = title;
        _flags = flags;
        
        foreach (var flag in _flags)
        {
            flag.IsSet = (currentValue & (1 << flag.Bit)) != 0;
        }
        
        itemsFlags.ItemsSource = _flags;
        UpdateValue();
    }

    private void CheckBox_Checked(object sender, RoutedEventArgs e)
    {
        UpdateValue();
    }

    private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        UpdateValue();
    }

    private void UpdateValue()
    {
        int value = 0;
        foreach (var flag in _flags)
        {
            if (flag.IsSet)
            {
                value |= (1 << flag.Bit);
            }
        }
        txtValue.Text = value.ToString();
        Result = value;
    }

    private void BtnSelect_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
