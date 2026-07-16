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
    /// Interaction logic for AvAcountingsCtr.xaml
    /// </summary>
    public partial class AvAcountingsCtr : UserControl
    {

        private PopupWindow popWin;
        private AviationController aviationController;
        private AccountsController accountCtr;

        public AvAcountingsCtr(AccountsController accountCtr=null)
        {
            InitializeComponent();
            this.accountCtr = accountCtr;

            //fromDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            Dispatcher.BeginInvoke(new Action(() =>
            {
                fileCombo.DataContext = CommonMethods.getFiles();
            }), DispatcherPriority.Background);
            
            setBookingCombo();
            book_stat_combo.SelectedIndex = 0;
        }


        private void progCombo_SelectionChanged(object sender, TextChangedEventArgs e)
        {
            setBookingCombo();
            refreshAviation();
        }

        private void BookCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            refreshAviation();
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
                  -1, 
                    book_stat_combo.SelectedIndex, 
                    MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime).DefaultView;
            }), DispatcherPriority.Background);
        }

        public void refreshAviation()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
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
                CommonMethods.pubTable = DBFilter.filterAviation(
                    MyHelper.fileId,  MyHelper.bookId, 
                    "", "", MyHelper.fdate, 
                    MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime, book_stat_combo.SelectedIndex, 
                    isAccounting:true, isPaid:3);

                totCost.Text = "0";
                totSale.Text = "0";
                totPaid.Text = "0";
                totprofit.Text = "0";
                totav.Text = "0";

                if (CommonMethods.pubTable.Rows.Count == 0)
                {
                    aviationListView.DataContext = CommonMethods.pubTable;
                    return;
                }
                

                MyHelper.totalCost = 0;
                MyHelper.totalSale = 0;
                MyHelper.paid = 0;
                MyHelper.profit = 0;
                
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["total_sale"]);
                    }catch{}

                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try
                    {
                        MyHelper.paid += Convert.ToDouble(row["av_paid_price"]);
                    }catch{}
                }

                MyHelper.profit = MyHelper.paid - MyHelper.totalCost;

                aviationListView.DataContext = CommonMethods.pubTable;
                totav.Text = CommonMethods.pubTable.Rows.Count.ToString();

                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totPaid.Text = MyHelper.paid.ToString();
                totprofit.Text = MyHelper.profit.ToString();
                if (MyHelper.profit < 0)
                    totprofit.Background = Brushes.Red;
                else
                {
                    totprofit.Background = Brushes.Green;
                }
            }), DispatcherPriority.Background);
        }
        

        private void ToDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshAviation();
        }
        

        private void refreshAviation_Click(object sender, MouseButtonEventArgs e)
        {
            accountCtr.avAcountingsCtr = null;
            accountCtr.showPages(0);
        }

        private void AviationListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            popWin = new PopupWindow();
            aviationController = new AviationController(
                bookValue:Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));
            popWin.popupContainer.Children.Add(aviationController);
            popWin.ShowDialog();
            refreshAviation();
        }


        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;

            FinishQueries.finishAviation(
                Convert.ToInt32(CommonMethods.dataRowView["booking_id"])
            );

            //CommonMethods.pubTable = CommonMethods
            //    .getAviations($" WHERE av_booking_id={CommonMethods.dataRowView["booking_id"]} " +
            //                  $"AND av_paid=0 ");
            //foreach (DataRow row in CommonMethods.pubTable.Rows)
            //{
            //    try
            //    {
            //        CommonMethods.insertTransacation(
            //            Convert.ToInt32(row["av_booking_id"]),
            //            Convert.ToInt32(row["av_id"]),
            //            1,
            //            Convert.ToDouble(row["tot_sale"]),
            //            "",
            //            1
            //        );

            //        CommonMethods.updateSafe(Convert.ToDouble(row["tot_sale"]), "+");

            //        CommonMethods.updatePayAviation(Convert.ToInt32(row["av_id"]), false);
            //    }catch{}
            //}
            
            refreshAviation();
        }


        private void Book_stat_combo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshAviation();
        }
    }
}
