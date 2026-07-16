using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Travel_Company.pages.accountings;
using Travel_Company.pages.booking_page;
using Travel_Company.pages.controller;
using Travel_Company.pages.manager_pages;
using Travel_Company.pages.prog;
using WPFLocalizeExtension.Engine;

namespace Travel_Company.pages
{
    /// <summary>
    /// Interaction logic for ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : UserControl
    {
        public ManagerController mgCtr;
        public AviationController aviationCtr;

        public ProgCtr progCtr;

        public TransportationController transpCtr;
        public ServicesController servicesCtr;
        public HotelCruiseController hotelCruiseCtr;
        public SettingsController settingsCtr;
        public AccountsController accountsCtr;
        public BookingCtr bookingCtr;
        public RoomListCtr roomListCtr;
        public SafeCtr safeCtr;
        private int index;

        public static ManagerPage managerPage;

        public ManagerPage()
        {
            InitializeComponent();

            managerPage = this;
            pagesListBox.SelectedIndex = 0;
        }


        public void checkDepartContainer()
        {
            try
            {
                departsContainer.Children.RemoveAt(0);
            }
            catch (Exception e) { }
        }


        private void pagesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                index = pagesListBox.SelectedIndex; if (index == -1) return;
                showPages(index);
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        public void showPages(int index)
        {
            checkDepartContainer();
            
            switch (index)
            {
                case 0:
                    if(mgCtr == null)
                        mgCtr = new ManagerController();
                    departsContainer.Children.Add(mgCtr);
                    break;
                case 1:
                    if(bookingCtr == null)
                        bookingCtr = new BookingCtr();
                    departsContainer.Children.Add(bookingCtr);
                    break;
                case 2:
                    if(progCtr == null)
                        progCtr = new ProgCtr();
                    departsContainer.Children.Add(progCtr);
                    break;
                case 3:
                    if(aviationCtr == null)
                        aviationCtr = new AviationController(mg:this);
                    else
                    {
                        aviationCtr.refreshAviation();
                        aviationCtr.getAviationTasks();
                    }
                    departsContainer.Children.Add(aviationCtr);
                    break;
                case 4:
                    if(transpCtr == null)
                        transpCtr = new TransportationController(mg: this);
                    else
                    {
                        transpCtr.refreshTransport();
                        transpCtr.getTransportTasks();
                    }
                    departsContainer.Children.Add(transpCtr);
                    break;
                case 5:
                    if(servicesCtr == null)
                        servicesCtr = new ServicesController(mg: this);
                    else
                    {
                        servicesCtr.refreshServices();
                        servicesCtr.getServiceTasks();
                    }
                    departsContainer.Children.Add(servicesCtr);
                    break;
                case 6:
                    if(hotelCruiseCtr == null)
                        hotelCruiseCtr = new HotelCruiseController(mg: this);
                    else
                    {
                        hotelCruiseCtr.refreshHotels();
                        hotelCruiseCtr.getHotelTasks();
                    }
                    departsContainer.Children.Add(hotelCruiseCtr);
                    break;
                case 7:
                    if(roomListCtr == null)
                        roomListCtr = new RoomListCtr(mg: this);
                    else
                    {
                        roomListCtr.refreshRooms();
                        roomListCtr.getRoomListTasks();
                    }
                    departsContainer.Children.Add(roomListCtr);
                    break;
                case 8:
                    if(accountsCtr == null)
                        accountsCtr = new AccountsController();
                    departsContainer.Children.Add(accountsCtr);
                    break;
                case 9:
                    if(safeCtr == null)
                        safeCtr = new SafeCtr();
                    departsContainer.Children.Add(safeCtr);
                    break;
                case 10:
                    if(settingsCtr == null)
                        settingsCtr = new SettingsController();
                    departsContainer.Children.Add(settingsCtr);
                    break;

            }
        }

        private void show_hide_side_menu_click(object sender, RoutedEventArgs e)
        {
            if (sideListBox.Visibility == Visibility.Collapsed)
            {
                sideListBox.Visibility = Visibility.Visible;
            }
            else
            {
                sideListBox.Visibility = Visibility.Collapsed;
            }
        }
    }
}
