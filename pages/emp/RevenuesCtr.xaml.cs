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
using Travel_Company.pages.accountings;
using Travel_Company.pages.controller;

namespace Travel_Company.pages.emp
{
    /// <summary>
    /// Interaction logic for RevenuesCtr.xaml
    /// </summary>
    public partial class RevenuesCtr : UserControl
    {
        private PopupWindow popWin;
        private AddSpendingCtr addSpendingCtr;
        private SafeCtr safeCtr;

        public RevenuesCtr(SafeCtr safeCtr=null)
        {
            InitializeComponent();
            this.safeCtr = safeCtr;

            addedbyCombo.DataContext = CommonMethods.getUsers();
            refreshRevenues();
        }


        public void refreshRevenues()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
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
                CommonMethods.pubTable = DBFilter.filterSpending(
                    Convert.ToInt32(addedbyCombo.SelectedValue), 
                    MyHelper.fdate, 
                    MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime, isSpend:1);
                
                MyHelper.totalCost = 0;

                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["tran_amount"]);
                    }catch{}
                }

                spendListview.DataContext = CommonMethods.pubTable;
                tot.Text = CommonMethods.pubTable.Rows.Count.ToString();
                totrevenus.Text = MyHelper.totalCost.ToString();
                safeBalanceTB.Text = CommonMethods.getCurrentSafe().Rows[0]["sbalance"].ToString();

            }), DispatcherPriority.Background);
        }

        private void AddedbyCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            refreshRevenues();
        }

        private void ToDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshRevenues();
        }

        private void refresh_spending_md(object sender, MouseButtonEventArgs e)
        {
            safeCtr.revenuesCtr = null;
            safeCtr.showPage(2);
        }

        private void add_new_spend_md(object sender, MouseButtonEventArgs e)
        {
            popWin = new PopupWindow();
            addSpendingCtr = new AddSpendingCtr(popWin, -1,isSpend:false);
            popWin.popupContainer.Children.Add(addSpendingCtr);
            popWin.ShowDialog();
            refreshRevenues();
        }

        private void delete_revenue_md(object sender, MouseButtonEventArgs e)
        {
            if (CommonMethods.beSure("Delete Revenues", "Are you sure?"))
            {
                CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                CommonMethods.deleteSpending(
                    Convert.ToInt32(CommonMethods.dataRowView["tran_id"]),
                    Convert.ToDouble(CommonMethods.dataRowView["tran_amount"]), 
                    "-"
                );
                refreshRevenues();
            }
        }
    }
}
