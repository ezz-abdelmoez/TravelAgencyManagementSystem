using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using Travel_Company.pages.booking_page;
using Travel_Company.pages.sub_controller;
using Travel_Company.reports;
using Button = System.Windows.Controls.Button;
using KeyEventArgs = System.Windows.Forms.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for AviationController.xaml
    /// </summary>
    public partial class AviationController : UserControl
    {
        private ManagerPage mg;
        private PopupWindow popWin;
        private AddAviationController addAviationCtr;
        private string query = "";

        int counter = 0, perPage = 30, currentPage=1;
        int pages =0;

        private int bookingValue = -1;


        private ViewTaskCtr viewTaskCtr;

        public AviationController(string query="", int bookValue = -1, ManagerPage mg=null)
        {
            InitializeComponent();
            DataContext = this;
            this.mg = mg;
            this.bookingValue = bookValue;
            this.query = query;

            
            
        }

        private void AviationController_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (bookingValue > 0)
            {
                wrapComboPanel.Visibility = Visibility.Collapsed;
                avTasksListBox.Visibility = Visibility.Collapsed;
                showTasksBtn.Visibility = Visibility.Collapsed;
                resetBorder.Visibility = Visibility.Collapsed;
                PrintBorder.Visibility = Visibility.Collapsed;
                itemPerBorder.Visibility = Visibility.Collapsed;
                totTasks.Visibility = Visibility.Collapsed;   
                aviationListView.SetValue(Grid.ColumnProperty, 0);
                aviationListView.SetValue(Grid.ColumnSpanProperty, 2);

                
                bookCombo.SelectedValue = bookingValue.ToString();
                refreshAviation();
                
                return;
            }

            //fromDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            //
            // Dispatcher.BeginInvoke(new Action(() =>
            // {
            //     
            // }), DispatcherPriority.Background);
            fileCombo.DataContext = CommonMethods.getFiles();
     
            book_stat_combo.SelectedIndex = 0;
            isPaidCombo.SelectedIndex = 0;
            ascCheckBox.IsChecked = true;
            refreshAviation();
            getAviationTasks();
            setBookingCombo();
            setCombos();
            
            // events
            fileCombo.SelectionChanged += progCombo_SelectionChanged;
            book_stat_combo.SelectionChanged += Book_stat_combo_OnSelectionChanged;
            isPaidCombo.SelectionChanged += IsPaidCombo_OnSelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnTextChanged;
            fromLocationCombo.SelectionChanged += fromLocationCombo_SelectionChanged;
            toLocationCombo.SelectionChanged += fromLocationCombo_SelectionChanged;

            // date 
            fromDate.SelectedDateChanged += ToDate_OnSelectedDateChanged;
            toDate.SelectedDateChanged += ToDate_OnSelectedDateChanged;

            // check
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
                refreshAviation();
            }
        }

        private void prev_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage < pages)
            {
                currentPage++;
                currentPgTb.Text = currentPage.ToString();
                refreshAviation();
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
                refreshAviation();
            }
            (sender as Border).IsEnabled = true;
        }

        public void getAviationTasks()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                avTasksListBox.DataContext = CommonMethods.getTasks(
                    " WHERE (task_av=true AND booking_status=0) " + 
                    "AND (task_status=0 OR task_status=1 OR task_status=4) ").DefaultView;

                totTasks.Text = avTasksListBox.Items.Count.ToString();
            }));
        }

        private void progCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshAviation();
        }

        private void BookCombo_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshAviation();
        }

        private void setCombos()
        {
            // Dispatcher.BeginInvoke(new Action(() =>
            // {
                fromLocationCombo.DataContext = CommonMethods
                    .getAviations("",""," SELECT av_from_location FROM Aviation GROUP BY av_from_location ");
                toLocationCombo.DataContext = CommonMethods
                    .getAviations("",""," SELECT av_to_location FROM Aviation GROUP BY av_to_location ");
            // }), DispatcherPriority.Background);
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
                -1, 
                    book_stat_combo.SelectedIndex, 
                    MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime).DefaultView;

                // refreshAviation();
            // }), DispatcherPriority.Background);
        }

        public void refreshAviation()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                if (bookingValue > 0)
                {
                    CommonMethods.pubTable = DBFilter.filterAviation(
                        bookId: bookingValue, isPaid:3);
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


                    CommonMethods.pubTable = DBFilter.filterAviation(
                        MyHelper.fileId, MyHelper.bookId,
                        fromLocationCombo.Text, toLocationCombo.Text,
                        MyHelper.fdate,
                        MyHelper.tdate, MyHelper.fromDateTime,
                        MyHelper.toDateTime, book_stat_combo.SelectedIndex,
                        isPaidCombo.SelectedIndex, ascCheckBox.IsChecked.Value);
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
                        MyHelper.paid += Convert.ToDouble(row["av_paid_price"]);
                    }catch{}

                }


                MyHelper.profit = MyHelper.paid - MyHelper.totalCost;
                aviationListView.DataContext = CommonMethods.usedTable.DefaultView;
                totav.Text = CommonMethods.pubTable.Rows.Count.ToString();

                totCost.Text = MyHelper.totalCost.ToString();
                totSale.Text = MyHelper.totalSale.ToString();
                totPaid.Text = MyHelper.paid.ToString();
                totProfit.Text = MyHelper.profit.ToString();
                if (MyHelper.profit < 0)
                    totProfit.Background = Brushes.Red;
                else
                {
                    totProfit.Background = Brushes.Green;
                }
            }), DispatcherPriority.Background);
        }
        
        private void addAviationBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addAviationCtr = new AddAviationController(popWin);
            popWin.popupContainer.Children.Add(addAviationCtr);
            popWin.ShowDialog();
            setCombos();
            refreshAviation();
            (sender as Border).IsEnabled = true;
        }

        private void editAviationBtn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addAviationCtr = new AddAviationController(popWin, (int)row["av_id"]);
            popWin.popupContainer.Children.Add(addAviationCtr);
            popWin.ShowDialog();
            setCombos();
            refreshAviation();
            (sender as Border).IsEnabled = true;
        }

        private void deleteAviationBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Aviation", 
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                CommonMethods.updateSafe(
                    Convert.ToDouble(CommonMethods.dataRowView.Row["tot_buy"]),
                    "+");

                CommonMethods.deleteTransaction("av", 
                    Convert.ToInt32(CommonMethods.dataRowView.Row["av_id"]), -1);

                CommonMethods.deleteAviation(
                    Convert.ToInt32(CommonMethods.dataRowView.Row["av_id"])
                    );
                refreshAviation();
            }
        }

        private void fromLocationCombo_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            refreshAviation();
        }

        //private void AvTasksListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (avTasksListBox.SelectedIndex != -1)
        //    {
        //        try
        //        {
        //            popWin.Close();
        //        }catch{}
        //        popWin = new PopupWindow();
        //        viewTaskCtr = new ViewTaskCtr((int)avTasksListBox.SelectedValue, getAviationTasks);
        //        popWin.popupContainer.Children.Add(viewTaskCtr);
        //        popWin.Show();
        //        //try
        //        //{
        //        //    task_details_grid.Children.RemoveAt(0);
        //        //}
        //        //catch (Exception){}

        //        //task_details_grid.Children.Add(viewTaskCtr);
        //    }
        //}

        private void ToDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshAviation();
        }
        

        private void refreshAviation_Click(object sender, MouseButtonEventArgs e)
        {
            mg.aviationCtr = null;
            mg.showPages(3);
        }

        private void copyAviationBtn_click(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addAviationCtr = new AddAviationController(popWin, -1, (int)row["av_id"]);
            popWin.popupContainer.Children.Add(addAviationCtr);
            popWin.ShowDialog();
            setCombos();
            refreshAviation();
            (sender as Border).IsEnabled = true;
        }

        private void Book_stat_combo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshAviation();
        }

        private void IsPaidCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshAviation();
        }


        // private PayCtr payCtr;
        // private double paidValue;

        private void payAviationMethod(double val=-1)
        {
            //MessageBox.Show(val.ToString());
            FinishQueries.paidValue = val;
        }
        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            FinishQueries.paidValue = -1;
            FinishQueries.payCtr = new PayCtr(payAviationMethod, 
                CommonMethods.dataRowView["tot_sale"].ToString());
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(FinishQueries.payCtr);
            popWin.ShowDialog();
            if (FinishQueries.paidValue == -1)
            {
                return;
            }
            
            
            CommonMethods.insertTransacation(
                Convert.ToInt32(CommonMethods.dataRowView["av_booking_id"]), 
                Convert.ToInt32(CommonMethods.dataRowView["av_id"]),
                1,
                FinishQueries.paidValue,
                "",
                1
                );

            //CommonMethods.dataRowView["tot_sale"]
            CommonMethods.updateSafe(
                FinishQueries.paidValue, "+");

            CommonMethods.updatePayAviation(
                Convert.ToInt32(CommonMethods.dataRowView["av_id"]), paidVal:FinishQueries.paidValue);
            refreshAviation();
        }

        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshAviation();
        }

        private void show_hide_tasks_click(object sender, RoutedEventArgs e)
        {
            if (avTasksListBox.Visibility == Visibility.Visible)
            {
                avTasksListBox.Visibility = Visibility.Collapsed;
                totTasks.Visibility = Visibility.Collapsed;
            }
            else
            {
                avTasksListBox.Visibility = Visibility.Visible;
                totTasks.Visibility = Visibility.Visible;
            }
        }

        private ReportsWindow reportsWindow;

        private void print_av_md(object sender, MouseButtonEventArgs e)
        {
            if (aviationListView.Items.Count == 0) return;

            try
            {
                printAvReport();
                reportsWindow = new ReportsWindow("av", CommonMethods.pubTable);
                reportsWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void printAvReport()
        {
            if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
      
            else MyHelper.progId = -1;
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


            CommonMethods.pubTable = DBFilter.filterAviation(
                MyHelper.fileId, MyHelper.bookId,
                fromLocationCombo.Text, toLocationCombo.Text,
                MyHelper.fdate,
                MyHelper.tdate, MyHelper.fromDateTime,
                MyHelper.toDateTime, book_stat_combo.SelectedIndex,
                isPaidCombo.SelectedIndex, ascCheckBox.IsChecked.Value);
        }

        private void AvTasksListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                popWin.Close();
            }catch{}
            popWin = new PopupWindow();
            viewTaskCtr = new ViewTaskCtr((int)avTasksListBox.SelectedValue, getAviationTasks);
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
                "FROM Transac WHERE tran_service_type='av' AND " +
                $"tran_service_id={CommonMethods.dataRowView["av_id"]} AND tran_dir=1 ").Rows[0]["cost_t"]);

            CommonMethods.deleteTransaction("av", 
                Convert.ToInt32(CommonMethods.dataRowView["av_id"]), 1);

            CommonMethods.updateSafe(
                MyHelper.totalCost, "-");

            CommonMethods.updatePayAviation(
                Convert.ToInt32(CommonMethods.dataRowView["av_id"]), 
                0, true, 0);
            refreshAviation();
        }

     
    }
}
