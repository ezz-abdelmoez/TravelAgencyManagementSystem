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
using Travel_Company.Dictionaries;
using Travel_Company.pages.add_controller;
using Travel_Company.pages.booking_page;
using Travel_Company.reports;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for FileBookingsCtr.xaml
    /// </summary>
    public partial class FileBookingsCtr : UserControl
    {
        private PopupWindow popWin;

        private AddBookingCtr addBookingCtr;
        private BookingCtr bookingCtr;
        private double progPrice;

        public FileBookingsCtr(BookingCtr bookingCtr)
        {
            InitializeComponent();
            this.bookingCtr = bookingCtr;
            
            fileCombo.DataContext = CommonMethods.getFiles();

            book_stat_combo.SelectedIndex = 0;
        }

        private void setBookingCombo()
        {
            // Dispatcher.BeginInvoke(new Action(() =>
            // {

            if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
            else MyHelper.fileId = -1;

            if (fromDate.SelectedDate.HasValue)
            {
                MyHelper.fdate = true;
                MyHelper.fromDateTime = fromDate.SelectedDate.Value;
            }
            else
            {
                MyHelper.fdate = false;
                MyHelper.fromDateTime = new DateTime();
            }

            if (toDate.SelectedDate.HasValue)
            {
                MyHelper.tdate = true;
                MyHelper.toDateTime = toDate.SelectedDate.Value;
            }
            else
            {
                MyHelper.tdate = false;
                MyHelper.toDateTime = new DateTime();
            }

            bookCombo.DataContext = DBFilter.filterBookings(MyHelper.fileId, 
                -1, 
                book_stat_combo.SelectedIndex, 
                MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                MyHelper.toDateTime).DefaultView;

            // refreshAviation();
            // }), DispatcherPriority.Background);
        }

        public void setBookingsListView()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {

                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;
  
                if (bookCombo.SelectedIndex > -1) MyHelper.bookId = (int)bookCombo.SelectedValue;
                else MyHelper.bookId = -1;

                if (fromDate.SelectedDate.HasValue)
                {
                    MyHelper.fdate = true;
                    MyHelper.fromDateTime = fromDate.SelectedDate.Value;
                }
                else
                {
                    MyHelper.fdate = false;
                    MyHelper.fromDateTime = new DateTime();
                }

                if (toDate.SelectedDate.HasValue)
                {
                    MyHelper.tdate = true;
                    MyHelper.toDateTime = toDate.SelectedDate.Value;
                }
                else
                {
                    MyHelper.tdate = false;
                    MyHelper.toDateTime = new DateTime();
                }

                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = DBFilter.filterBookings(MyHelper.fileId, 
          MyHelper.bookId, 
                    book_stat_combo.SelectedIndex, 
                    MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime, asc:ascCheckBox.IsChecked.Value);

                bookingsListView.DataContext = CommonMethods.pubTable.DefaultView;
                tot.Text = CommonMethods.pubTable.Rows.Count.ToString();

            }), DispatcherPriority.Background);
        }

        private void progCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            setBookingsListView();
        }

   

        private void ToDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingsListView();
        }

        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            setBookingsListView();
        }

        private void refresh_md(object sender, MouseButtonEventArgs e)
        {
            bookingCtr.fileBookingsCtr = null;
            bookingCtr.showPage(1);
        }

        private void add_new_booking(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addBookingCtr = new AddBookingCtr(popWin, -1, fileCombo.SelectedIndex, 
                1);
            popWin.popupContainer.Children.Add(addBookingCtr);
            popWin.ShowDialog();
            setBookingsListView();
            (sender as Border).IsEnabled = true;
        }

        private void edit_booking_md(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
            popWin = new PopupWindow();
            addBookingCtr = new AddBookingCtr(popWin, Convert.ToInt32(CommonMethods.dataRowView["booking_id"]), 
                (int)fileCombo.SelectedIndex, 1);
            popWin.popupContainer.Children.Add(addBookingCtr);
            popWin.ShowDialog();
            setBookingsListView();
        }

        private void BookingsListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            popWin = new PopupWindow();
            addBookingCtr = new AddBookingCtr(popWin, Convert.ToInt32(CommonMethods.dataRowView["booking_id"]), 
                (int)fileCombo.SelectedIndex, 1);
            popWin.popupContainer.Children.Add(addBookingCtr);
            popWin.ShowDialog();
            setBookingsListView();
        }

        private ReportsWindow reportsWindow;
        private void print_booking_md(object sender, MouseButtonEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                setPrintBooking();
                reportsWindow = new ReportsWindow("book", CommonMethods.pubTable);
                reportsWindow.Show();
            }), DispatcherPriority.Background);
        }

        private void setPrintBooking()
        {
            if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
            else MyHelper.fileId = -1;
    
            if (bookCombo.SelectedIndex > -1) MyHelper.bookId = (int)bookCombo.SelectedValue;
            else MyHelper.bookId = -1;

            if (fromDate.SelectedDate.HasValue)
            {
                MyHelper.fdate = true;
                MyHelper.fromDateTime = fromDate.SelectedDate.Value;
            }
            else
            {
                MyHelper.fdate = false;
                MyHelper.fromDateTime = new DateTime();
            }

            if (toDate.SelectedDate.HasValue)
            {
                MyHelper.tdate = true;
                MyHelper.toDateTime = toDate.SelectedDate.Value;
            }
            else
            {
                MyHelper.tdate = false;
                MyHelper.toDateTime = new DateTime();
            }

            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = DBFilter.filterBookings(MyHelper.fileId, 
           MyHelper.bookId, 
                book_stat_combo.SelectedIndex, 
                MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                MyHelper.toDateTime, asc:ascCheckBox.IsChecked.Value);
        }

        private void DeleteRoomBtn_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (CommonMethods.beSure("Delete Booking", LocalizedLangs.Instance["are_you_sure"]))
            {
                // CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                // // Dispatcher.BeginInvoke(new Action(() =>
                // // {
                // //     CommonMethods.deleteAttach(Convert.ToInt32(CommonMethods.dataRowView["booking_id"]), "booking");
                // // }), DispatcherPriority.Background);
                //
                // if(Convert.ToInt32(CommonMethods.dataRowView["booking_status"]) == 0 || 
                //    Convert.ToInt32(CommonMethods.dataRowView["booking_status"]) == 1)
                // {
                //     progPrice = Convert.ToDouble(DB.getData(
                //         $"SELECT tran_amount FROM Transac " +
                //         $"WHERE tran_service_type='prog' " +
                //         $"AND tran_booking_id={Convert.ToInt32(CommonMethods.dataRowView["booking_id"])}")
                //         .Rows[0][0]);
                //
                //     if (CommonMethods.updateSafe(progPrice, "+") == 0)
                //     {
                //         return;
                //     }
                //
                //     CommonMethods.deleteTransaction("prog",
                //         Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));
                // }

                
                CommonMethods.deleteBooking(Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));

                setBookingsListView();
            }
        }
    }
}
