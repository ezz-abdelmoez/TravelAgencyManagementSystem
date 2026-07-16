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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Travel_Company.pages.controller;

namespace Travel_Company.pages.booking_page
{
    /// <summary>
    /// Interaction logic for BookTransCtr.xaml
    /// </summary>
    public partial class BookTransCtr : UserControl
    {
        private TransportationController transCtr;

        public BookTransCtr()
        {
            InitializeComponent();

            transCtr = new TransportationController();
            tranGrid.Children.Add(transCtr);

            taskRadio.IsChecked = true;

            //BookingCtr.needTrans = false;
            transBookGrid.Visibility = Visibility.Collapsed;

        }

        private void needAvCheck_Checked(object sender, RoutedEventArgs e)
        {
            //BookingCtr.needTrans = true;
            transBookGrid.Visibility = Visibility.Visible;
        }

        private void needAvCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            //BookingCtr.needTrans = false;
            transBookGrid.Visibility = Visibility.Collapsed;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            string name = (sender as RadioButton).Name.ToString();
            if (name == "tranRadio")
            {
                tranGrid.IsEnabled = true;
                taskCon.IsEnabled = false;
            }
            else
            {
                tranGrid.IsEnabled = false;
                taskCon.IsEnabled = true;
            }
        }
    }
}
