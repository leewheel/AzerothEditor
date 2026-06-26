using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Input;

namespace AzerothEditor.Views
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
            LoadVersion();
        }
        
        private void LoadVersion()
        {
            try
            {
                var version = Assembly.GetExecutingAssembly().GetName().Version;
                txtVersion.Text = version?.ToString() ?? "1.0.0.0";
            }
            catch
            {
                txtVersion.Text = "1.0.0.0";
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
