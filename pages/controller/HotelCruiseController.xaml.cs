using System;

using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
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
    /// Interaction logic for HotelCruiseController.xaml
    /// </summary>
    public partial class HotelCruiseController : UserControl
    {
        private ManagerPage mg;
        private PopupWindow popWin;
        private HotelCruiseAddCtr hotelCruiseCtr;
        private ViewTaskCtr viewTaskCtr;

        private int bookingValue = -1;

        int counter = 0, perPage = 30, currentPage=1;
        int pages =0;



        public HotelCruiseController(int bookValue = -1, ManagerPage mg=null)
        {
            InitializeComponent();
            this.mg = mg;
            this.bookingValue = bookValue;

            
        }

        private void HotelCruiseController_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (bookingValue > 0)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    wrapComboPanel.Visibility = Visibility.Collapsed;
                    hotelTaskListBox.Visibility = Visibility.Collapsed;
                    showTasksBtn.Visibility = Visibility.Collapsed;
                    totTasks.Visibility = Visibility.Collapsed;
                    resetBorder.Visibility = Visibility.Collapsed;
                    itemPerBorder.Visibility = Visibility.Collapsed;
                    PrintBorder.Visibility = Visibility.Collapsed;
                    hotelCruiseListView.SetValue(Grid.ColumnProperty, 0);
                    hotelCruiseListView.SetValue(Grid.ColumnSpanProperty, 2);

                    bookCombo.SelectedValue = bookingValue.ToString();
                    
                    refreshHotels();
                    
                }));
               
                return;
            }

           
            book_stat_combo.SelectedIndex = 0;
            isPaidCombo.SelectedIndex = 0;
            ascCheckBox.IsChecked = true;

            
           
            getHotelTasks();
            setProgAndFiles();
            setBookingCombo();

            refreshHotels();
            
            // events
            fileCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            book_stat_combo.SelectionChanged += ProgCombo_OnSelectionChanged;
            isPaidCombo.SelectionChanged += IsPaidCombo_OnSelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            hostCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            // date event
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
                refreshHotels();
            }
        }

        private void prev_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage < pages)
            {
                currentPage++;
                currentPgTb.Text = currentPage.ToString();
                refreshHotels();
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
                refreshHotels();
            }
            (sender as Border).IsEnabled = true;
        }
        private void addHotelCruiseBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            hotelCruiseCtr = new HotelCruiseAddCtr(popWin);
            popWin.popupContainer.Children.Add(hotelCruiseCtr);
            popWin.ShowDialog();
            refreshHotels();
            (sender as Border).IsEnabled = true;
        }


        private void editHotelCruiseBtn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            hotelCruiseCtr = new HotelCruiseAddCtr(popWin, Convert.ToInt32(row["hotel_id"]));
            popWin.popupContainer.Children.Add(hotelCruiseCtr);
            popWin.ShowDialog();
            refreshHotels();
            (sender as Border).IsEnabled = true;
        }

        public void getHotelTasks()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                hotelTaskListBox.DataContext = CommonMethods.getTasks(
                    " WHERE task_hotel=true AND booking_status=0 " + 
                    "AND (task_status=0 OR task_status=1 OR task_status=4) ");

                totTasks.Text = hotelTaskListBox.Items.Count.ToString();

       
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
                if (fileCombo.SelectedIndex > -1)
                {
                    MyHelper.fileId = (int)fileCombo.SelectedValue;
                }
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

                hostCombo.DataContext = CommonMethods.getHotelCruise(
                    query:" SELECT hotel_host_name " +
                          "FROM HotelCrusis GROUP BY hotel_host_name " +
                          "ORDER BY hotel_host_name ");
            // }), DispatcherPriority.Background);
        }


        public void refreshHotels()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                if (bookingValue > -1)
                {
                    CommonMethods.pubTable = DBFilter.filterHotels(
                        bookId: bookingValue,
                        isPaid:3
                    );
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


                    CommonMethods.pubTable = DBFilter.filterHotels(MyHelper.fileId, 
                    MyHelper.bookId,
                    MyHelper.fdate, MyHelper.tdate,
                    MyHelper.fromDateTime, MyHelper.toDateTime,
                    book_stat_combo.SelectedIndex,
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
                        MyHelper.paid += Convert.ToDouble(row["hotel_paid_price"]);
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

                hotelCruiseListView.DataContext = CommonMethods.usedTable.DefaultView;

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
                totTrans.Text = CommonMethods.pubTable.Rows.Count.ToString();
            }), DispatcherPriority.Background);
        }


        private void deleteHotelCruiseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete_hotel"],
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                CommonMethods.updateSafe(Convert.ToDouble(CommonMethods.dataRowView.Row["tot_buy"]),
                    "+");
                // CommonMethods.insertTransacation(
                //     Convert.ToInt32(CommonMethods.dataRowView["hotel_booking_id"]),
                //     Convert.ToInt32(CommonMethods.dataRowView["hotel_id"]),
                //     4,
                //     Convert.ToDouble(CommonMethods.dataRowView["tot_buy"]),
                //     "",
                //     1
                // );
                CommonMethods.deleteTransaction("hotel", 
                    Convert.ToInt32(CommonMethods.dataRowView.Row["hotel_id"]));
                CommonMethods.deleteHotelCruise(
                    Convert.ToInt32(CommonMethods.dataRowView.Row["hotel_id"]));
                refreshHotels();
            }
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshHotels();
        }

        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshHotels();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshHotels();
        }

        //private void HotelTasksListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (hotelTaskListBox.SelectedIndex > -1)
        //    {
        //        try
        //        {
        //            popWin.Close();
        //        }catch{}
        //        popWin = new PopupWindow();
        //        viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(hotelTaskListBox.SelectedValue), getHotelTasks);
        //        popWin.popupContainer.Children.Add(viewTaskCtr);
        //        popWin.Show();
        //    }
        //}

        private void refreshHotels_Click(object sender, MouseButtonEventArgs e)
        {
            mg.hotelCruiseCtr = null;
            mg.showPages(6);
        }

        private void copyHotelCruiseBtn_Click(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            hotelCruiseCtr = new HotelCruiseAddCtr(popWin, -1,Convert.ToInt32(row["hotel_id"]));
            popWin.popupContainer.Children.Add(hotelCruiseCtr);
            popWin.ShowDialog();
            refreshHotels();
            (sender as Border).IsEnabled = true;
        }

        private void IsPaidCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshHotels();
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
                Convert.ToInt32(CommonMethods.dataRowView["hotel_booking_id"]),
                Convert.ToInt32(CommonMethods.dataRowView["hotel_id"]),
                4,
                paidValue,
                "",
                1
            );

            CommonMethods.updateSafe(
                paidValue, "+");

            CommonMethods.updatePayHotel(
                Convert.ToInt32(CommonMethods.dataRowView["hotel_id"]), 
                paidValue, true);
            refreshHotels();
        }

        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshHotels();
        }

        private void show_hide_tasks_click(object sender, RoutedEventArgs e)
        {
            if (hotelTaskListBox.Visibility == Visibility.Visible)
            {
                hotelTaskListBox.Visibility = Visibility.Collapsed;
                totTasks.Visibility = Visibility.Collapsed;
            }
            else
            {
                hotelTaskListBox.Visibility = Visibility.Visible;
                totTasks.Visibility = Visibility.Visible;
            }
        }

        private ReportsWindow reportsWindow;
        private void print_service_md(object sender, MouseButtonEventArgs e)
        {
            if (hotelCruiseListView.Items.Count == 0) return;
            try
            {
                setHotelTable();
                reportsWindow = new ReportsWindow("hotel", CommonMethods.pubTable);
                reportsWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void setHotelTable()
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


            CommonMethods.pubTable = DBFilter.filterHotels(MyHelper.fileId, 
                MyHelper.bookId,
                MyHelper.fdate, MyHelper.tdate,
                MyHelper.fromDateTime, MyHelper.toDateTime,
                book_stat_combo.SelectedIndex,
                isPaidCombo.SelectedIndex, ascCheckBox.IsChecked.Value);
        }

        private void HotelTaskListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                popWin.Close();
            }catch{}
            popWin = new PopupWindow();
            viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(hotelTaskListBox.SelectedValue), getHotelTasks);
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
                "FROM Transac WHERE tran_service_type='hotel' AND " +
                $"tran_service_id={CommonMethods.dataRowView["hotel_id"]} AND tran_dir=1 ").Rows[0]["cost_t"]);

            CommonMethods.deleteTransaction("hotel", 
                Convert.ToInt32(CommonMethods.dataRowView["hotel_id"]), 1);

            CommonMethods.updateSafe(
                MyHelper.totalCost, "-");

            CommonMethods.updatePayHotel(
                Convert.ToInt32(CommonMethods.dataRowView["hotel_id"]), 
                0, true, 0);
            refreshHotels();
        }

        
    }
}
