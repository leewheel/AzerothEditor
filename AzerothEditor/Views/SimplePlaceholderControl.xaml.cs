using System.Windows.Controls;

namespace AzerothEditor.Views;

public partial class SimplePlaceholderControl : UserControl
{
    public SimplePlaceholderControl(string title)
    {
        InitializeComponent();
        txtTitle.Text = title;
    }
}
