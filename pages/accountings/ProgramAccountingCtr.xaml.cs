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
using Travel_Company.pages.add_controller;
using Travel_Company.pages.controller;
using Travel_Company.pages.manager_pages;

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for ProgramAccountingCtr.xaml
    /// </summary>
    public partial class ProgramAccountingCtr : UserControl
    {
        private PopupWindow popWin;
        private AccountsController accountCtr = null;


        public ProgramAccountingCtr(AccountsController accountCtr=null)
        {
            InitializeComponent();
            this.accountCtr = accountCtr;

            
        }

        private void ProgramAccountingCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            book_stat_combo.SelectedIndex = 0;
            refreshPrograms();
            setProgAndFiles();
            setBookingCombo();


            progCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            fileCombo.SelectionChanged += FileCombo_OnSelectionChanged;
            book_stat_combo.SelectionChanged += FileCombo_OnSelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnSelectionChanged;

            fromDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;
            toDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;

            ascCheckBox.Checked += ToggleButton_OnChecked;
            ascCheckBox.Unchecked += ToggleButton_OnChecked;

        }

        private void setProgAndFiles()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                progCombo.DataContext = CommonMethods.getPrograms();
                fileCombo.DataContext = CommonMethods.getFiles();
            }), DispatcherPriority.Background);
        }

        private void setBookingCombo()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;
                if (progCombo.SelectedIndex > -1) MyHelper.progId = (int)progCombo.SelectedValue;
                else MyHelper.progId = -1;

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
                    MyHelper.toDateTime, asc:ascCheckBox.IsChecked.Value).DefaultView;
            }), DispatcherPriority.Background);
        }

        public void refreshPrograms()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (progCombo.SelectedIndex > -1) MyHelper.progId = (int)progCombo.SelectedValue;
                else MyHelper.progId = -1;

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
                // CommonMethods.pubTable = DBFilter.filterBookings(MyHelper.fileId,
                //     MyHelper.progId, MyHelper.bookId,  
                //     book_stat_combo.SelectedIndex, isAllAccount:false);

                CommonMethods.pubTable = DBFilter.filterProgs(MyHelper.fileId,
                    MyHelper.bookId,  
                    MyHelper.progId, 
                    MyHelper.fdate, 
                    MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime, book_stat_combo.SelectedIndex, 
                    asc:ascCheckBox.IsChecked.Value, isAccounting:true);

                programsListView.DataContext = CommonMethods.pubTable.DefaultView;

                totCost.Text = "0";
                totSale.Text = "0";
                totPaid.Text = "0";
                tot.Text = "0";
                totprofit.Text = "0";

                if (CommonMethods.pubTable.Rows.Count == 0)
                {
                    return;
                }


                MyHelper.totalCost = 0;
                MyHelper.totalSale = 0;
                MyHelper.paid = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        // MyHelper.totalCost += Convert.ToDouble(row["final_buy"]);
                        MyHelper.totalCost += Convert.ToDouble(row["tot_buy"]);
                    }catch{}
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }catch{}
                    try
                    {
                        MyHelper.paid += Convert.ToDouble(row["tp_paid"]);
                    }catch{}
                    try
                    {
                        MyHelper.profit += Convert.ToDouble(row["tp_profit"]);
                    }catch{}
                }

                 MyHelper.profit = MyHelper.paid - MyHelper.totalCost;
           
                
                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totPaid.Text = MyHelper.paid.ToString();
                tot.Text = programsListView.Items.Count.ToString();
                totprofit.Text = MyHelper.profit.ToString();
                if (MyHelper.profit < 0)
                    totprofit.Background = Brushes.Red;
                else
                {
                    totprofit.Background = Brushes.Green;
                }
               
                
            }), DispatcherPriority.Background);
        }



        private void refresh_btn_md(object sender, MouseButtonEventArgs e)
        {
            accountCtr.programAccountingCtr = null;
            accountCtr.showPages(5);
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshPrograms();
        }

        private void FileCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshPrograms();
        }

        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshPrograms();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshPrograms();
        }

        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            FinishQueries.finishProgram(
                Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));
            //CommonMethods.insertTransacation(
            //    Convert.ToInt32(CommonMethods.dataRowView["booking_id"]),
            //    Convert.ToInt32(CommonMethods.dataRowView["prog_id"]),
            //    0,
            //    Convert.ToDouble(CommonMethods.dataRowView["total_sale"]),
            //    "",
            //    1
            //);

            //CommonMethods.updateSafe(Convert.ToDouble(CommonMethods.dataRowView["total_sale"]), "+");
            //CommonMethods.updatePayProgBooking(Convert.ToInt32(CommonMethods.dataRowView["booking_id"]), false); 
            
            MessageBox.Show("Done");
            refreshPrograms();
        }


        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshPrograms();
        }

       
    }
}
