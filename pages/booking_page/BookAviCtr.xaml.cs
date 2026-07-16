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
    /// Interaction logic for BookAviCtr.xaml
    /// </summary>
    public partial class BookAviCtr : UserControl
    {
        private AviationController avCtr;

        public BookAviCtr()
        {
            InitializeComponent();

            avCtr = new AviationController();
            avCtr.avTasksListBox.Visibility = Visibility.Collapsed;
            avCtr.fileCon.Visibility = Visibility.Collapsed;
            avGrid.Children.Add(avCtr);

            taskRadio.IsChecked = true;

            //BookingCtr.needAv = false;
            avBookGrid.Visibility = Visibility.Collapsed;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            string name = (sender as RadioButton).Name.ToString();
            if(name == "avRadio")
            {
                avGrid.IsEnabled = true;
                taskCon.IsEnabled = false;
            }
            else
            {
                avGrid.IsEnabled = false;
                taskCon.IsEnabled = true;
            }
        }

  

        private void needAvCheck_Checked(object sender, RoutedEventArgs e)
        {            
            //BookingCtr.needAv = true;
            avBookGrid.Visibility = Visibility.Visible;
        }

        private void needAvCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            //BookingCtr.needAv = false;
            avBookGrid.Visibility = Visibility.Collapsed;
        }
    }
}
