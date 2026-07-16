using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Travel_Company.classses;
using WPFLocalizeExtension.Engine;

namespace Travel_Company.pages
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Window
    {
        private int id;
        private MainWindow main;
        ResourceDictionary newRes = new ResourceDictionary();

        public LoginPage()
        {
            InitializeComponent();
            checkTheme();

            CommonMethods.langCode = Properties.Settings.Default.languageCode;
            if (CommonMethods.langCode == "ar-EG")
            {
                this.FlowDirection = FlowDirection.RightToLeft;
                langCombo.SelectedIndex = 1;
            }
            else
            {
                this.FlowDirection = FlowDirection.LeftToRight;
                langCombo.SelectedIndex = 0;
            }

            userNameTB.Focus();
        }

        private void checkTheme()
        {
            CommonMethods.themeColor = Properties.Settings.Default.ColorMode;
            if (CommonMethods.themeColor == "Dark")
            {
               newRes.Source =
                    new Uri("pack://application:,,,/Travel_Company;component/Themes/DarkTheme.xaml", 
                        UriKind.RelativeOrAbsolute);
            }
            else if (CommonMethods.themeColor == "Light")
            {
                newRes.Source = 
                    new Uri("pack://application:,,,/Travel_Company;component/Themes/LightTheme.xaml", 
                        UriKind.RelativeOrAbsolute);
            }

            App.Current.Resources.MergedDictionaries.Remove(App.Current.Resources.MergedDictionaries.Last());
            Application.Current.Resources.MergedDictionaries.Add(newRes);
        }

        private void loginBtn_Click(object sender, RoutedEventArgs e)
        {
            login();
        }

        private void login()
        {
            loginBtn.IsEnabled = false;
            if (userNameTB.Text.Length == 0)
            {
                MessageBox.Show("Enter User Name");
            }else if (passwordTB.Password.Length == 0)
            {
                MessageBox.Show("Enter User Password");
            }
            else
            {

                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = CommonMethods.getUsers(
                    $" WHERE user_name='{userNameTB.Text}' AND user_password='{passwordTB.Password}' ");

                if (CommonMethods.pubTable.Rows.Count == 1)
                {
                    CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                    id = Convert.ToInt32(CommonMethods.pubRow["user_id"]);

                    CommonMethods.pubTable = new DataTable();
                    CommonMethods.pubTable = CommonMethods.getPermissions($" WHERE per_user_id={id} ");
                    if (CommonMethods.pubTable.Rows.Count == 1)
                    {
                        CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];

                        bool result = false;
                        if (Convert.ToBoolean(CommonMethods.pubRow["t_master"]))
                        {
                            result = true;
                        }
                        else
                        {
                            switch (departName.SelectedIndex)
                            {
                                case 1:
                                    if (Convert.ToBoolean(CommonMethods.pubRow["per_f_aviation"]))
                                    {
                                        result = true;
                                    }

                                    break;
                                case 2:
                                    if (Convert.ToBoolean(CommonMethods.pubRow["per_f_transport"]))
                                    {
                                        result = true;
                                    }

                                    break;
                                case 3:
                                    if (Convert.ToBoolean(CommonMethods.pubRow["per_f_service"]))
                                    {
                                        result = true;
                                    }

                                    break;
                                case 4:
                                    if (Convert.ToBoolean(CommonMethods.pubRow["per_f_hotel_cruise"]))
                                    {
                                        result = true;
                                    }

                                    break;
                                case 5:
                                    if (Convert.ToBoolean(CommonMethods.pubRow["per_f_tr_program"]))
                                    {
                                        result = true;
                                    }

                                    break;
                            }
                        }

                        if (result)
                        {
                            main = new MainWindow(departName.SelectedIndex, id, userNameTB.Text);
                            main.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Permission Denied");
                        }
                    }

                }
                else
                {
                    MessageBox.Show("Invalid User Name Or Password");
                }
            }

            loginBtn.IsEnabled = true;
        }

        private void langCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            

            if (langCombo.SelectedIndex == 1)
            {
                Properties.Settings.Default.languageCode = "ar-EG";
                this.FlowDirection = FlowDirection.RightToLeft;
            }
            else
            {
                Properties.Settings.Default.languageCode = "en-US";
                this.FlowDirection = FlowDirection.LeftToRight;
            }

            Properties.Settings.Default.Save();
            String langCode = Properties.Settings.Default.languageCode;
            LocalizeDictionary.Instance.Culture = new CultureInfo(langCode);
        }

        private void CancelBtn_OnClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void LoginPage_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                login();
            }
        }
    }
}
