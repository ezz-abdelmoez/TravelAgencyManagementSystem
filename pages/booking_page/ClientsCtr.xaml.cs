using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.pages.controller;

namespace Travel_Company.pages.booking_page
{
    /// <summary>
    /// Interaction logic for ClientsCtr.xaml
    /// </summary>
    public partial class ClientsCtr : UserControl
    {
        private PopupWindow popWin;
        private ClientAddCtr clientAddCtr;
        private DataView dataView;
        private DataRowView row;
        int id;
        private string qu="";
        private BookingCtr bookingCtr;

        public ClientsCtr(BookingCtr bookingCtr=null)
        {
            InitializeComponent();

            this.bookingCtr = bookingCtr;

            setBookingCombo();
            setCombos();
            refreshClients();
        }

        private void setCombos()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                nameCombo.DataContext =
                    CommonMethods.getClients(
                        query: " SELECT client_f_name FROM Clients GROUP BY client_f_name ORDER BY client_f_name ");

                stateCombo.DataContext = CommonMethods.getClients(
                    query: " SELECT client_state FROM Clients GROUP BY client_state ORDER BY client_state ");

                cityCombo.DataContext = CommonMethods.getClients(
                    query: " SELECT client_city FROM Clients GROUP BY client_city ORDER BY client_city ");

                countryCombo.DataContext = CommonMethods.getClients(
                    query: " SELECT client_country FROM Clients GROUP BY client_country ORDER BY client_country ");

                mobileCombo.DataContext = CommonMethods.getClients(
                    query: " SELECT client_mobile_phone FROM Clients GROUP BY client_mobile_phone " +
                           "ORDER BY client_mobile_phone ");
            }));
        }

        private void setBookingCombo()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {

                CommonMethods.pubDataView = DBFilter.filterBookings(bookId: -1, 
                    bookStatus:book_stat_combo.SelectedIndex).DefaultView;

                bookingCombo.DataContext = CommonMethods.pubDataView;

            }), DispatcherPriority.Background);
        }

        public void refreshClients()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {

                if (bookingCombo.SelectedIndex > -1) MyHelper.bookId = (int)bookingCombo.SelectedValue;
                else MyHelper.bookId = -1;

                if (nameCombo.Text.Length > 0) MyHelper.name = nameCombo.Text;
                else MyHelper.name = "";

                if (cityCombo.Text.Length > 0) MyHelper.city = cityCombo.Text;
                else MyHelper.city = "";

                if (countryCombo.Text.Length > 0) MyHelper.country = countryCombo.Text;
                else MyHelper.country = "";

                if (stateCombo.Text.Length > 0) MyHelper.state = stateCombo.Text;
                else MyHelper.state = "";

                if (mobileCombo.Text.Length > 0) MyHelper.mobile = mobileCombo.Text;
                else MyHelper.mobile = "";

                // dataView = new DataView();
                clientListView.DataContext = DBFilter.filterClients(-1, -1, MyHelper.bookId, 
                    book_stat_combo.SelectedIndex, MyHelper.name, MyHelper.city, MyHelper.state, 
                    MyHelper.country, MyHelper.mobile).DefaultView;
                // clientListView.DataContext = dataView;
                totalTB.Text = clientListView.Items.Count.ToString();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void addClientBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            clientAddCtr = new ClientAddCtr(popWin);
            popWin.popupContainer.Children.Add(clientAddCtr);
            popWin.ShowDialog();
            setBookingCombo();
            refreshClients();
            (sender as Border).IsEnabled = true;
        }

        private void delete_client_click(object sender, RoutedEventArgs e)
        {
            if(CommonMethods.beSure("Delete Client", "Are you Sure"))
            {
                id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["client_id"]);
                CommonMethods.deleteClient(id);
                setBookingCombo();
                refreshClients();
            }
        }

        private void edit_client_click(object sender, RoutedEventArgs e)
        {
            row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            clientAddCtr = new ClientAddCtr(popWin, Convert.ToInt32(row["client_id"]));
            popWin.popupContainer.Children.Add(clientAddCtr);
            popWin.ShowDialog();
            setBookingCombo();
            refreshClients();
            (sender as Border).IsEnabled = true;

        }

        private void Book_stat_combo_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshClients();
        }

        private void BookingCombo_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            setCombos();
            refreshClients();
        }

        private void NameCombo_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshClients();
        }

        private void copy_client_md(object sender, MouseButtonEventArgs e)
        {
            row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            clientAddCtr = new ClientAddCtr(popWin, -1, Convert.ToInt32(row["client_id"]));
            popWin.popupContainer.Children.Add(clientAddCtr);
            popWin.ShowDialog();
            setBookingCombo();
            refreshClients();
            (sender as Border).IsEnabled = true;
        }

        private void refresh_md(object sender, MouseButtonEventArgs e)
        {
            bookingCtr.clientsCtr = null;
            bookingCtr.showPage(3);
        }

        private void MobileCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            refreshClients();
        }
    }
}
