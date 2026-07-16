using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using Travel_Company.pages.manager_pages;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;

namespace Travel_Company.pages.sub_controller
{
    /// <summary>
    /// Interaction logic for NewTaskController.xaml
    /// </summary>
    public partial class NewTaskController : System.Windows.Controls.UserControl
    {
        public int taskId = -1, lastId=-1;
        private PopupWindow popWin;

        private string directoryPath;
        private OpenFileDialog ofd;
        private List<string> names = new List<string>();

        private bool req = false;


        public NewTaskController(PopupWindow popwin=null,  int taskId=-1, int dup=-1)
        {
            InitializeComponent();
            

            popWin = popwin;
            this.taskId = taskId;
            // set dates
            startDate.SelectedDate = DateTime.Now;
            dueDate.SelectedDate = DateTime.Now;
            completeDate.SelectedDate = DateTime.Now;

            // get users
            Dispatcher.BeginInvoke(new Action(() =>
            {
                assignToCombo.DataContext = CommonMethods.getContacts(" WHERE contact_deleted=0 ");
                bookCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ");
            }));

            if (taskId > -1)
            {
                this.lastId = taskId;
                setUpdateLayout(taskId);
            }else if (dup > -1)
            {
                this.lastId = Convert.ToInt32(DB.getData(
                    "SELECT MAX(task_id) as tid FROM Tasks").Rows[0]["tid"])+1;
                setUpdateLayout(dup);
            }
            else
            {
                try
                {
                    this.lastId = Convert.ToInt32(DB.getData(
                        "SELECT MAX(task_id) as tid FROM Tasks").Rows[0]["tid"]) + 1;
                }
                catch
                {
                    this.lastId = 1;
                }

                getAttachment();
            }
        }

        private void setUpdateLayout(int id)
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getTasks($" WHERE task_id={id} ");

            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                //taskId = Convert.ToInt32(CommonMethods.pubRow["task_id"]);
                taskTitleTB.Text = Convert.ToString(CommonMethods.pubRow["task_title"]);
                priorityCombo.SelectedIndex = Convert.ToInt32(CommonMethods.pubRow["task_priority"]);

                statusCombo.SelectedIndex = Convert.ToInt32(CommonMethods.pubRow["task_status"]);
                completeTB.Text = CommonMethods.pubRow["task_complete"].ToString();

                assignToCombo.SelectedValue = Convert.ToString(CommonMethods.pubRow["task_assigned_to"]);
                bookCombo.SelectedValue = CommonMethods.pubRow["task_booking_id"].ToString();

