using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PrintBridge.Testing.Components
{
    public partial class TopMenu : UserControl
    {
        public event Action? ShowTextRequested;
        public event Action? ShowPdfRequested;

        public TopMenu()
        {
            InitializeComponent();
        }

        private void ShowTextPanel_Click(object sender, RoutedEventArgs e)
        {
            ShowTextRequested?.Invoke();
        }

        private void ShowPdfPanel_Click(object sender, RoutedEventArgs e)
        {
            ShowPdfRequested?.Invoke();
        }
    }

}
