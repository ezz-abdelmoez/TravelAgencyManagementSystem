using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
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
using Travel_Company.pages;
using Travel_Company.pages.booking_page;
using Travel_Company.pages.controller;
using Travel_Company.pages.manager_pages;
using Travel_Company.pages.user;
using WPFLocalizeExtension.Engine;

namespace Travel_Company
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        

        public static int userId;
        public string userName = "";
        public static int isMaster = 0;

        private ManagerPage managerPage;
        private AviationController aviatationCtr;
        private TransportationController transpCtr;
        private ServicesController serviceCtr;
        private HotelCruiseController hotelCruiseCtr;
        private RoomListCtr roomListCtr;
        private BookingCtr bookingCtr;
        
        private LoginPage loginPage;

        ResourceDictionary newRes = new ResourceDictionary();

        private DispatcherTimer timer;

        private AddUserCtr addUserCtr;
        private PopupWindow popWin;

        public MainWindow(int departNum, int userId, string userName="")
        {
            InitializeComponent();

            MainWindow.userId = userId;
            if (departNum == 0)
            {
                MainWindow.isMaster = 1;
            }
            else
            {
                MainWindow.isMaster = 1;
            }
            
            this.userName = userName;

            user_nameTB.Content = userName;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!CommonMethods.checkPrices())
                { 
                    CommonMethods.InsertDefaultPrices();
                }
            }), DispatcherPriority.Background);

            
            checkTheme();
            changeLang();

            switch (departNum)
            {
                case 0:
                    managerPage = new ManagerPage();
                    mainContainer.Children.Add(managerPage);
                    break;
                case 1:
                    aviatationCtr = new AviationController();
                    mainContainer.Children.Add(aviatationCtr);
                    break;
                case 2:
                    transpCtr = new TransportationController();
                    mainContainer.Children.Add(transpCtr);
                    break;
                case 3:
                    serviceCtr = new ServicesController();
                    mainContainer.Children.Add(serviceCtr);
                    break;
                case 4:
                    hotelCruiseCtr = new HotelCruiseController();
                    mainContainer.Children.Add(hotelCruiseCtr);
                    break;
                case 5:
                    roomListCtr = new RoomListCtr();
                    mainContainer.Children.Add(roomListCtr);
                    break;
                case 6:
                    bookingCtr = new BookingCtr();
                    mainContainer.Children.Add(bookingCtr);
                    break;
            }



            timer = new DispatcherTimer(new TimeSpan(0, 0, 1), 
                DispatcherPriority.Normal, (EventHandler)((param0, param1) =>
            {
                this.date_lb.Content = (object)DateTime.Now.ToString("yyyy/MM/dd");
                this.time_lb.Content = (object)DateTime.Now.ToString("hh:mm:ss tt");
                this.day_of_week_lb.Content = (object)DateTime.UtcNow.ToString("dddd");
            }), this.Dispatcher);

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

        private void changeLang()
        {
            string langCode = Properties.Settings.Default.languageCode;
            if (langCode == "ar-EG")
            {
                this.FlowDirection = FlowDirection.RightToLeft;
                langCombo.SelectedIndex = 1;
            }
            else
            {
                this.FlowDirection = FlowDirection.LeftToRight;
                langCombo.SelectedIndex = 0;
            }

            
        }


        private void min_max_img(object sender, MouseButtonEventArgs e)
        {
            if(this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
            }
            else
            {
                this.WindowState = WindowState.Maximized;
            }
        }

        private void Hide_Img(object sender, MouseButtonEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void exit_img(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        private void calc_open_img_md(object sender, MouseButtonEventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void change_theme_img_md(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.themeColor = Properties.Settings.Default.ColorMode;
            if (CommonMethods.themeColor == "Dark")
            {
                CommonMethods.themeColor = "Light";
            }
            else
            {
                CommonMethods.themeColor = "Dark";
            }
            Properties.Settings.Default.ColorMode = CommonMethods.themeColor;
            Properties.Settings.Default.Save();
            checkTheme();
        }
        
        // check and change theme
        private void checkTheme()
        {
            CommonMethods.themeColor = Properties.Settings.Default.ColorMode;
            if (CommonMethods.themeColor == "Dark")
            {
                change_mode_img.Source = new BitmapImage(
                    new Uri("pack://application:,,,/Travel_Company;component/imgs/light.png"));
                newRes.Source =
                    new Uri("pack://application:,,,/Travel_Company;component/Themes/DarkTheme.xaml", 
                        UriKind.RelativeOrAbsolute);
                //this.Background = new ImageBrush(
                //    new BitmapImage(
                //        new Uri("pack://application:,,,/Travel_Company;component/dark_back.jpg")));
            }
            else if (CommonMethods.themeColor == "Light")
            {
                change_mode_img.Source =
                    new BitmapImage(
                        new Uri("pack://application:,,,/Travel_Company;component/imgs/dark.png"));
                newRes.Source = 
                    new Uri("pack://application:,,,/Travel_Company;component/Themes/LightTheme.xaml", 
                        UriKind.RelativeOrAbsolute);
                //this.Background = new ImageBrush(
                //    new BitmapImage(
                //        new Uri("pack://application:,,,/Travel_Company;component/logorest.jpg")));
            }

            App.Current.Resources.MergedDictionaries.Remove(App.Current.Resources.MergedDictionaries.Last());
            Application.Current.Resources.MergedDictionaries.Add(newRes);
        }

        private void MainWindow_OnClosed(object sender, EventArgs e)
        {
            try
            {
                string s = "D:\\Travel_Company";
                if (!Directory.Exists(s))
                    Directory.CreateDirectory(s);
                File.Copy("sharazad.accdb", 
                    s + "\\backup_" 
                                        + DateTime.Now.DayOfWeek.ToString() + ".kdb", 
                    true);
            }catch { }
        }


        private void MainWindow_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (e.ChangedButton != MouseButton.Left)
                    return;
                this.DragMove();
            }
            catch
            {

            }
        }

        private void show_user_details_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addUserCtr = new AddUserCtr(popWin, -1, userId);
            addUserCtr.permissionStack.Visibility = Visibility.Collapsed;
            addUserCtr.typeCombo.IsEnabled = false;
            popWin.popupContainer.Children.Add(addUserCtr);
            popWin.ShowDialog();
            getCurrentUser();
            (sender as Border).IsEnabled = true;
        }

        private void getCurrentUser()
        {
            CommonMethods.pubTable = CommonMethods.getUsers($" WHERE user_id={userId} ");
            CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
            userName = CommonMethods.pubRow["user_name"].ToString();
            user_nameTB.Content = userName;
        }

        private void logout_md(object sender, MouseButtonEventArgs e)
        {
            userId = -1;
            loginPage = new LoginPage();
            loginPage.Show();
            this.Close();
        }

        private void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            IsPayCash.isPay = Travel_Company.Properties.Settings.Default.IsPayCash;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (Travel_Company.Properties.Settings.Default.serial_num == SerialNum.getUniqueID())
                {

                }
                else
                {

                    if (Travel_Company.Properties.Settings.Default.start == false)
                    {
                        Travel_Company.Properties.Settings.Default.start = true;
                        Travel_Company.Properties.Settings.Default.day = DateTime.Now.Day.ToString();
                        Travel_Company.Properties.Settings.Default.month = DateTime.Now.Month.ToString();
                        Travel_Company.Properties.Settings.Default.year = DateTime.Now.Year.ToString();
                        Travel_Company.Properties.Settings.Default.counter = 1;
                        Travel_Company.Properties.Settings.Default.Save();
                    }
                    else
                    {
                        if (
                            Travel_Company.Properties.Settings.Default.counter > 7 ||
                            Travel_Company.Properties.Settings.Default.month != DateTime.Now.Month.ToString() ||
                            Travel_Company.Properties.Settings.Default.year != DateTime.Now.Year.ToString()
                           
                        )
                        {
                            MessageBox.Show("expired");
                            return;
                            mainwinGrid.Visibility = Visibility.Collapsed;
                            System.Windows.Forms.Application.Exit();
                            this.Close();
                            return;
                        }
                        else if(Travel_Company.Properties.Settings.Default.day 
                                != DateTime.Now.Day.ToString())
                        {
                            Travel_Company.Properties.Settings.Default.day = DateTime.Now.Day.ToString();
                            Travel_Company.Properties.Settings.Default.counter++;
                            Travel_Company.Properties.Settings.Default.Save();
                        }

                        try
                        {
                            if (Convert.ToInt32(DB.getData("SELECT COUNT(tran_id) AS tran_count FROM Transac")
                                    .Rows[0]["tran_count"]) > 700)
                            {
                                MessageBox.Show("expired");
                                return;
                                mainwinGrid.Visibility = Visibility.Collapsed;
                                System.Windows.Forms.Application.Exit();
                                this.Close();
                            }
                        }catch{}
                    }
                }

                // MessageBox.Show(Travel_Company.Properties.Settings.Default.counter.ToString());


            }), DispatcherPriority.Background);
        }
    }
}
