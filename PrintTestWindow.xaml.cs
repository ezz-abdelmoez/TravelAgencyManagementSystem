using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Travel_Company.cust_report;

namespace Travel_Company
{
    /// <summary>
    /// Interaction logic for PrintTestWindow.xaml
    /// </summary>
    public partial class PrintTestWindow : Window
    {
        private BookReportCtr bookReportCtr;

        public PrintTestWindow()
        {
            InitializeComponent();

            bookReportCtr = new BookReportCtr();
            printGrid.Children.Add(bookReportCtr);
        }

        private void print_btn_click(object sender, RoutedEventArgs e)
        {
            try
            {
                //this.IsEnabled = false;
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(printGrid, "invoice");
                }
            }
            finally
            {
                //this.IsEnabled = true;
            }
        }
    }
}
