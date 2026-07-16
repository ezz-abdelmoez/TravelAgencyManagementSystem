using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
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
using Travel_Company.pages.manager_pages;
using Travel_Company.pages.sub_controller;
using Travel_Company.reports;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for ServicesController.xaml
    /// </summary>
    public partial class ServicesController : UserControl
    {

        private ManagerPage mg;
        private PopupWindow popWin;
        private ServicesAddCtr serviceAddCtr;
        private ViewTaskCtr viewTaskCtr;

        private int bookingValue = -1;

        int counter = 0, perPage = 30, currentPage=1;
        int pages =0;


        public ServicesController(int bookValue = -1, ManagerPage mg=null)
        {
            InitializeComponent();
            this.mg = mg;
            this.bookingValue = bookValue;
            
        }

        private void ServicesController_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (bookingValue > 0)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    wrapComboPanel.Visibility = Visibility.Collapsed;
                    serviceTasksListBox.Visibility = Visibility.Collapsed;
                    showTasksBtn.Visibility = Visibility.Collapsed;
                    resetBorder.Visibility = Visibility.Collapsed;
                    PrintBorder.Visibility = Visibility.Collapsed;
                    itemPerBorder.Visibility = Visibility.Collapsed;
                    totTasks.Visibility = Visibility.Collapsed;
                    servicesListView.SetValue(Grid.ColumnProperty, 0);
                    servicesListView.SetValue(Grid.ColumnSpanProperty, 2);

                    bookCombo.SelectedValue = bookingValue.ToString();
                    
                    refreshServices();
                    
                }));
               
                return;
            }

            book_stat_combo.SelectedIndex = 0;
            isPaidCombo.SelectedIndex = 0;
            ascCheckBox.IsChecked = true;
            
            
            getServiceTasks();
            setProgAndFiles();
            setCombos();
            setBookingCombo();

            refreshServices();
            
            // events
            fileCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            book_stat_combo.SelectionChanged += ProgCombo_OnSelectionChanged;
            isPaidCombo.SelectionChanged += IsPaidCombo_OnSelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            fromLocationCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            toLocationCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            fromDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;
            toDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;
            ascCheckBox.Checked += ToggleButton_OnChecked;
            ascCheckBox.Unchecked += ToggleButton_OnChecked;




            perPageTB.Text = perPage.ToString();
            perPageTB.KeyDown += PerPageTB_OnTextChanged;

            currentPgTb.Text = currentPage.ToString();
        }

        private void PerPageTB_OnTextChanged(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                perPage = Convert.ToInt32(perPageTB.Text);
                refreshServices();
            }
        }

        private void prev_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage < pages)
            {
                currentPage++;
                currentPgTb.Text = currentPage.ToString();
                refreshServices();
            }
            (sender as Border).IsEnabled = true;
        }

        private void next_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage > 1)
            {
                currentPage--;
                currentPgTb.Text = currentPage.ToString();
                refreshServices();
            }
            (sender as Border).IsEnabled = true;
        }

        public void getServiceTasks()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                serviceTasksListBox.DataContext = CommonMethods.getTasks(
                    " WHERE task_service=true AND booking_status=0 " + 
                    "AND (task_status=0 OR task_status=1 OR task_status=4) ");

                totTasks.Text = serviceTasksListBox.Items.Count.ToString();

            }), DispatcherPriority.Background);
        }

        private void setCombos()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                fromLocationCombo.DataContext = CommonMethods
                    .getServices("","",
                        " SELECT service_from_location FROM Service " +
                        "GROUP BY service_from_location ORDER BY service_from_location ");
                toLocationCombo.DataContext = CommonMethods
                    .getServices("","",
                        " SELECT service_to_location FROM Service " +
                        "GROUP BY service_to_location ORDER BY service_to_location ");
            }), DispatcherPriority.Background);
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


        private void addServiceBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            serviceAddCtr = new ServicesAddCtr(popWin);
            popWin.popupContainer.Children.Add(serviceAddCtr);
            popWin.ShowDialog();
            refreshServices();
            (sender as Border).IsEnabled = true;
        }


        private void editServiceBtn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            serviceAddCtr = new ServicesAddCtr(popWin, Convert.ToInt32(row["service_id"]));
            popWin.popupContainer.Children.Add(serviceAddCtr);
            popWin.ShowDialog();
            refreshServices();
            (sender as Border).IsEnabled = true;
        }

        public void refreshServices()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                if (bookingValue > 0)
                {
                    CommonMethods.pubTable = DBFilter.filterService(
                        bookId: bookingValue, isPaid: 3);
                }
                else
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


                    CommonMethods.pubTable = DBFilter.filterService(MyHelper.fileId, 
                        MyHelper.bookId,
                        fromLocationCombo.Text, toLocationCombo.Text, MyHelper.fdate, MyHelper.tdate,
                        MyHelper.fromDateTime, MyHelper.toDateTime,
                        book_stat_combo.SelectedIndex, isPaidCombo.SelectedIndex,
                        ascCheckBox.IsChecked.Value);
                }

                // for pagination
                int fromIndex, toIndex;
                toIndex = perPage * currentPage;
                fromIndex = toIndex - perPage;

                pages = (CommonMethods.pubTable.Rows.Count / perPage)+1;

                pagesTB.Text = pages.ToString();
                perPageTB.Text = perPage.ToString();
                currentPgTb.Text = currentPage.ToString();

                CommonMethods.usedTable = new DataTable(CommonMethods.pubTable.TableName);
                CommonMethods.removedTable = new DataTable(CommonMethods.pubTable.TableName);

                CommonMethods.usedTable = CommonMethods.pubTable.Clone();
                CommonMethods.removedTable = CommonMethods.pubTable.Clone();
                CommonMethods.usedTable.Columns.Add("index", typeof(int));
                counter = 0;



                MyHelper.totalCost = 0;
                MyHelper.totalSale = 0;
                MyHelper.paid = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    
                    try
                    {
                        MyHelper.totalCost += Convert.ToDouble(row["tot_buy"]);
                    }catch{}

                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }catch{}
                    try
                    {
                        MyHelper.paid += Convert.ToDouble(row["service_paid_price"]);
                    }catch{}

                    if (fromIndex < toIndex && fromIndex == counter)
                    {
                        CommonMethods.usedTable.ImportRow(row);
                        CommonMethods.usedTable.Rows[(perPage - (toIndex - fromIndex))]["index"] = (counter + 1).ToString();
                        fromIndex++;

                    }else
                    {
                        CommonMethods.removedTable.ImportRow(row);
                    }
                    counter++;

                }

                MyHelper.profit = MyHelper.paid - MyHelper.totalCost;
                servicesListView.DataContext = CommonMethods.usedTable.DefaultView;

                totTrans.Text = CommonMethods.pubTable.Rows.Count.ToString();
                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totPaid.Text = MyHelper.totalSale.ToString();
                totProfit.Text = MyHelper.profit.ToString();
                if (MyHelper.profit < 0)
                    totProfit.Background = Brushes.Red;
                else
                {
                    totProfit.Background = Brushes.Green;
                }

            }), DispatcherPriority.Background);
        }


        private void deleteServiceBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete_service"],
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                CommonMethods.updateSafe(Convert.ToDouble(
                        CommonMethods.dataRowView.Row["tot_buy"]),
                    "+");
                // CommonMethods.insertTransacation(
                //     Convert.ToInt32(CommonMethods.dataRowView["service_booking_id"]),
                //     Convert.ToInt32(CommonMethods.dataRowView["service_id"]),
                //     3,
                //     Convert.ToDouble(CommonMethods.dataRowView["tot_buy"]),
                //     "",
                //     1
                // );

                CommonMethods.deleteTransaction("service", 
                    Convert.ToInt32(CommonMethods.dataRowView.Row["service_id"]));

                CommonMethods.deleteService(
                    Convert.ToInt32(CommonMethods.dataRowView["service_id"]));
                refreshServices();
            }
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshServices();
        }

        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshServices();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshServices();
        }

        //private void ServiceTasksListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (serviceTasksListBox.SelectedIndex > -1)
        //    {
        //        try
        //        {
        //            popWin.Close();
        //        }catch{}
        //        popWin = new PopupWindow();
        //        viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(serviceTasksListBox.SelectedValue), getServiceTasks);
        //        popWin.popupContainer.Children.Add(viewTaskCtr);
        //        popWin.Show();
        //    }
        //}

        private void refreshService_Click(object sender, MouseButtonEventArgs e)
        {
            mg.servicesCtr = null;
            mg.showPages(5);
        }

        private void copyServiceBtn_md(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            serviceAddCtr = new ServicesAddCtr(popWin, -1, Convert.ToInt32(row["service_id"]));
            popWin.popupContainer.Children.Add(serviceAddCtr);
            popWin.ShowDialog();
            refreshServices();
            (sender as Border).IsEnabled = true;
        }

        private void IsPaidCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshServices();
        }

        private PayCtr payCtr;
        private double paidValue;

        private void payHotelMethod(double val=-1)
        {
            
            paidValue = val;
        }

        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            
            paidValue = -1;
            payCtr = new PayCtr(payHotelMethod, 
                CommonMethods.dataRowView["tot_sale"].ToString());
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(payCtr);
            popWin.ShowDialog();
            if (paidValue == -1)
            {
                return;
            }
            
            CommonMethods.insertTransacation(
                Convert.ToInt32(CommonMethods.dataRowView["service_booking_id"]),
                Convert.ToInt32(CommonMethods.dataRowView["service_id"]),
                3,
                paidValue,
                "",
                1
            );

            CommonMethods.updateSafe(
                paidValue, "+");

            CommonMethods.updatePayService(
                Convert.ToInt32(CommonMethods.dataRowView["service_id"]),
                paidValue, true);
            refreshServices();
        }

        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshServices();
        }

        private void show_hide_tasks_click(object sender, RoutedEventArgs e)
        {
            if (serviceTasksListBox.Visibility == Visibility.Visible)
            {
                serviceTasksListBox.Visibility = Visibility.Collapsed;
                totTasks.Visibility = Visibility.Collapsed;
            }
            else
            {
                serviceTasksListBox.Visibility = Visibility.Visible;
                totTasks.Visibility = Visibility.Visible;
            }
        }

        private ReportsWindow reportsWindow;
        private void print_service_md(object sender, MouseButtonEventArgs e)
        {
            if (servicesListView.Items.Count == 0) return;
            try
            {
                setServiceTable();
                reportsWindow = new ReportsWindow("service", CommonMethods.pubTable);
                reportsWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void setServiceTable()
        {
            CommonMethods.pubTable = new DataTable();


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


            CommonMethods.pubTable = DBFilter.filterService(MyHelper.fileId, 
                MyHelper.bookId,
                fromLocationCombo.Text, toLocationCombo.Text, MyHelper.fdate, MyHelper.tdate,
                MyHelper.fromDateTime, MyHelper.toDateTime,
                book_stat_combo.SelectedIndex, isPaidCombo.SelectedIndex,
                ascCheckBox.IsChecked.Value);
        }

        private void ServiceTasksListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                popWin.Close();
            }catch{}
            popWin = new PopupWindow();
            viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(serviceTasksListBox.SelectedValue), getServiceTasks);
            popWin.popupContainer.Children.Add(viewTaskCtr);
            popWin.Show();
        }

        private void return_btn_click(object sender, RoutedEventArgs e)
        {
            if (!CommonMethods.beSure(LocalizedLangs.Instance["return"],
                    LocalizedLangs.Instance["are_you_sure"]))
                return;

            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;

            MyHelper.totalCost = Convert.ToDouble(DB.getData(
                "SELECT tran_amount AS cost_t " +
                "FROM Transac WHERE tran_service_type='service' AND " +
                $"tran_service_id={CommonMethods.dataRowView["service_id"]} " +
                $"AND tran_dir=1 ").Rows[0]["cost_t"]);

            CommonMethods.deleteTransaction("service", 
                Convert.ToInt32(CommonMethods.dataRowView["service_id"]), 1);

            CommonMethods.updateSafe(
                MyHelper.totalCost, "-");

            CommonMethods.updatePayService(
                Convert.ToInt32(CommonMethods.dataRowView["service_id"]), 
                0, true, 0);
            refreshServices();
        }

        
    }
}
