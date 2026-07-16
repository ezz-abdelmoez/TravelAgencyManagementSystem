using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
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
using MessageBox = System.Windows.MessageBox;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.user
{
    /// <summary>
    /// Interaction logic for AddUserCtr.xaml
    /// </summary>
    public partial class AddUserCtr : UserControl
    {
        private PopupWindow popWin;
        private int userId = -1;

        public AddUserCtr(PopupWindow popWin, int userId=-1, int dupId=-1)
        {
            InitializeComponent();

            this.popWin = popWin;
            this.userId = userId;

            if (userId > 0)
            {
                setUpdateLayout(userId);
            }else if (dupId > 0)
            {
                setUpdateLayout(dupId);
            }
            else
            {
                deleteBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void setUpdateLayout(int userID)
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getUsers($" WHERE user_id={userID} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                //saveBtn.Content = "Update";

                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                userName.Text = CommonMethods.pubRow["user_name"].ToString();
                userPassword.Password = CommonMethods.pubRow["user_password"].ToString();
                typeCombo.Text = CommonMethods.pubRow["user_type"].ToString();

                mg_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["t_master"]);
                booking_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["per_f_bookings"]);
                av_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["per_f_aviation"]);
                transport_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["per_f_transport"]);
                service_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["per_f_service"]);
                hotel_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["per_f_hotel_cruise"]);
                roomlist_checkBox.IsChecked = Convert.ToBoolean(CommonMethods.pubRow["per_f_roomlist"]);
            }
        }

        private void save_btn_click(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (userId > 0)
                {
                    updateUser();
                }
                else
                {
                    addUser();
                }
            }), DispatcherPriority.Background);
        }

        private void addUser()
        {
            if (
                userName.Text.Length == 0 ||
                userPassword.Password.Length == 0
            )
            {
                MessageBox.Show("Enter User Name and Password");
                return;
            }else if (
                !mg_checkBox.IsChecked.Value &&
                !booking_checkBox.IsChecked.Value &&
                !av_checkBox.IsChecked.Value &&
                !transport_checkBox.IsChecked.Value &&
                !service_checkBox.IsChecked.Value &&
                !hotel_checkBox.IsChecked.Value &&
                !roomlist_checkBox.IsChecked.Value
            )
            {
                MessageBox.Show("set at least one permission");
                return;
            }

            CommonMethods.pubTable = CommonMethods.getUsers($" WHERE user_name='{userName.Text}' ", true);
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                MessageBox.Show("change user name as it used before");
                return;
            }


            CommonMethods.insertUser(userName.Text, userPassword.Password, typeCombo.Text, 
                mg_checkBox.IsChecked.Value,
                booking_checkBox.IsChecked.Value,
                av_checkBox.IsChecked.Value,
                transport_checkBox.IsChecked.Value,
                service_checkBox.IsChecked.Value,
                hotel_checkBox.IsChecked.Value,
                roomlist_checkBox.IsChecked.Value
                );

            popWin.Close();
        }

        private void updateUser()
        {
            if (
                userName.Text.Length == 0 ||
                userPassword.Password.Length == 0
            )
            {
                MessageBox.Show("Enter User Name and Password");
                return;
            }else if (
                !mg_checkBox.IsChecked.Value &&
                !booking_checkBox.IsChecked.Value &&
                !av_checkBox.IsChecked.Value &&
                !transport_checkBox.IsChecked.Value &&
                !service_checkBox.IsChecked.Value &&
                !hotel_checkBox.IsChecked.Value &&
                !roomlist_checkBox.IsChecked.Value
            )
            {
                MessageBox.Show("set at least one permission");
                return;
            }


            CommonMethods.updateUsers(userId,userName.Text, userPassword.Password, typeCombo.Text, 
                mg_checkBox.IsChecked.Value,
                booking_checkBox.IsChecked.Value,
                av_checkBox.IsChecked.Value,
                transport_checkBox.IsChecked.Value,
                service_checkBox.IsChecked.Value,
                hotel_checkBox.IsChecked.Value,
                roomlist_checkBox.IsChecked.Value
            );

            popWin.Close();
        }

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete User", "Are you sure?"))
            {
                CommonMethods.deleteUser(userId);
            }
        }

        private void CancelBtn_OnClick(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }
    }
}
