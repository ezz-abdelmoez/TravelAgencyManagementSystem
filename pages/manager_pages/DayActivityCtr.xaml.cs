using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.pages.add_controller;

namespace Travel_Company.pages.manager_pages
{
    public partial class DayActivityCtr : UserControl
    {
        private PopupWindow popWin;
        private AddActivityCtr addActivityCtr;
        private DataRowView row;
        public string day_name = "";
        public int day_id = -1;

        private Action action;
        
        
        public DayActivityCtr(int progId=-1,int dayId=-1, Action action=null)
        {
            InitializeComponent();
            this.day_id = dayId;
            this.action = action;
            
            refreshActivity();

            progCombo.DataContext = CommonMethods.getPrograms();
            //progCombo.DataContext = CommonMethods.getProgramDays();
            progCombo.SelectedValue = progId;
            if (dayId > -1)
            {
                progCombo.SelectedValue = dayId;
            }
            else
            {
                progCombo.SelectedIndex = 0;
            }
        }

        private void refreshActivity()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.myQu = "";
                CommonMethods.pubTable = new DataTable();
                if (progCombo.SelectedIndex > -1)
                {
                    CommonMethods.myQu = $" WHERE activity_day_id={progCombo.SelectedValue} ";
                    CommonMethods.pubTable = CommonMethods.getActivity(CommonMethods.myQu);
                }
                MyHelper.totalSale = 0;
                MyHelper.totalCost = 0;

                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["activity_sale_price"]);
                    }
                    catch { }
                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["activity_buy_price"]);
                    }
                    catch { }
                }

                activityListView.DataContext = CommonMethods.pubTable.DefaultView;
                totalTB.Text = activityListView.Items.Count.ToString();
                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();

            }), DispatcherPriority.Background);
        }

        private void NewActivityBtn_OnClick(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addActivityCtr = new AddActivityCtr(popWin, -1, 
                (int)progCombo.SelectedIndex);
            popWin.popupContainer.Children.Add(addActivityCtr);
            popWin.ShowDialog();
            refreshActivity();
            (sender as Border).IsEnabled = true;
        }

        private void delete_activity_click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Activity", "Are you Sure"))
            {
                row = (sender as Border).DataContext as DataRowView;
                DB.Delete($"DELETE * FROM DayActivity " +
                          $"WHERE activity_id={row["activity_id"]}");
                refreshActivity();
            }
        }

        private void edit_activity_click(object sender, RoutedEventArgs e)
        {
            row = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addActivityCtr = new AddActivityCtr(popWin, id:Convert.ToInt32(row["activity_id"]));
            popWin.popupContainer.Children.Add(addActivityCtr);
            popWin.ShowDialog();
            refreshActivity();
            (sender as Border).IsEnabled = true;
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
            // if(progCombo.SelectedIndex > -1)
            // {
            //     daysCombo.DataContext = CommonMethods.getProgramDays(
            //         $" WHERE day_prog_id={progCombo.SelectedValue} ");
            //     
            // }
            // else
            // {
            //     daysCombo.DataContext = CommonMethods.getProgramDays();
            //     daysCombo.SelectedIndex = 0;
            // }
            //
            // if (day_id > -1)
            // {
            //     daysCombo.SelectedValue = day_id;
            //     day_id = -1;
            // }
            //
            // if(daysCombo.Items.Count == 0)
            //     refreshActivity();
            refreshActivity();
        }

        private void DaysCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshActivity();
        }

        private void hide_activity_page_border_md(object sender, MouseButtonEventArgs e)
        {
            action.Invoke();
        }
    }
}