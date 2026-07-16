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

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for SafeAccountingCtr.xaml
    /// </summary>
    public partial class SafeAccountingCtr : UserControl
    {
        private SafeCtr safeCtr = null;
        public SafeAccountingCtr(SafeCtr safeCtr=null)
        {
            InitializeComponent();
            this.safeCtr = safeCtr;

            setProgAndFiles();
            setBookingCombo();
            book_stat_combo.SelectedIndex = 0;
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

                
                bookCombo.DataContext = DBFilter.filterBookings(MyHelper.fileId, 
                     -1, book_stat_combo.SelectedIndex
                    ).DefaultView;
            }), DispatcherPriority.Background);
        }

        public void refreshTransaction()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (CommonMethods.checkSafe())
                {
                    safeBalanceTB.Text = CommonMethods.getCurrentSafe()
                        .Rows[0]["sbalance"].ToString();
                }
                if (progCombo.SelectedIndex > -1) MyHelper.progId = (int)progCombo.SelectedValue;
                else MyHelper.progId = -1;

                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;

                if (bookCombo.SelectedIndex > -1) MyHelper.bookId = (int)bookCombo.SelectedValue;
                else MyHelper.bookId = -1;

                //if (fromDate.SelectedDate.HasValue)
                //{
                //    MyHelper.fdate = true;
                //    MyHelper.fromDateTime = fromDate.SelectedDate.Value;
                //}
                //else
                //{
                //    MyHelper.fdate = false;
                //    MyHelper.fromDateTime = new DateTime();
                //}

                //if (toDate.SelectedDate.HasValue)
                //{
                //    MyHelper.tdate = true;
                //    MyHelper.toDateTime = toDate.SelectedDate.Value;
                //}
                //else
                //{
                //    MyHelper.tdate = false;
                //    MyHelper.toDateTime = new DateTime();
                //}

                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = DBFilter.filterTransactions(MyHelper.fileId, MyHelper.progId,
                    MyHelper.bookId, book_stat_combo.SelectedIndex
                    );

                
                MyHelper.totalSale = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_amount"]);
                    }catch{}
                }

                transactionListView.DataContext = CommonMethods.pubTable.DefaultView;
                
                tot.Text = transactionListView.Items.Count.ToString();
                totAmount.Text = MyHelper.totalSale.ToString();
            }), DispatcherPriority.Background);
        }


        private void ProgCombo_OnSelectionChanged(object sender, TextChangedEventArgs e)
        {
            setBookingCombo();
            refreshTransaction();
        }

        private void BookCombo_OnSelectionChanged(object sender, TextChangedEventArgs e)
        {
            refreshTransaction();
        }


        private void refreshRoomList_Click(object sender, MouseButtonEventArgs e)
        {
            safeCtr.safeAccountingCtr = null;
            safeCtr.showPage(1);
        }


        private TransacCtr transacCtr;
        private PopupWindow popWin;
        private void TransactionListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            transacCtr = new TransacCtr(
                Convert.ToInt32(CommonMethods.dataRowView["booking_id"]));
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(transacCtr);
            popWin.ShowDialog();
        }
    }

}
