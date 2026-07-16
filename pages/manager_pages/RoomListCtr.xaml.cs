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
using System.Windows.Threading;
using MVVMListViewPagination.ViewModels;
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using Travel_Company.pages.accountings;
using Travel_Company.pages.controller;
using Travel_Company.pages.sub_controller;
using Travel_Company.reports;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for RoomListCtr.xaml
    /// </summary>
    public partial class RoomListCtr : UserControl
    {
        private ManagerPage mg;
        private PopupWindow popWin;
        private RoomListAddCtr roomListAddCtr;
        private ViewTaskCtr viewTaskCtr;

        int counter = 0, perPage = 30, currentPage=1;
        int pages =0;

        private int bookingValue = -1;

        private bool flag = false;

        public RoomListCtr(int bookValue=-1, ManagerPage mg=null)
        {
            InitializeComponent();

            

            this.mg = mg;
            this.bookingValue = bookValue;

        }

        private void RoomListCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (bookingValue > 0)
            {
                wrapFilterPanel.Visibility = Visibility.Collapsed;
                roomListTasksListBox.Visibility = Visibility.Collapsed;
                resetBorder.Visibility = Visibility.Collapsed;
                showTasksBtn.Visibility = Visibility.Collapsed;
                printBorder.Visibility = Visibility.Collapsed;
                totTasks.Visibility = Visibility.Collapsed;
                roomListView.SetValue(Grid.ColumnProperty, 0);
                roomListView.SetValue(Grid.ColumnSpanProperty, 2);

                bookCombo.SelectedValue = bookingValue.ToString();
                    
                refreshRooms();
               
                return;
            }

            book_stat_combo.SelectedIndex = 0;
            isPaidCombo.SelectedIndex = 0;
            ascCheckBox.IsChecked = true;

            refreshRooms();

            getRoomListTasks();
            setProgAndFiles();
            setBookingCombo();

          

            // events
            fileCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            book_stat_combo.SelectionChanged += ProgCombo_OnSelectionChanged;
            isPaidCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            pax_nameCombo.SelectionChanged += BookCombo_OnSelectionChanged;

            // date change
            fromDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;
            toDate.SelectedDateChanged += FromDate_OnSelectedDateChanged;

            // asc check box
            ascCheckBox.Checked += ToggleButton_OnChecked;
            ascCheckBox.Unchecked += ToggleButton_OnChecked;

            perPageTB.Text = perPage.ToString();
            perPageTB.KeyDown += PerPageTB_OnTextChanged;

            currentPgTb.Text = currentPage.ToString();
        }

        private void PerPageTB_OnTextChanged(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                perPage = Convert.ToInt32(perPageTB.Text);
                refreshRooms();
            }
        }

        private void prev_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage < pages)
            {
                currentPage++;
                currentPgTb.Text = currentPage.ToString();
                refreshRooms();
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
                refreshRooms();
            }
            (sender as Border).IsEnabled = true;
        }

        public void getRoomListTasks()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                roomListTasksListBox.DataContext = CommonMethods.getTasks(
                    " WHERE task_roomlist=true AND booking_status=0 " + 
                    "AND (task_status=0 OR task_status=1 OR task_status=4) ");

                totTasks.Text = roomListTasksListBox.Items.Count.ToString();

        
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

                pax_nameCombo.DataContext = CommonMethods.getHotelCruise(
                    query: " SELECT room_pass_name FROM RoomList GROUP BY room_pass_name ORDER BY" +
                           " room_pass_name ");

                }), DispatcherPriority.Background);
        }

        public void refreshRooms()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (flag)
                {
                    return;
                }

                flag = true;

                CommonMethods.pubTable = new DataTable();
                if (bookingValue > 0)
                {
                    CommonMethods.pubTable = DBFilter.filterRoomList(
                        bookId:bookingValue, isPaid:3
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

                    CommonMethods.pubTable = DBFilter.filterRoomList(MyHelper.fileId, 
                        MyHelper.bookId,
                        MyHelper.fdate,
                        MyHelper.tdate,
                        MyHelper.fromDateTime, MyHelper.toDateTime, book_stat_combo.SelectedIndex,
                        pax_nameCombo.Text, isPaidCombo.SelectedIndex,
                        ascCheckBox.IsChecked.Value
                    );
                }

                

                MyHelper.totalCost = 0;
                MyHelper.totalSale = 0;
                MyHelper.paid = 0;

              


            

                

                totTrans.Text = CommonMethods.pubTable.Rows.Count.ToString();
                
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
                
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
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
                        MyHelper.paid += Convert.ToDouble(row["room_paid_price"]);
                    }
                    catch { }
                }

               
                MyHelper.profit = MyHelper.paid - MyHelper.totalCost;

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
                
                

                roomListView.DataContext = CommonMethods.usedTable;
                // this.DataContext = new MainViewModel("room", CommonMethods.pubTable);

                flag = false;   
            }), DispatcherPriority.Background);
        }


        private void addRoomBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            roomListAddCtr = new RoomListAddCtr(popWin);
            popWin.popupContainer.Children.Add(roomListAddCtr);
            popWin.ShowDialog();
            refreshRooms();
            (sender as Border).IsEnabled = true;
        }

        private void editRoomBtn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            roomListAddCtr = new RoomListAddCtr(popWin, Convert.ToInt32(row["room_id"]));
            popWin.popupContainer.Children.Add(roomListAddCtr);
            popWin.ShowDialog();
            refreshRooms();
            (sender as Border).IsEnabled = true;
        }

        private void deleteRoomBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete_roomlist"],
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
                CommonMethods.updateSafe(Convert.ToDouble(CommonMethods.dataRowView.Row["tot_buy"]),
                    "+");
                // CommonMethods.insertTransacation(
                //     Convert.ToInt32(CommonMethods.dataRowView["room_booking_id"]),
                //     Convert.ToInt32(CommonMethods.dataRowView["room_id"]),
                //     5,
                //     Convert.ToDouble(CommonMethods.dataRowView["tot_buy"]),
                //     "",
                //     1
                // );

                CommonMethods.deleteTransaction("room", 
                    Convert.ToInt32(CommonMethods.dataRowView.Row["room_id"]));

                CommonMethods.deleteRoomList(
                    Convert.ToInt32(CommonMethods.dataRowView["room_id"]));
                refreshRooms();
            }
        }


        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
            setBookingCombo();
            refreshRooms();
        }

        
        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshRooms();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshRooms();
        }

        //private void RoomTasksListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (roomListTasksListBox.SelectedIndex > -1)
        //    {
                
        //        try
        //        {
        //            popWin.Close();
        //        }catch{}
        //        popWin = new PopupWindow();
        //        viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(roomListTasksListBox.SelectedValue), 
        //            getRoomListTasks);                
        //        popWin.popupContainer.Children.Add(viewTaskCtr);
        //        popWin.Show();
        //    }
        //}

        private void refreshRoomList_Click(object sender, MouseButtonEventArgs e)
        {
            mg.roomListCtr = null;
            mg.showPages(7);
        }

        private void copyRoomBtn_Click(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            roomListAddCtr = new RoomListAddCtr(popWin, -1, Convert.ToInt32(row["room_id"]));
            popWin.popupContainer.Children.Add(roomListAddCtr);
            popWin.ShowDialog();
            refreshRooms();
            (sender as Border).IsEnabled = true;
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
                Convert.ToInt32(CommonMethods.dataRowView["room_booking_id"]),
                Convert.ToInt32(CommonMethods.dataRowView["room_id"]),
                5,
                paidValue,
                "",
                1
            );

            CommonMethods.updateSafe(
                paidValue, "+");

            CommonMethods.updatePayRoom(
                Convert.ToInt32(CommonMethods.dataRowView["room_id"])
                , paidValue, true);
            refreshRooms();
        }


        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshRooms();
        }

        private void show_hide_tasks_click(object sender, RoutedEventArgs e)
        {
            if (roomListTasksListBox.Visibility == Visibility.Visible)
            {
                roomListTasksListBox.Visibility = Visibility.Collapsed;
                totTasks.Visibility = Visibility.Collapsed;
            }
            else
            {
                roomListTasksListBox.Visibility = Visibility.Visible;
                totTasks.Visibility = Visibility.Visible;
            }
        }


        private void RoomListTasksListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                popWin.Close();
            }catch{}
            popWin = new PopupWindow();
            viewTaskCtr = new ViewTaskCtr(Convert.ToInt32(roomListTasksListBox.SelectedValue), 
                getRoomListTasks);                
            popWin.popupContainer.Children.Add(viewTaskCtr);
            popWin.Show();
        }


        private ReportsWindow reportsWindow;
        private void PrintBorder_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (roomListView.Items.Count == 0) return;
            try
            {
                setPrintReportTable();
                reportsWindow = new ReportsWindow("roomlist", CommonMethods.pubTable);
                reportsWindow.Show();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void setPrintReportTable()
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

            CommonMethods.pubTable = DBFilter.filterRoomList(MyHelper.fileId, 
                MyHelper.bookId,
                MyHelper.fdate,
                MyHelper.tdate,
                MyHelper.fromDateTime, MyHelper.toDateTime, book_stat_combo.SelectedIndex,
                pax_nameCombo.Text, isPaidCombo.SelectedIndex,
                ascCheckBox.IsChecked.Value
            );
        }

        private void return_btn_click(object sender, RoutedEventArgs e)
        {
            if (!CommonMethods.beSure(LocalizedLangs.Instance["return"],
                    LocalizedLangs.Instance["are_you_sure"]))
                return;

            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;

            MyHelper.totalCost = Convert.ToDouble(DB.getData(
                "SELECT tran_amount AS cost_t " +
                "FROM Transac WHERE tran_service_type='room' AND " +
                $"tran_service_id={CommonMethods.dataRowView["room_id"]} " +
                $"AND tran_dir=1 ").Rows[0]["cost_t"]);

            CommonMethods.deleteTransaction("room", 
                Convert.ToInt32(CommonMethods.dataRowView["room_id"]), 1);

            CommonMethods.updateSafe(
                MyHelper.totalCost, "-");

            CommonMethods.updatePayRoom(
                Convert.ToInt32(CommonMethods.dataRowView["room_id"]), 
                0, true, 0);
            refreshRooms();
        }


      
    }
}
