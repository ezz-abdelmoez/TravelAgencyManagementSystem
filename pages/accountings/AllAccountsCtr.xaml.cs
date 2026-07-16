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
using Travel_Company.pages.manager_pages;

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for AllAccountsCtr.xaml
    /// </summary>
    public partial class AllAccountsCtr : UserControl
    {
        private AccountsController accountCtr = null;

        public AllAccountsCtr(AccountsController accountCtr=null)
        {
            InitializeComponent();
            this.accountCtr = accountCtr;

            DataContext = this;

            
        }

        private void AllAccountsCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            book_stat_combo.SelectedIndex = 0;
            refreshAllAccounting();
            setProgAndFiles();
            setBookingCombo();
            

            //events
            fileCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            book_stat_combo.SelectionChanged += ProgCombo_OnSelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            fromDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;
            toDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;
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

        public void refreshAllAccounting()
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
                     MyHelper.fdate, 
                    MyHelper.tdate, 
                    MyHelper.fromDateTime, MyHelper.toDateTime,
                    isAllAccount:true
                    );

                totCost.Text = "0";
                totSale.Text ="0";
                totPaid.Text ="0";
                totprofit.Text = "0";

                if (CommonMethods.pubTable.Rows.Count == 0)
                {
                    CommonMethods.pubTable = new DataTable();
                    allAccountListView.DataContext = CommonMethods.pubTable.DefaultView;
                    return;
                }

                MyHelper.totalCost = 0;
                MyHelper.totalSale = 0;
                MyHelper.profit = 0;
                MyHelper.paid = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    if (row["final_buy"] is DBNull)
                    {
                        row["final_buy"] =
                            Convert.ToDouble(row["total_av_buy"] is DBNull ? 0 : row["total_av_buy"])+
                            Convert.ToDouble(row["total_prog_buy"] is DBNull ? 0 : row["total_prog_buy"]) +
                            Convert.ToDouble(row["total_hotel_buy"] is DBNull ? 0 : row["total_hotel_buy"]) +
                            Convert.ToDouble(row["total_room_buy"] is DBNull ? 0 : row["total_room_buy"]) +
                            Convert.ToDouble(row["total_transport_buy"] is DBNull ? 0 : row["total_transport_buy"]) +
                            Convert.ToDouble(row["total_service_buy"] is DBNull ? 0 : row["total_service_buy"]);
                    }

                    if (row["final_sale"] is DBNull)
                    {
                        row["final_sale"] =
                            Convert.ToDouble(row["total_av_sale"] is DBNull ? 0 : row["total_av_sale"])+
                            Convert.ToDouble(row["total_prog_sale"] is DBNull ? 0 : row["total_prog_sale"]) +
                            Convert.ToDouble(row["total_hotel_sale"] is DBNull ? 0 : row["total_hotel_sale"]) +
                            Convert.ToDouble(row["total_room_sale"] is DBNull ? 0 : row["total_room_sale"]) +
                            Convert.ToDouble(row["total_transport_sale"] is DBNull ? 0 : row["total_transport_sale"]) +
                            Convert.ToDouble(row["total_service_sale"] is DBNull ? 0 : row["total_service_sale"]);
                    }

                    if (row["final_paid"] is DBNull)
                    {
                        row["final_paid"] =
                            Convert.ToDouble(row["total_av_paid"] is DBNull ? 0 : row["total_av_sale"])+
                            Convert.ToDouble(row["total_prog_paid"] is DBNull ? 0 : row["total_prog_paid"]) +
                            Convert.ToDouble(row["total_hotel_paid"] is DBNull ? 0 : row["total_hotel_paid"]) +
                            Convert.ToDouble(row["total_room_paid"] is DBNull ? 0 : row["total_room_paid"]) +
                            Convert.ToDouble(row["total_transport_paid"] is DBNull ? 0 : row["total_transport_paid"]) +
                            Convert.ToDouble(row["total_service_paid"] is DBNull ? 0 : row["total_service_paid"]);
                    }


                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["final_buy"]);
                    }catch{}
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["final_sale"]);
                    }catch{}
                    try
                    {
                        MyHelper.paid += Convert.ToDouble(row["final_paid"]);
                    }catch{}

                  
                }

                allAccountListView.DataContext = CommonMethods.pubTable.DefaultView;

                MyHelper.profit = MyHelper.paid - MyHelper.totalCost;
                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totPaid.Text = MyHelper.paid.ToString();
                totprofit.Text = MyHelper.profit.ToString();
                if (MyHelper.profit >= 0)
                {
                    totprofit.Background = Brushes.Green;
                }
                else
                {
                    totprofit.Background = Brushes.Red;
                }
                
                tot.Text = allAccountListView.Items.Count.ToString();
            }), DispatcherPriority.Background);
        }


        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshAllAccounting();
        }

        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshAllAccounting();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshAllAccounting();
        }

        private void refreshRoomList_Click(object sender, MouseButtonEventArgs e)
        {
            accountCtr.allAccountsCtr = null;
            accountCtr.showPages(7);
        }

        private void pay_all_click(object sender, RoutedEventArgs e)
        {
            
        }

       
    }
}