                descriptionTB.Text = Convert.ToString(CommonMethods.pubRow["task_description"]);
                startDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["task_start_date"]);
                dueDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["task_due_date"]);
                completeDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["task_complete_date"]);

                av_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["task_av"]);
                transport_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["task_trans"]);
                service_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["task_service"]);
                hotel_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["task_hotel"]);
                roomlist_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["task_roomlist"]);

                getAttachment();

            }
        }

        private void reqReset()
        {
            req = false;
            bookReq.Visibility = Visibility.Collapsed;
            titleReq.Visibility = Visibility.Collapsed;
            bookReq.Visibility = Visibility.Collapsed;
            assignReq.Visibility = Visibility.Collapsed;
            completeReq.Visibility = Visibility.Collapsed;
            descReq.Visibility = Visibility.Collapsed;
            sdateReq.Visibility = Visibility.Collapsed;
            dueDateReq.Visibility = Visibility.Collapsed;
            comDateReq.Visibility = Visibility.Collapsed;
            typeReq.Visibility = Visibility.Collapsed;
        }


        private void addNewTask()
        {
            reqReset();
            
            if (taskTitleTB.Text.Length == 0)
            {
                req = true;
                titleReq.Visibility = Visibility.Visible;
                titleReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (bookCombo.Text.Length == 0)
            {
                req = true;
                bookReq.Visibility = Visibility.Visible;
                bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (assignToCombo.Text.Length == 0)
            {
                req = true;
                assignReq.Visibility = Visibility.Visible;
                assignReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (completeTB.Text.Length == 0)
            {
                req = true;
                completeReq.Visibility = Visibility.Visible;
                completeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (descriptionTB.Text.Length == 0)
            {
                req = true;
                descReq.Visibility = Visibility.Visible;
                descReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!startDate.SelectedDate.HasValue)
            {
                req = true;
                sdateReq.Visibility = Visibility.Visible;
                sdateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!dueDate.SelectedDate.HasValue)
            {
                req = true;
                dueDateReq.Visibility = Visibility.Visible;
                dueDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (!completeDate.SelectedDate.HasValue)
            {
                req = true;
                comDateReq.Visibility = Visibility.Visible;
                comDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

      
            if(!(bool)av_checkBox.IsChecked.Value && !(bool)transport_checkBox.IsChecked.Value
                                                 && !(bool)service_checkBox.IsChecked.Value
                    && !(bool)hotel_checkBox.IsChecked.Value && 
                     !(bool)roomlist_checkBox.IsChecked.Value
                     && !prog_checkBox.IsChecked.Value)
            {
                req = true;
                typeReq.Visibility = Visibility.Visible;
                typeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            Window.GetWindow(this).SizeToContent = SizeToContent.Height;
            Window.GetWindow(this).SizeToContent = SizeToContent.Manual;
            if (req) return;

            CommonMethods.insertTask(taskTitleTB.Text, Convert.ToInt16(priorityCombo.SelectedIndex), 
                statusCombo.SelectedIndex, Convert.ToInt16(completeTB.Text), 
                Convert.ToInt32(assignToCombo.SelectedValue), descriptionTB.Text, 
                startDate.SelectedDate.Value,
                dueDate.SelectedDate.Value, completeDate.SelectedDate.Value, 
                Convert.ToInt32(bookCombo.SelectedValue), MainWindow.userId, 
                av_checkBox.IsChecked.Value, transport_checkBox.IsChecked.Value, 
                service_checkBox.IsChecked.Value, 
                hotel_checkBox.IsChecked.Value, 
                roomlist_checkBox.IsChecked.Value,
                prog_checkBox.IsChecked.Value
            );


            try
            {
                popWin.Close();
            }catch(Exception) { }
            
        }

        private void updateTask()
        {

            if (taskTitleTB.Text.Length == 0)
            {
                req = true;
                titleReq.Visibility = Visibility.Visible;
                titleReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (bookCombo.Text.Length == 0)
            {
                req = true;
                bookReq.Visibility = Visibility.Visible;
                bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (assignToCombo.Text.Length == 0)
            {
                req = true;
                assignReq.Visibility = Visibility.Visible;
                assignReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (completeTB.Text.Length == 0)
            {
                req = true;
                completeReq.Visibility = Visibility.Visible;
                completeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (descriptionTB.Text.Length == 0)
            {
                req = true;
                descReq.Visibility = Visibility.Visible;
                descReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!startDate.SelectedDate.HasValue)
            {
                req = true;
                sdateReq.Visibility = Visibility.Visible;
                sdateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!dueDate.SelectedDate.HasValue)
            {
                req = true;
                dueDateReq.Visibility = Visibility.Visible;
                dueDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (!completeDate.SelectedDate.HasValue)
            {
                req = true;
                comDateReq.Visibility = Visibility.Visible;
                comDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

      
            if(!(bool)av_checkBox.IsChecked.Value && !(bool)transport_checkBox.IsChecked.Value
                                                 && !(bool)service_checkBox.IsChecked.Value
                    && !(bool)hotel_checkBox.IsChecked.Value && 
                     !(bool)roomlist_checkBox.IsChecked.Value
                     && !prog_checkBox.IsChecked.Value)
            {
                req = true;
                typeReq.Visibility = Visibility.Visible;
                typeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (req) return;

            CommonMethods.updateTasks(taskId, taskTitleTB.Text, Convert.ToInt16(priorityCombo.SelectedIndex), 
                statusCombo.SelectedIndex, Convert.ToInt16(completeTB.Text), 
                Convert.ToInt32(assignToCombo.SelectedValue), descriptionTB.Text, 
                startDate.SelectedDate.Value,
                dueDate.SelectedDate.Value, completeDate.SelectedDate.Value, 
                Convert.ToInt32(bookCombo.SelectedValue), 
                MainWindow.userId, (bool)av_checkBox.IsChecked.Value, 
                (bool)transport_checkBox.IsChecked.Value, 
                (bool)service_checkBox.IsChecked.Value, (bool)hotel_checkBox.IsChecked.Value, 
                (bool)roomlist_checkBox.IsChecked.Value, 
                prog_checkBox.IsChecked.Value
            );


            popWin.Close();
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void attachBtn_Click(object sender, RoutedEventArgs e)
        {

            ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.InitialDirectory = Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments);
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                directoryPath = Path.GetDirectoryName(ofd.SafeFileName);
                directoryPath = System.IO.Path.GetDirectoryName(ofd.FileName);
                foreach (string name in ofd.SafeFileNames)
                {
                    names.Add(Path.GetFileName(name));
                }
                CommonMethods.insertAttach(lastId, "tasks", directoryPath, names, 
                    "task_id", "Tasks");

                getAttachment();
            }

        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
           
            if (taskId > -1)
                updateTask();
            else
                addNewTask();
            
        }

        private void SaveBtn_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (taskId > -1)
                updateTask();
            else
                addNewTask();
        }

        private void CompleteTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void getAttachment()
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getAttach(lastId, "tasks");
            attchListbox.DataContext = CommonMethods.pubTable.DefaultView;
        }

        private void clear_all_files_btn_click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Files", "Are you sure?"))
            {
                CommonMethods.deleteAttach(lastId, "tasks");
                names = new List<string>();
                attchListbox.ItemsSource = names;
            }
        }

        private void delete_file_md(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.lastId = Convert.ToInt32(((sender as Border)
                .DataContext as DataRowView).Row["attach_id"]);
            CommonMethods.deleteOneAttach(CommonMethods.lastId);
            getAttachment();
        }

        private void AttachedListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Process.Start((attchListbox.SelectedItem as DataRowView)
                    .Row["attach_file"].ToString());
            }catch{}
        }

        private void NewTaskController_OnLoaded(object sender, RoutedEventArgs e)
        {
            var win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.Height;
            // win.ResizeMode = ResizeMode.NoResize;
            win.SizeToContent = SizeToContent.Manual;
        }

       
    }
}
