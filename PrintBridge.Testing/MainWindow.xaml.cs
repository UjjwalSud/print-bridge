using Microsoft.Win32;
using PrintBridge.Testing.Helper;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using static System.Net.Mime.MediaTypeNames;
namespace PrintBridge.Testing
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        protected async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            TopMenuControl.ShowTextRequested += ShowTextPanel;
            TopMenuControl.ShowPdfRequested += ShowPdfPanel;
            PlainTextControl.PrintRequested += HandlePrintText;
            PdfPrintControl.PrintRequested += HandlePrintPdf;


            var printers = await PrinterHelper.GetPrintersAsync();
            PrinterComboBox.ItemsSource = printers;             
        }

        private void ShowTextPanel( )
        {
            PlainTextControl.Visibility = Visibility.Visible;
            PdfPrintControl.Visibility = Visibility.Collapsed;
        }

        private void ShowPdfPanel( )
        {
            PlainTextControl.Visibility = Visibility.Collapsed;
            PdfPrintControl.Visibility = Visibility.Visible;
        }


        private async void HandlePrintText(string text)
        {
            var selectedPrinter = PrinterComboBox.SelectedItem as ViewInstalledPrintersResponse;

            if (selectedPrinter == null)
            {
                MessageBox.Show("Please select a printer.");
                return;
            }

            // API call
            await PrinterHelper.PrintPlainTextAsync(selectedPrinter.PrinterName, text);
        }

        private async void HandlePrintPdf(string path)
        {
            var selectedPrinter = PrinterComboBox.SelectedItem as ViewInstalledPrintersResponse;

            if (selectedPrinter == null)
            {
                MessageBox.Show("Please select a printer.");
                return;
            }
            // API call
            await PrinterHelper.PrintPdfAsync(selectedPrinter.PrinterName, "", path);
        }


    }
}