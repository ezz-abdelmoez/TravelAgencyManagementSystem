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
using Travel_Company.classses;
using Travel_Company.Dictionaries;

namespace Travel_Company.pages.user
{
    /// <summary>
    /// Interaction logic for UsersCtr.xaml
    /// </summary>
    public partial class UsersCtr : UserControl
    {
        private PopupWindow popWin;
        private AddUserCtr addUserCtr;

        public UsersCtr()
        {
            InitializeComponent();

            refreshCombo();
            refreshUsers();
        }

        public void refreshCombo()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubDataView = CommonMethods.getUsers().DefaultView;
                userCombo.DataContext = CommonMethods.pubDataView;
            }));
        }

        public void refreshUsers()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                DBFilter.query = "";
                if (userCombo.Text.Length > 0)
                    DBFilter.query = $" WHERE user_name LIKE '{userCombo.Text}%' ";

                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = CommonMethods.getUsers(DBFilter.query);
                usersListView.DataContext = CommonMethods.pubDataView;
                total.Text = CommonMethods.pubTable.Rows.Count.ToString();
            }));
        }

        private void new_user_add_btn_click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addUserCtr = new AddUserCtr(popWin);
            popWin.popupContainer.Children.Add(addUserCtr);
            popWin.ShowDialog();
            refreshCombo();
            refreshUsers();
            (sender as Border).IsEnabled = true;
        }

        private void edit_users_click(object sender, RoutedEventArgs e)
        {
            int id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["user_id"]);
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addUserCtr = new AddUserCtr(popWin, id);
            popWin.popupContainer.Children.Add(addUserCtr);
            popWin.ShowDialog();
            refreshCombo();
            refreshUsers();
            (sender as Border).IsEnabled = true;
        }

        private void delete_users_click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            int id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["user_id"]);
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete_user"], 
                    LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.deleteUser(id);
            }
            refreshCombo();
            refreshUsers();
            (sender as Border).IsEnabled = true;
        }

        private void UserCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            refreshUsers();
        }

        private void CopyBtn_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            int id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["user_id"]);
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addUserCtr = new AddUserCtr(popWin, -1, id);
            popWin.popupContainer.Children.Add(addUserCtr);
            popWin.ShowDialog();
            refreshCombo();
            refreshUsers();
            (sender as Border).IsEnabled = true;
        }
    }
}
