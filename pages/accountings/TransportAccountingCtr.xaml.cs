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
    /// Interaction logic for TransportAccountingCtr.xaml
    /// </summary>
    public partial class TransportAccountingCtr : UserControl
    {
        private PopupWindow popWin;
        private TransportationController transportationController;
        private AccountsController accountCtr;

        public TransportAccountingCtr(AccountsController accountCtr)
        {
            InitializeComponent();
            this.accountCtr = accountCtr;
            //fromDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            setProgAndFiles();
            setBookingCombo();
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
                    -1, book_stat_combo.SelectedIndex, 
                    MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime).DefaultView;
            }), DispatcherPriority.Background);
        }


        public void refreshTransport()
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
                CommonMethods.pubTable = DBFilter.filterTransport(MyHelper.fileId, 
                    MyHelper.bookId, 
                    "","", MyHelper.fdate, 
                    MyHelper.tdate,     
                    MyHelper.fromDateTime, MyHelper.toDateTime, "", 
                    book_stat_combo.SelectedIndex, 
                    isAccounting:true, isPaid:3);

                totCost.Text = "0";
                totSale.Text = "0";
                totprofit.Text = "0";
                tot.Text = "0";

                if (CommonMethods.pubTable.Rows.Count == 0)
                {
                    transportListView.DataContext = CommonMethods.pubTable.DefaultView;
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

                transportListView.DataContext = CommonMethods.pubTable.DefaultView;
                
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
                tot.Text = transportListView.Items.Count.ToString();
            }), DispatcherPriority.Background);
        }


        private void deleteTransportBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Transportation", "Are You Sure?"))
            {
                int id = Convert.ToInt32(((sender as Button).DataContext as DataRowView).Row["transport_id"]);
                CommonMethods.deleteTransport(id);
                refreshTransport();
            }
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshTransport();
        }

        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshTransport();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshTransport();
        }


        private void refreshTransport_Click(object sender, MouseButtonEventArgs e)
        {
            accountCtr.transportAccountingCtr = null;
            accountCtr.showPages(1);
        }

        private void TransportListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            popWin = new PopupWindow();
            transportationController = new TransportationController(
                Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));
            popWin.popupContainer.Children.Add(transportationController);
            popWin.ShowDialog();
            refreshTransport();
        }


        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            FinishQueries.finishTransport(
                Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));

            refreshTransport();
        }


    }
}
