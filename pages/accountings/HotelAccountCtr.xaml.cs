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
using Travel_Company.pages.sub_controller;

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for HotelAccountCtr.xaml
    /// </summary>
    public partial class HotelAccountCtr : UserControl
    {
        private PopupWindow popWin;
        private HotelCruiseController hotelCruiseController;
        private AccountsController accountCtr;

        public HotelAccountCtr(AccountsController accountCtr=null)
        {
            InitializeComponent();
            this.accountCtr = accountCtr;

            setProgAndFiles();
            setBookingCombo();
            book_stat_combo.SelectedIndex = 0;
        }

        private void setProgAndFiles()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                fileCombo.DataContext = CommonMethods.getFiles();
            }), DispatcherPriority.Background);
        }

        private void setBookingCombo()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (fileCombo.SelectedIndex > -1)
                {
                    MyHelper.fileId = (int)fileCombo.SelectedValue;
                }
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
                -1, book_stat_combo.SelectedIndex, 
                    MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime).DefaultView;
                
            }), DispatcherPriority.Background);
        }


        public void refreshHotels()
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
                CommonMethods.pubTable = DBFilter.filterHotels(MyHelper.fileId,  
                    MyHelper.bookId, 
                    MyHelper.fdate, MyHelper.tdate, 
                    MyHelper.fromDateTime, MyHelper.toDateTime, 
                    book_stat_combo.SelectedIndex, 
                    isAccounting:true, isPaid:3);

                totCost.Text = "0";
                totSale.Text = "0";
                totprofit.Text = "0";
                tot.Text = "0";

                if (CommonMethods.pubTable.Rows.Count == 0)
                {
                    CommonMethods.pubTable = new DataTable();
                    hotelCruiseListView.DataContext = CommonMethods.pubTable.DefaultView;
                    return;
                }
                

                MyHelper.totalCost = 0;
                MyHelper.totalSale = 0;
                MyHelper.paid = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["total_sale"]);
                    }catch{}
                    try
                    {
                        MyHelper.paid += Convert.ToDouble(row["total_paid"]);
                    }catch{}
                }

                MyHelper.profit = (MyHelper.paid - MyHelper.totalCost);
                hotelCruiseListView.DataContext = CommonMethods.pubTable.DefaultView;
                
                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totPaid.Text = MyHelper.paid.ToString();
                totprofit.Text = MyHelper.profit.ToString();
                totprofit.Foreground = Brushes.White;
                if (MyHelper.profit < 0)
                {
                    totprofit.Background = Brushes.Red;
                }
                else
                {
                    totprofit.Background = Brushes.Green;
                }
                tot.Text = hotelCruiseListView.Items.Count.ToString();

            }), DispatcherPriority.Background);
        }


        private void deleteHotelCruiseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Hotel / Cruise", "Are You Sure?"))
            {
                int id = Convert.ToInt32(((sender as Button).DataContext as DataRowView).Row["hotel_id"]);
                CommonMethods.deleteHotelCruise(id);
                refreshHotels();
            }
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshHotels();
        }

        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshHotels();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshHotels();
        }


        private void refreshHotels_Click(object sender, MouseButtonEventArgs e)
        {
            accountCtr.hotelAccountCtr = null;
            accountCtr.showPages(3);
        }


        private void HotelCruiseListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            popWin = new PopupWindow();
            hotelCruiseController = new HotelCruiseController(
                Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));
            popWin.popupContainer.Children.Add(hotelCruiseController);
            popWin.ShowDialog();
            refreshHotels();
        }


        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;

            FinishQueries.finishHotel(Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));

            refreshHotels();
        }

    }
}
