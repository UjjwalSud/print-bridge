using System.Windows;
using System.Windows.Controls;

namespace PrintBridge.Testing.Components.PrintOptions
{
    /// <summary>
    /// Interaction logic for PlainTextPrintControl.xaml
    /// </summary>
    public partial class PlainTextPrintControl : UserControl
    {
        public event Action<string>? PrintRequested;


        public PlainTextPrintControl()
        {
            InitializeComponent();
        }

        private void PrintText_Click(object sender, RoutedEventArgs e)
        {
            var text = PlainTextBox.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Please enter text to print.");
                return;
            }

            PrintRequested?.Invoke(text);
        }
    }
}
