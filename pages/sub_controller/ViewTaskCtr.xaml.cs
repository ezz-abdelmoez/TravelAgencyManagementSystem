using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Travel_Company.classses;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.sub_controller
{
    /// <summary>
    /// Interaction logic for ViewTaskCtr.xaml
    /// </summary>
    public partial class ViewTaskCtr : UserControl
    {
        public int taskId;
        private Action method;

        private string directoryPath;
        private OpenFileDialog ofd;
        private List<string> names = new List<string>();

        public ViewTaskCtr(int taskId, Action method)
        {
            InitializeComponent();
            
            this.taskId = taskId;
            this.method = method;

            // get users
            
            assignToCombo.DataContext = CommonMethods.getContacts(" WHERE contact_deleted=False ");
            bookCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ");
            

            

            setUpdateLayout();
        }

        private void setUpdateLayout()
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getTasks($" WHERE task_id={taskId} ");

            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                taskId = Convert.ToInt32(CommonMethods.pubRow["task_id"]);
                taskTitleTB.Text = Convert.ToString(CommonMethods.pubRow["task_title"]);
                priorityCombo.SelectedIndex = Convert.ToInt32(CommonMethods.pubRow["task_priority"]);

                statusCombo.SelectedIndex = Convert.ToInt32(CommonMethods.pubRow["task_status"]);
                completeTB.Text = Convert.ToInt32(CommonMethods.pubRow["task_complete"]).ToString();

                assignToCombo.SelectedValue = Convert.ToString(CommonMethods.pubRow["task_assigned_to"]);
                bookCombo.SelectedValue = CommonMethods.pubRow["task_booking_id"].ToString();
                bookCombo.SelectedIndex = bookCombo.Items.IndexOf(CommonMethods.pubRow["booking_name"]);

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

        private void getAttachment()
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getAttach(taskId, "tasks");
            attchListbox.DataContext = CommonMethods.pubTable.DefaultView;
        }

        private void AttachedListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Process.Start((attchListbox.SelectedItem as DataRowView)
                    .Row["attach_file"].ToString());
            }catch{}
        }

        private void updateTask()
        {
            if (bookCombo.SelectedIndex == -1 ||
                assignToCombo.SelectedIndex == -1 || completeTB.Text.Length == 0 || 
                !startDate.SelectedDate.HasValue || !dueDate.SelectedDate.HasValue ||
                !completeDate.SelectedDate.HasValue)
                System.Windows.MessageBox.Show("Enter required fields");
            else if(!(bool)av_checkBox.IsChecked.Value && !(bool)transport_checkBox.IsChecked.Value 
                                                 && !(bool)service_checkBox.IsChecked.Value
                                                 && !(bool)roomlist_checkBox.IsChecked.Value
                                                 && !(bool)hotel_checkBox.IsChecked.Value)
                System.Windows.MessageBox.Show("Choose one service at least \n" +
                                               "(aviation, transportation, service, hotel / cruise)");
            else
            {
                // CommonMethods.updateTasks(taskId, taskTitleTB.Text, 
                //     Convert.ToInt16(priorityCombo.SelectedIndex), 
                //     statusCombo.SelectedIndex, Convert.ToInt16(completeTB.Text), 
                //     (int)assignToCombo.SelectedValue, descriptionTB.Text, 
                //     startDate.SelectedDate.Value,
                //     dueDate.SelectedDate.Value, completeDate.SelectedDate.Value, 
                //     (int)bookCombo.SelectedValue, MainWindow.userId, 
                //     (bool)av_checkBox.IsChecked.Value, 
                //     (bool)transport_checkBox.IsChecked.Value, 
                //     (bool)service_checkBox.IsChecked.Value, 
                //     (bool)hotel_checkBox.IsChecked.Value,
                //     (bool)roomlist_checkBox.IsChecked.Value,
                //     (bool)prog_checkBox.IsChecked.Value
                //     );

                DB.Update("UPDATE Tasks SET " +
                          $" task_status={statusCombo.SelectedIndex}, " +
                          $"task_complete={completeTB.Text} " +
                          $" WHERE task_id={taskId} ");


                Window.GetWindow(this).Close();

                method.Invoke();
            }
        }


        private void UpdateBtn_OnClick(object sender, RoutedEventArgs e)
        {
            updateTask();
        }

        private void CompleteTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void attachBtn_Click(object sender, RoutedEventArgs e)
        {

            ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.InitialDirectory = Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments);
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                directoryPath = System.IO.Path.GetDirectoryName(ofd.SafeFileName);
                directoryPath = System.IO.Path.GetDirectoryName(ofd.FileName);
                foreach (string name in ofd.SafeFileNames)
                {
                    names.Add(System.IO.Path.GetFileName(name));
                }
                CommonMethods.insertAttach(taskId, "tasks", directoryPath, names, 
                    "task_id", "Tasks");

                getAttachment();
            }

        }

    }
}
