using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.pages.add_controller;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for DaysCtr.xaml
    /// </summary>
    public partial class DaysCtr : UserControl
    {
        public string mainQuery = "";
        private PopupWindow popWin;
        private AddDayCtr addDayCtr;
        private DayActivityCtr dayActivityCtr;

        private Action action;

        public DaysCtr(int progId = -1, Action action=null)
        {
            InitializeComponent();
            this.action = action;
            if (action == null)
            {
                exitBorder.Visibility = Visibility.Collapsed;
            }

            progCombo.DataContext = CommonMethods.getPrograms();
            if(progId > -1)
                progCombo.SelectedValue = progId.ToString();
            else
            {
                progCombo.SelectedIndex = 0;
            }
        }


        public void refreshDays()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = 
                    CommonMethods.getDays($" WHERE day_prog_id={progCombo.SelectedValue} ");

                MyHelper.totalSale = 0;
                MyHelper.totalCost = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }catch{}
                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["tot_cost"]);
                    }
                    catch { }
                }

                daysListView.DataContext = CommonMethods.pubTable.DefaultView;
                totalTB.Text = daysListView.Items.Count.ToString();
                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totProfit.Text = (MyHelper.totalSale - MyHelper.totalCost).ToString();

            }), DispatcherPriority.Background);
        }

        private void newDayBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addDayCtr = new AddDayCtr(popWin, -1,progCombo.SelectedIndex);
            popWin.popupContainer.Children.Add(addDayCtr);
            popWin.ShowDialog();
            refreshDays();
            (sender as Border).IsEnabled = true;
        }

        private void edit_days_click(object sender, RoutedEventArgs e)
        {
            DataRowView row =(sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addDayCtr = new AddDayCtr(popWin, Convert.ToInt32(row["day_id"]));
            popWin.popupContainer.Children.Add(addDayCtr);
            popWin.ShowDialog();
            refreshDays();

            (sender as Border).IsEnabled = true;
        }

        private void delete_days_click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Day", "Are You Sure?"))
            {
                int id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["day_id"]);
                DB.Delete($"DELETE * FROM ProgDays WHERE day_id={id}", false);
                DB.Delete($"DELETE * FROM DayActivity WHERE activity_day_id={id}");
                refreshDays();
            }
        }

        private void show_service_click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Button).DataContext as DataRowView;

            (sender as Button).IsEnabled = false;
            popWin = new PopupWindow();
            dayActivityCtr = new DayActivityCtr(Convert.ToInt32(row["day_id"]));
            popWin.ShowDialog();
            (sender as Button).IsEnabled = true;
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshDays();
        }


        private void DaysListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            popWin = new PopupWindow();
            dayActivityCtr = new DayActivityCtr(Convert.ToInt32(CommonMethods.dataRowView["day_id"]));
            popWin.popupContainer.Children.Add(dayActivityCtr);
            popWin.ShowDialog();
            refreshDays();
        }

        private void UIElement_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            action.Invoke();
        }

        private void show_activity_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            popWin = new PopupWindow();
            dayActivityCtr = new DayActivityCtr(
                Convert.ToInt32(CommonMethods.dataRowView["day_prog_id"])
                    ,Convert.ToInt32(CommonMethods.dataRowView["day_id"])
                );
            popWin.popupContainer.Children.Add(dayActivityCtr);
            popWin.ShowDialog();
            refreshDays();
        }
    }
}
