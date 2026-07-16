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
using Travel_Company.pages.controller;
using Travel_Company.pages.prog;
using Travel_Company.pages.sub_controller;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for TrProgCtr.xaml
    /// </summary>
    public partial class TrProgCtr : UserControl
    {
        private PopupWindow popWin;
        private ProgCtr progCtr;

        private ViewTaskCtr viewTaskCtr;

        private AddTrProgCtr addTrProgCtr;

        private int bookingValue = -1;
        private int id;

        int counter = 0, perPage = 30, currentPage=1;
        int pages =0;

        public TrProgCtr(int bookValue = -1, ProgCtr progCtr=null)
        {
            InitializeComponent();

            this.bookingValue = bookValue;
            this.progCtr = progCtr;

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
                refreshProgs();
                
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
            refreshProgs();
            getProgTasks();
            setBookingCombo();
            setProgramsCombo();

        }

        private void TrProgCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            
            // events
            fileCombo.SelectionChanged += progCombo_SelectionChanged;
            isPaidCombo.SelectionChanged += progCombo_SelectionChanged;
            book_stat_combo.SelectionChanged += progCombo_SelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnTextChanged;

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
                refreshProgs();
            }
        }

        private void prev_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage < pages)
            {
                currentPage++;
                currentPgTb.Text = currentPage.ToString();
                refreshProgs();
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
                refreshProgs();
            }
            (sender as Border).IsEnabled = true;
        }


        private void setProgramsCombo()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;
                 
                if (bookCombo.SelectedIndex > -1) MyHelper.bookId = (int)bookCombo.SelectedValue;
                else MyHelper.bookId = -1;

                progCombo.DataContext = 
                    DBFilter.filterProgrames(MyHelper.fileId, -1, MyHelper.bookId);
            }), DispatcherPriority.Background);
           
        }


        #region Events
        private void progCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshProgs();
        }

        private void BookCombo_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            setProgramsCombo();
            refreshProgs();
        }

        private void ToDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshProgs();
        }

        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshProgs();
        }


        private void payMethod(double val=-1)
        {
            //MessageBox.Show(val.ToString());
            FinishQueries.paidValue = val;
        }

        private void pay_btn_click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            FinishQueries.paidValue = -1;
            FinishQueries.payCtr = new PayCtr(payMethod, 
                CommonMethods.dataRowView["tot_sale"].ToString());
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(FinishQueries.payCtr);
            popWin.ShowDialog();
            if (FinishQueries.paidValue == -1)
            {
                return;
            }
            
            
            CommonMethods.insertTransacation(
                Convert.ToInt32(CommonMethods.dataRowView["booking_id"]), 
                Convert.ToInt32(CommonMethods.dataRowView["tp_id"]),
                0,
                FinishQueries.paidValue,
                "",
                1
            );

            CommonMethods.updateSafe(
                FinishQueries.paidValue, "+");

            CommonMethods.updatePayAviation(
                Convert.ToInt32(CommonMethods.dataRowView["tp_id"]), 
                paidVal:FinishQueries.paidValue);
            refreshProgs();
        }

        private void return_btn_click(object sender, RoutedEventArgs e)
        {
            if (!CommonMethods.beSure(LocalizedLangs.Instance["return"],
                    LocalizedLangs.Instance["are_you_sure"]))
                return;

            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;

            MyHelper.totalCost = Convert.ToDouble(DB.getData(
                "SELECT tran_amount AS cost_t " +
                "FROM Transac WHERE tran_service_type='prog' AND " +
                $"tran_service_id={CommonMethods.dataRowView["tp_id"]} AND tran_dir=1 ").Rows[0]["cost_t"]);

            CommonMethods.deleteTransaction("prog", 
                Convert.ToInt32(CommonMethods.dataRowView["tp_id"]), 1);

            CommonMethods.updateSafe(
                MyHelper.totalCost, "-");

            CommonMethods.updatePayAviation(
                Convert.ToInt32(CommonMethods.dataRowView["tp_id"]), 
                0, true, 0);
            refreshProgs();
        }

        private void print__md(object sender, MouseButtonEventArgs e)
        {
            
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

        private void AvTasksListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                popWin.Close();
            }
            catch { }
            popWin = new PopupWindow();
            viewTaskCtr = new ViewTaskCtr((int)avTasksListBox.SelectedValue, getProgTasks);
            popWin.popupContainer.Children.Add(viewTaskCtr);
            popWin.Show();
        }

        private void refreshProgs_Click(object sender, MouseButtonEventArgs e)
        {
            progCtr.trProgCtr = null;
            progCtr.showPage(0);
        }

        private void addProgBtn_Click(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addTrProgCtr = new AddTrProgCtr();
            popWin.popupContainer.Children.Add(addTrProgCtr);
            popWin.ShowDialog();
            refreshProgs();
            (sender as Border).IsEnabled = true;
        }

        private void editProgBtn_Click(object sender, MouseButtonEventArgs e)
        {
            id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["tp_id"]);
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addTrProgCtr = new AddTrProgCtr(id);
            popWin.popupContainer.Children.Add(addTrProgCtr);
            popWin.ShowDialog();
            refreshProgs();
            (sender as Border).IsEnabled = true;
        }

        private void deleteProgBtn_Click(object sender, MouseButtonEventArgs e)
        {
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete"],
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["tp_id"]);
                CommonMethods.deleteProgs(id);
                refreshProgs();
            }
        }

        private void copyProgBtn_click(object sender, MouseButtonEventArgs e)
        {
            id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["tp_id"]);
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addTrProgCtr = new AddTrProgCtr(-1, id);
            popWin.popupContainer.Children.Add(addTrProgCtr);
            popWin.ShowDialog();
            refreshProgs();
            (sender as Border).IsEnabled = true;
        } 
        #endregion



        #region methods

        public void getProgTasks()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                avTasksListBox.DataContext = CommonMethods.getTasks(
                    " WHERE (task_prog=true AND booking_status=0) " +
                    "AND (task_status=0 OR task_status=1 OR task_status=4) ").DefaultView;

                totTasks.Text = avTasksListBox.Items.Count.ToString();
            }));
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
                    -1, 
                    book_stat_combo.SelectedIndex, 
                    MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime).DefaultView;

            }), DispatcherPriority.Background);
        }

         public void refreshProgs()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                if (bookingValue > 0)
                {
                    CommonMethods.pubTable = DBFilter.filterProgs(
                        bookId: bookingValue);
                }
                else
                {

                    if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                    else MyHelper.fileId = -1;
                 
                    if (bookCombo.SelectedIndex > -1) MyHelper.bookId = (int)bookCombo.SelectedValue;
                    else MyHelper.bookId = -1;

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


                    CommonMethods.pubTable = DBFilter.filterProgs(
                        MyHelper.fileId, MyHelper.bookId, MyHelper.progId,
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
                        MyHelper.paid += Convert.ToDouble(row["tp_paid_price"]);
                    }catch{}

                }

                aviationListView.DataContext = CommonMethods.usedTable.DefaultView;

                MyHelper.profit = MyHelper.paid - MyHelper.totalCost;
     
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

        #endregion


       
    }
}
