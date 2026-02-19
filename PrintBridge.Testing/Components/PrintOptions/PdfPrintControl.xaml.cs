using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace PrintBridge.Testing.Components.PrintOptions
{
    /// <summary>
    /// Interaction logic for PdfPrintControl.xaml
    /// </summary>
    public partial class PdfPrintControl : UserControl
    {
        public event Action<string>? PrintRequested;


        public PdfPrintControl()
        {
            InitializeComponent();
        }

        private void BrowsePdf_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                PdfPathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void PrintPdf_Click(object sender, RoutedEventArgs e)
        {
            var path = PdfPathTextBox.Text;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show("Please select a valid PDF file.");
                return;
            }

            PrintRequested?.Invoke(path);

        }
    }
}
