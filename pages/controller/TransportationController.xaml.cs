using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using Travel_Company.pages.sub_controller;
using Travel_Company.reports;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for TransportationController.xaml
    /// </summary>
    public partial class TransportationController : UserControl
    {
        private ManagerPage mg;
        private PopupWindow popWin;
        private TransportationAddCtr addTransportCtr;

        private int bookingValue = -1;

        int counter = 0, perPage = 30, currentPage=1;
        int pages =0;

        
        private ViewTaskCtr viewTaskCtr;

        public TransportationController(int bookValue=-1, ManagerPage mg=null)
        {
            InitializeComponent();
            this.mg = mg;
            this.bookingValue = bookValue;

            
        }

        private void TransportationController_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (bookingValue > 0)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    wrapComboPanel.Visibility = Visibility.Collapsed;
                    transTasksListBox.Visibility = Visibility.Collapsed;
                    showTasksBtn.Visibility = Visibility.Collapsed;
                    transportBorder.Visibility = Visibility.Collapsed;
                    totTasks.Visibility = Visibility.Collapsed;
                    itemPerBorder.Visibility = Visibility.Collapsed;
                    resetBorder.Visibility = Visibility.Collapsed;
                    transportListView.SetValue(Grid.ColumnProperty, 0);
                    transportListView.SetValue(Grid.ColumnSpanProperty, 2);

                    bookCombo.SelectedValue = bookingValue;
                    
                    refreshTransport();
                    
                }));
               
                return;
            }

            //fromDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            book_stat_combo.SelectedIndex = 0;
            isPaidCombo.SelectedIndex = 0;
            ascCheckBox.IsChecked = true;
        

            getTransportTasks();
            setProgAndFiles();
            setBookingCombo();
            setCombos();
            refreshTransport();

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

        private void prev_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage < pages)
            {
                currentPage++;
                currentPgTb.Text = currentPage.ToString();
                refreshTransport();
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
                refreshTransport();
            }
            (sender as Border).IsEnabled = true;
        }

        private void PerPageTB_OnTextChanged(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                perPage = Convert.ToInt32(perPageTB.Text);
                refreshTransport();
            }
        }

        public void getTransportTasks()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                transTasksListBox.DataContext = CommonMethods.getTasks(
                    " WHERE task_trans=true AND booking_status=0 " + 
                    "AND (task_status=0 OR task_status=1 OR task_status=4) ");

                totTasks.Text = transTasksListBox.Items.Count.ToString();


            }), DispatcherPriority.Background);
        }

        private void setCombos()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                fromLocationCombo.DataContext = CommonMethods
                    .getTransports("","",
                        " SELECT transport_from_location FROM Transport " +
                        "GROUP BY transport_from_location ORDER BY transport_from_location ");
                toLocationCombo.DataContext = CommonMethods
                    .getTransports("","",
                        " SELECT transport_to_location FROM Transport " +
                        "GROUP BY transport_to_location ORDER BY transport_to_location ");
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
            // Dispatcher.BeginInvoke(new Action(() =>
            // {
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
            // }), DispatcherPriority.Background);
        }

        private void addTransportBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addTransportCtr = new TransportationAddCtr(popWin);
            popWin.popupContainer.Children.Add(addTransportCtr);
            refreshTransport();
            popWin.ShowDialog();
            refreshTransport();
            (sender as Border).IsEnabled = true;
        }

        public void refreshTransport()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                if (bookingValue > 0)
                {
                    CommonMethods.pubTable = DBFilter.filterTransport(
                        bookId:bookingValue, isPaid:3);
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

                    CommonMethods.pubTable = DBFilter.filterTransport(MyHelper.fileId, 
                        MyHelper.bookId,
                        fromLocationCombo.Text, toLocationCombo.Text, MyHelper.fdate,
                        MyHelper.tdate,
                        MyHelper.fromDateTime, MyHelper.toDateTime, "",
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

                CommonMethods.usedTable.Columns.Add("room_index", typeof(int));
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
                    }
                    catch { }
                    try
                    {
                        MyHelper.paid += 
                            Convert.ToDouble(row["transport_paid_price"]);
                    }
                    catch { }

                    if (fromIndex < toIndex && fromIndex == counter)
                    {
                        CommonMethods.usedTable.ImportRow(row);
                        CommonMethods.usedTable.Rows[(perPage - (toIndex - fromIndex))]["room_index"] = (counter + 1).ToString();
                        fromIndex++;

                    }else
                    {
                        CommonMethods.removedTable.ImportRow(row);
                    }
                    
                    counter++;
                }
                MyHelper.profit = MyHelper.paid - MyHelper.totalCost;
                transportListView.DataContext = CommonMethods.usedTable.DefaultView;
                
                totcost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totPaid.Text = MyHelper.paid.ToString();
                totProfit.Text = MyHelper.profit.ToString();
                if (MyHelper.profit < 0)
                    totProfit.Background = Brushes.Red;
                else
                {
                    totProfit.Background = Brushes.Green;
                }
                totTrans.Text = transportListView.Items.Count.ToString();
            }), DispatcherPriority.Background);
        }

        private void editTransportBtn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addTransportCtr = new TransportationAddCtr(popWin, Convert.ToInt32(row["transport_id"]));
            popWin.popupContainer.Children.Add(addTransportCtr);
            popWin.ShowDialog();
            refreshTransport();
            (sender as Border).IsEnabled = true;
        }
        private void copyTransportBtn_Click(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addTransportCtr = new TransportationAddCtr(popWin, -1,Convert.ToInt32(row["transport_id"]));
            popWin.popupContainer.Children.Add(addTransportCtr);
            popWin.ShowDialog();
            refreshTransport();
            (sender as Border).IsEnabled = true;
        }

        private void deleteTransportBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete_transport"],
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                CommonMethods.updateSafe(Convert.ToDouble(CommonMethods.dataRowView.Row["tot_buy"]),
                    "+");
                // CommonMethods.insertTransacation(
                //     Convert.ToInt32(CommonMethods.dataRowView["transport_booking_id"]),
                //     Convert.ToInt32(CommonMethods.dataRowView["transport_id"]),
                //     2,
                //     Convert.ToDouble(CommonMethods.dataRowView["tot_buy"]),
                //     "",
                //     1
                // );

                CommonMethods.deleteTransaction("transport", 
                    Convert.ToInt32(CommonMethods.dataRowView.Row["transport_id"]), -1);

                CommonMethods.deleteTransport(
                    Convert.ToInt32(CommonMethods.dataRowView["transport_id"]));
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

        //private void TransTasksListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (transTasksListBox.SelectedIndex > -1)
        //    {
        //        try
        //        {
        //            popWin.Close();
        //        }catch{}
        //        popWin = new PopupWindow();
        //        viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(transTasksListBox.SelectedValue), getTransportTasks);
        //        popWin.popupContainer.Children.Add(viewTaskCtr);
        //        popWin.Show();
        //    }
        //}

        private void refreshTransport_Click(object sender, MouseButtonEventArgs e)
        {
            mg.transpCtr = null;
            mg.showPages(4);
        }


        private void IsPaidCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshTransport();
        }


        private PayCtr payCtr;
        private double paidValue;

        private void payMethod(double val=-1)
        {
            
            paidValue = val;
        }
        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            
            paidValue = -1;
            payCtr = new PayCtr(payMethod, 
                CommonMethods.dataRowView["tot_sale"].ToString());
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(payCtr);
            popWin.ShowDialog();
            if (paidValue == -1)
            {
                return;
            }
            
            CommonMethods.insertTransacation(
                Convert.ToInt32(CommonMethods.dataRowView["transport_booking_id"]),
                Convert.ToInt32(CommonMethods.dataRowView["transport_id"]),
                2, 
                paidValue,
                "",
                1
            );

            CommonMethods.updateSafe(
                paidValue, "+");

            CommonMethods.updatePayTransport(
                Convert.ToInt32(CommonMethods.dataRowView["transport_id"])
                , paidValue, true);
            refreshTransport();
        }


        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshTransport();
        }

        private void show_hide_tasks_click(object sender, RoutedEventArgs e)
        {
            if (transTasksListBox.Visibility == Visibility.Visible)
            {
                transTasksListBox.Visibility = Visibility.Collapsed;
                totTasks.Visibility = Visibility.Collapsed;
            }
            else
            {
                transTasksListBox.Visibility = Visibility.Visible;
                totTasks.Visibility = Visibility.Visible;
            }
        }

        private ReportsWindow reportsWindow;

        private void print_transport_md(object sender, MouseButtonEventArgs e)
        {
            if (transportListView.Items.Count == 0) return;
            try
            {
                setTransportPrint();
                reportsWindow =
                    new ReportsWindow("transport", CommonMethods.pubTable);
                reportsWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void setTransportPrint()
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

            CommonMethods.pubTable = DBFilter.filterTransport(MyHelper.fileId, 
                MyHelper.bookId,
                fromLocationCombo.Text, toLocationCombo.Text, MyHelper.fdate,
                MyHelper.tdate,
                MyHelper.fromDateTime, MyHelper.toDateTime, "",
                book_stat_combo.SelectedIndex, isPaidCombo.SelectedIndex,
                ascCheckBox.IsChecked.Value);
        }

        private void TransTasksListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                popWin.Close();
            }catch{}
            popWin = new PopupWindow();
            viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(transTasksListBox.SelectedValue), getTransportTasks);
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
                "FROM Transac WHERE tran_service_type='transport' AND " +
                $"tran_service_id={CommonMethods.dataRowView["transport_id"]} " +
                $"AND tran_dir=1 ").Rows[0]["cost_t"]);

            CommonMethods.deleteTransaction("transport", 
                Convert.ToInt32(CommonMethods.dataRowView["transport_id"]), 1);

            CommonMethods.updateSafe(
                MyHelper.totalCost, "-");

            CommonMethods.updatePayTransport(
                Convert.ToInt32(CommonMethods.dataRowView["transport_id"]), 
                0, true, 0);
            refreshTransport();
        }


       
        
    }
}
