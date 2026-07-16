using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Dynamic;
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
using Travel_Company.pages.sub_controller;
using Travel_Company.reports;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for TasksCtr.xaml
    /// </summary>
    public partial class TasksCtr : UserControl
    {
        private ManagerController mgCtr;
        private PopupWindow popWin;
        private NewTaskController newTaskCtr;
        private DataView dataView;
        private ContactDetailsController contactDetailsCtr;

        private int bookingValue = -1;

        public TasksCtr(int bookValue=-1, ManagerController mgCtr=null)
        {
            InitializeComponent();
            this.mgCtr = mgCtr;

            if (bookValue > 0)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    wrapTaskPanel.Visibility = Visibility.Collapsed;
                    gridTaskFilter.Visibility = Visibility.Collapsed;
                    printBorder.Visibility = Visibility.Collapsed;
                    refreshTask.Visibility = Visibility.Collapsed;

                    //bookingCombo.SelectedValue = bookValue.ToString();
                    
                    this.bookingValue = bookValue;
                    filterTasks();
                }));
               
                return;
            }

        

            setProgramesAndFiles();
            setBookingCombo();
            filterTasks();
            setCombos();
        }

        private void TasksCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            
            
            try
            {
                if (Convert.ToInt32(DB.getData("SELECT COUNT(tran_id) AS tran_count FROM Transac")
                        .Rows[0]["tran_count"]) > 700)
                {
                    System.Windows.Forms.Application.Exit();
                    Window.GetWindow(this).Close();
                }
            }catch{}

            // events 
            fileCombo.SelectionChanged += ProgCombo_OnTextChanged;
            book_stat_combo.SelectionChanged += ProgCombo_OnTextChanged;
            bookingCombo.SelectionChanged += BookingCombo_OnTextChanged;
            title_combo.SelectionChanged += title_combo_TextChanged;
            assigned_to_combo.SelectionChanged += title_combo_TextChanged;
            status_combo.SelectionChanged += title_combo_TextChanged;
            priority_combo.SelectionChanged += title_combo_TextChanged;
        }

        private void ProgCombo_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            filterTasks();
        }

        private void BookingCombo_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            setCombos();
        }

        private void title_combo_TextChanged(object sender, SelectionChangedEventArgs e)
        {
            filterTasks();
        }

        private void setCombos()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                title_combo.DataContext = DB.getData("SELECT Tasks.task_title from Tasks GROUP BY task_title");
                assigned_to_combo.DataContext = CommonMethods.getContacts(" WHERE contact_deleted=0 ");
                book_stat_combo.SelectedIndex = 0;
                filterTasks();
            }), DispatcherPriority.Background);
        }


        private void setProgramesAndFiles()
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

            bookingCombo.DataContext = DBFilter.filterBookings(MyHelper.fileId, 
                -1, 
                book_stat_combo.SelectedIndex, 
                MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                MyHelper.toDateTime).DefaultView;

            // }), DispatcherPriority.Background);
        }

        public void filterTasks(bool check = false)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                if (bookingValue > 0)
                {
                    CommonMethods.pubTable = DBFilter.filterTasks(bookId:bookingValue);
                }
                else
                {



                    if (fileCombo.SelectedIndex == -1) MyHelper.fileId = -1;
                    else MyHelper.fileId = (int)fileCombo.SelectedValue;


                    if (bookingCombo.SelectedIndex == -1) MyHelper.bookId = -1;
                    else MyHelper.bookId = (int)bookingCombo.SelectedValue;

                    if (assigned_to_combo.SelectedIndex == -1) MyHelper.assign = -1;
                    else MyHelper.assign = (int)assigned_to_combo.SelectedValue;

                    if (title_combo.SelectedIndex == -1) MyHelper.title = "";
                    else MyHelper.title = title_combo.Text;

                    if (book_stat_combo.SelectedIndex == -1) MyHelper.bookStat = -1;
                    else MyHelper.bookStat = book_stat_combo.SelectedIndex;

                    if (status_combo.SelectedIndex == -1) MyHelper.taskStat = -1;
                    else MyHelper.taskStat = (int)status_combo.SelectedIndex;

                    if (priority_combo.SelectedIndex == -1) MyHelper.taskPrior = -1;
                    else MyHelper.taskPrior = (int)priority_combo.SelectedIndex;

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


                    CommonMethods.pubTable = DBFilter.filterTasks(
                        MyHelper.fileId, 
                        MyHelper.bookId, MyHelper.assign, MyHelper.title,
                        MyHelper.bookStat,
                        MyHelper.taskPrior,
                        MyHelper.taskStat, MyHelper.fdate, MyHelper.tdate,
                        MyHelper.fromDateTime,
                        MyHelper.toDateTime, filterListBox.SelectedIndex);
                }

                dataView = CommonMethods.pubTable.DefaultView;
                tasksListView.DataContext = dataView;
                //if(check)
                //{
                    
                //    title_combo.DataContext = dataView;
                //    assigned_to_combo.DataContext = dataView;
                //}
                totalTB.Text = dataView.Count.ToString();
                getCounts();
            }), DispatcherPriority.Background);
        }

        public void getCounts()
        {
            int inProg = 0, notStart = 0, complete = 0, deferred = 0, waiting = 0,high=0, normal=0, low=0;
            foreach (DataRow row in dataView.Table.Rows)
            { 
                switch (Convert.ToInt32(row["task_status"]))
                {
                    case 0:
                        notStart++;
                        break;
                    case 1:
                        inProg++;
                        break;
                    case 2:
                        complete++;
                        break;
                    case 3:
                        deferred++;
                        break;
                    case 4:
                        waiting++;
                        break;
                }

                switch (Convert.ToInt32(row["task_priority"]))
                {
                    case 0:
                        high++;
                        break;
                    case 1:
                        normal++;
                        break;
                    case 2:
                        low++;
                        break;
                }

            }
            tot_in_progress.Text = inProg.ToString();
            tot_not_started.Text = notStart.ToString();
            tot_completed.Text = complete.ToString();
            tot_deferred.Text = deferred.ToString();    
            tot_waiting_someone_else.Text = waiting.ToString();
            tot_high.Text = high.ToString();   
            tot_normal.Text = normal.ToString();
            tot_low.Text = low.ToString();
        }

        #region TasksTab
        private void addNewTask_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            newTaskCtr = new NewTaskController(popWin);
            popWin.popupContainer.Children.Add(newTaskCtr);
            popWin.ShowDialog();
            filterTasks();
            (sender as Border).IsEnabled = true;
        }

        private void editTask_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = ((sender as Border).DataContext as DataRowView);
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            newTaskCtr = new NewTaskController(popWin,(int)row["task_id"]);
            popWin.popupContainer.Children.Add(newTaskCtr);
            popWin.ShowDialog();
            filterTasks();
            (sender as Border).IsEnabled = true;
        }

        private void deleteTask_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = ((sender as Border).DataContext as DataRowView);
            if (MessageBox.Show("Confirm to Delete Task", "Are you Sure?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    CommonMethods.deleteAttach(Convert.ToInt32(row["task_id"]), "tasks");
                }), DispatcherPriority.Background);
                CommonMethods.deleteTask(Convert.ToInt32(row["task_id"]));
            }
            filterTasks();
        }

        

        #endregion
        
        
        private void date_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            filterListBox.SelectedIndex = 0;
            filterTasks();
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = filterListBox.SelectedIndex; if (index == -1) return;

            fromDate.Text = "";
            toDate.Text = "";

            filterTasks();
        }

        private void show_contact_click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Button).DataContext as DataRowView;
            (sender as Button).IsEnabled = false;

            popWin = new PopupWindow();
            contactDetailsCtr = new ContactDetailsController(popWin, (int)row["task_assigned_to"]);
            popWin.popupContainer.Children.Add(contactDetailsCtr);
            popWin.ShowDialog();
            filterTasks();
            (sender as Button).IsEnabled = true;
        }


        private void copyTask_Click(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = ((sender as Border).DataContext as DataRowView);
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            newTaskCtr = new NewTaskController(popWin, -1, Convert.ToInt32(row["task_id"]));
            popWin.popupContainer.Children.Add(newTaskCtr);
            popWin.ShowDialog();
            filterTasks();
            (sender as Border).IsEnabled = true;
        }

        private void RefreshTask_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            mgCtr.tasksCtr = null;
            mgCtr.showPage(0);
        }

        private void PrintBorder_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (tasksListView.Items.Count == 0) return;
            try
            {
                showReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void showReports()  
        { 
            setTaskTable();
            ReportsWindow reportsWindow =
                new ReportsWindow("tasks", CommonMethods.pubTable);
            reportsWindow.Show();
        }

        private void setTaskTable()
        {
            CommonMethods.pubTable = new DataTable();
            
            if (fileCombo.SelectedIndex == -1) MyHelper.fileId = -1;
            else MyHelper.fileId = (int)fileCombo.SelectedValue;

          

            if (bookingCombo.SelectedIndex == -1) MyHelper.bookId = -1;
            else MyHelper.bookId = (int)bookingCombo.SelectedValue;

            if (assigned_to_combo.SelectedIndex == -1) MyHelper.assign = -1;
            else MyHelper.assign = (int)assigned_to_combo.SelectedValue;

            if (title_combo.SelectedIndex == -1) MyHelper.title = "";
            else MyHelper.title = title_combo.Text;

            if (book_stat_combo.SelectedIndex == -1) MyHelper.bookStat = -1;
            else MyHelper.bookStat = book_stat_combo.SelectedIndex;

            if (status_combo.SelectedIndex == -1) MyHelper.taskStat = -1;
            else MyHelper.taskStat = (int)status_combo.SelectedIndex;

            if (priority_combo.SelectedIndex == -1) MyHelper.taskPrior = -1;
            else MyHelper.taskPrior = (int)priority_combo.SelectedIndex;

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


            CommonMethods.pubTable = DBFilter.filterTasks(MyHelper.fileId, 
                MyHelper.bookId, MyHelper.assign, MyHelper.title,
                MyHelper.bookStat,
                MyHelper.taskPrior,
                MyHelper.taskStat, MyHelper.fdate, MyHelper.tdate,
                MyHelper.fromDateTime,
                MyHelper.toDateTime, filterListBox.SelectedIndex);
            
        }

       
    }
}
