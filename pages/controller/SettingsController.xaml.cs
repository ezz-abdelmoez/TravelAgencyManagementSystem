using System;
using System.Collections.Generic;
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
using Travel_Company.pages.emp;
using Travel_Company.pages.user;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for SettingsController.xaml
    /// </summary>
    public partial class SettingsController : UserControl
    {
        private UsersCtr usersCtr;
        private DatabaseCtr databaseCtr;


        public SettingsController()
        {
            InitializeComponent();
        }

        private void SettingListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    settingGrid.Children.RemoveAt(0);
                }catch(Exception){}
                switch (settingListBox.SelectedIndex)
                {
                    case 0:
                        usersCtr = new UsersCtr();
                        settingGrid.Children.Add(usersCtr);
                        break;
                    case 1:
                        databaseCtr = new DatabaseCtr();
                        settingGrid.Children.Add(databaseCtr);
                        break;
                }
            }), DispatcherPriority.Background);
        }
    }
}
