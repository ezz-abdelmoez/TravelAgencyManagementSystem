using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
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
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.add_controller
{
    /// <summary>
    /// Interaction logic for AddBookingCtr.xaml
    /// </summary>
    public partial class AddBookingCtr : UserControl
    {
        private PopupWindow popWin;
        private int id = -1;
        private DataTable dataTable;
        private DataRow row;

        private double progPrice, progSale;

        private int fileIndex;
        private int progIndex;

        private int lastId=-1;
        private int stateBooking = 0;

        private string directoryPath;
        private OpenFileDialog ofd;
        private List<string> names = new List<string>();

        public AddBookingCtr(PopupWindow popWin, int id, int fileIndex, int progIndex)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.id = id;
            this.progIndex = progIndex;
            this.fileIndex = fileIndex;
            

            fileCombo.DataContext = CommonMethods.getFiles();

            if (id != -1)
            {
                this.lastId = id;
                setUpdateLayout();
            }
            else
            {
                deleteBtn.Visibility = Visibility.Collapsed;
                try
                {
                    this.lastId = Convert.ToInt32(DB.getData(
                        "SELECT MAX(booking_id) as bid FROM Bookings").Rows[0]["bid"]) + 1;

                }
                catch
                {
                    lastId = 1;
                }

                getAttachment();
            }

        }

        private void setUpdateLayout()
        {
            dataTable = CommonMethods.getBookings($" WHERE booking_id={id} ");
            if (dataTable.Rows.Count > 0)
            {
                fileCombo.SelectedIndex = fileIndex;
                row = dataTable.Rows[0];
                nameTB.Text = row["booking_name"].ToString();
                noteTB.Text = row["booking_notes"].ToString();
                tot_pass_tb.Text = row["booking_tot_paxs"].ToString();
                agent_name.Text = row["booking_agent_name"].ToString();
                
                fileCombo.SelectedValue = row["booking_file_id"].ToString();
                fileCombo.SelectedIndex = fileCombo.Items.IndexOf(row["file_name"].ToString());

                fromDate.SelectedDate = Convert.ToDateTime(row["booking_from_date"]);
                toDate.SelectedDate = Convert.ToDateTime(row["booking_to_date"]);
                if (Convert.ToInt32(row["booking_status"]) == 1)
                {
                    statusCombo.Visibility = Visibility.Hidden;
                }else if(Convert.ToInt32(row["booking_status"]) == 2)
                {
                    statusCombo.SelectedIndex = 1;
                }
                else
                {
                    statusCombo.SelectedIndex = 0;
                }

                getAttachment();    
            }
        }


        private void cancel_btn_click(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Booking", LocalizedLangs.Instance["are_you_sure"]))
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    CommonMethods.deleteAttach(id, "booking");
                }), DispatcherPriority.Background);
                CommonMethods.deleteBooking(id);
                popWin.Close();
            }
        }

        private void SaveBtn_OnClick(object sender, RoutedEventArgs e)
        {
       
            if (id != -1)
            {
                updateBooking();
            }
            else
            {
                addBooking();
            }

        }

        private void SaveBtn_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (id != -1)
                {
                    updateBooking();
                }
                else
                {
                    addBooking();
                }
            }
        }

        private void addBooking()
        {
            if (agent_name.Text.Length == 0 ||
                statusCombo.SelectedIndex == -1 
                || nameTB.Text.Length == 0 
                || tot_pass_tb.Text.Length == 0 
                || !fromDate.SelectedDate.HasValue 
                || !toDate.SelectedDate.HasValue
                )
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            stateBooking = statusCombo.SelectedIndex;
            if (statusCombo.SelectedIndex == 1)
                stateBooking = 2;

            if (statusCombo.Visibility == Visibility.Hidden)
            {
                stateBooking = 1;
            }

            if (fileCombo.SelectedIndex > -1)
            {
                MyHelper.fileId = Convert.ToInt32(fileCombo.SelectedValue);
            }
            else
            {
                MyHelper.fileId = -1;
            }

            CommonMethods.insertBooking(nameTB.Text,
                MyHelper.fileId,
                stateBooking, noteTB.Text,
                fromDate.SelectedDate.Value, toDate.SelectedDate.Value,
                agent_name.Text, Convert.ToInt32(tot_pass_tb.Text));

            nameTB.Text = "";

            popWin.Close();
            
        }

        private void updateBooking()
        {
            if (
                statusCombo.SelectedIndex == -1 
                || nameTB.Text.Length == 0 
                || agent_name.Text.Length == 0 
                || tot_pass_tb.Text.Length == 0 
                || !fromDate.SelectedDate.HasValue 
                || !toDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            stateBooking = statusCombo.SelectedIndex;
            if (statusCombo.SelectedIndex == 1)
                stateBooking = 2;

            if (statusCombo.Visibility == Visibility.Hidden)
            {
                stateBooking = 1;
            }

            if (fileCombo.SelectedIndex > -1)
            {
                MyHelper.fileId = Convert.ToInt32(fileCombo.SelectedValue);
            }
            else
            {
                MyHelper.fileId = -1;
            }

            
            CommonMethods.updateBooking(id, nameTB.Text, MyHelper.fileId, 
                stateBooking, noteTB.Text,
                fromDate.SelectedDate.Value, toDate.SelectedDate.Value,
                agent_name.Text, Convert.ToInt32(tot_pass_tb.Text));

            popWin.Close();
        }


        private void pick_files_btn_click(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    attachedListBox.Items.Clear();
            //    names.Clear();
            //}
            //catch (Exception) { }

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
                CommonMethods.insertAttach(lastId, "booking", directoryPath, names, 
                    "booking_id", "Bookings");

                getAttachment();
            }
        }

        private void getAttachment()
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getAttach(lastId, "booking");
            //foreach (DataRow row in CommonMethods.pubTable.Rows)
            //{
            //    CommonMethods.myQu = row["attach_file"].ToString();
            //    //CommonMethods.myQu = Regex.Replace(CommonMethods.myQu,
            //    //    @"^[0-9][0-9.]+_", "");
            //    row["attach_file_name"] = Path.GetFileName(CommonMethods.myQu);
            //}
            attachedListBox.DataContext = CommonMethods.pubTable.DefaultView;
        }

        private void clear_all_files_btn_click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Files", "Are you sure?"))
            {
                CommonMethods.deleteAttach(lastId, "booking");
                names = new List<string>();
                attachedListBox.ItemsSource = names;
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
                Process.Start((attachedListBox.SelectedItem as DataRowView)
                    .Row["attach_file"].ToString());
            }catch{}
        }

        private void Tot_pass_tb_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        
    }
}
