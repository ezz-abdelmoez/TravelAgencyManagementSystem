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

namespace Travel_Company.pages.emp
{
    /// <summary>
    /// Interaction logic for EmpSalaryAndLoanCtr.xaml
    /// </summary>
    public partial class EmpSalaryAndLoanCtr : UserControl
    {
        private PopupWindow popWin;
        private AddSpendingCtr addSpendingCtr;
        private EmployeesController employeesController;

        public EmpSalaryAndLoanCtr(EmployeesController employeesController)
        {
            InitializeComponent();
            this.employeesController = employeesController;

            fromDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            getEmp();
        }

        public void getEmp()
        {
            empCombo.DataContext = CommonMethods.getContacts();
            empCombo.SelectedIndex = 0;
        }

        public void getSalaryLoad()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (empCombo.SelectedIndex == -1)
                    return;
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
                    -1, 
                    MyHelper.fdate, 
                    MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime, Convert.ToInt32(empCombo.SelectedValue), 
                    isSpend:0);
                
                MyHelper.totalCost = 0;

                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["tran_amount"]);
                    }catch{}
                }

                salaryListView.DataContext = CommonMethods.pubTable;
                tot.Text = CommonMethods.pubTable.Rows.Count.ToString();
                totSpend.Text = MyHelper.totalCost.ToString();
            }), DispatcherPriority.Background);
        }

        private void add_salary_load_md(object sender, MouseButtonEventArgs e)
        {
            if (empCombo.SelectedIndex == -1)
            {
                MessageBox.Show("choose employee");
                return;
            }
            popWin = new PopupWindow();
            addSpendingCtr = new AddSpendingCtr(popWin, Convert.ToInt32(empCombo.SelectedValue));
            popWin.popupContainer.Children.Add(addSpendingCtr);
            popWin.ShowDialog();
            getSalaryLoad();
        }

        private void refresh_salary_md(object sender, MouseButtonEventArgs e)
        {
            employeesController.salaryAndLoanCtr = null;
            employeesController.showPage(1);
        }

        private void EmpCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (empCombo.SelectedIndex == -1)
                return;
            getSalaryLoad();
        }

        private void delete_emp_spend_md(object sender, MouseButtonEventArgs e)
        {
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete"], 
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                CommonMethods.deleteSpending(
                    Convert.ToInt32(CommonMethods.dataRowView["tran_id"]), 
                    Convert.ToDouble(CommonMethods.dataRowView["tran_amount"]));
                getSalaryLoad();
            }
        }
    }
}
