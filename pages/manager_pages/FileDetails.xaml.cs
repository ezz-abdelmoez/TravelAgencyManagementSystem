using System;
using System.Collections.Generic;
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
using Travel_Company.pages.add_controller;
using Travel_Company.pages.booking_page;
using Travel_Company.pages.controller;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for FileDetails.xaml
    /// </summary>
    public partial class FileDetails : UserControl
    {
        private AviationController avCtr;
        private TransportationController transportCtrl;
        private ServicesController servicesCtrl;
        private HotelCruiseController hotelCruiseCtrl;
        private RoomListCtr roomListCtr;
        private TasksCtr tasksCtr;

        private AddFileCtr addFileCtr;
        private PopupWindow popWin;

        private AddBookingCtr addBookingCtr;

        public FileDetails()
        {
            InitializeComponent();

            //bookDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            setFiles();
            setProgrames();
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookings();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookings();
        }

        private void setProgrames()
        {
            progCombo.DataContext = CommonMethods.getPrograms().DefaultView;
        }

        public void setFiles()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                filesListBox.DataContext = CommonMethods.getFiles().DefaultView;

                if (filesListBox.Items.Count > 0)
                {
                    filesContainerDetailsGrid.Visibility = Visibility.Visible;
                    filesListBox.SelectedIndex = 0;
                }
                else
                {
                    filesContainerDetailsGrid.Visibility = Visibility.Collapsed;
                }
                
            }), DispatcherPriority.Background);
        }

        private void setBookings()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                int fileId = -1, progId = -1, bookStatus = -1;
                bool fdate=false, tdate=false;
                DateTime ffdate, totodate;
                if (filesListBox.SelectedIndex > -1)
                {
                    fileId = (int)filesListBox.SelectedValue;
                }

                if (progCombo.SelectedIndex > -1)
                {
                    progId = (int)progCombo.SelectedValue;
                }

                if (bookStatusCombo.SelectedIndex > -1)
                {
                    bookStatus = bookStatusCombo.SelectedIndex;
                }

                if (fromDate.SelectedDate.HasValue)
                {
                    fdate = true;
                    ffdate = fromDate.SelectedDate.Value;
                }
                else
                {
                    ffdate = new DateTime();
                }

                if (toDate.SelectedDate.HasValue)
                {
                    tdate = true;
                    totodate = fromDate.SelectedDate.Value;
                }
                else
                {
                    totodate = new DateTime();
                }

                bookingsListBox.DataContext = DBFilter.filterBookings(fileId,  -1, 
                    bookStatus, fdate, tdate, ffdate, totodate
                    ).DefaultView;

                if (bookingsListBox.Items.Count == 0)
                {
                    bookingContainerGrid.Visibility = Visibility.Collapsed;
                }
                else
                {
                    bookingContainerGrid.Visibility = Visibility.Visible;
                    bookingsListBox.SelectedIndex = 0;
                }
            }), DispatcherPriority.Background);
        }

        private void setBookingDetails()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    actGrid.Children.RemoveAt(0);
                }catch(Exception) { }
                switch (actvListbox.SelectedIndex)
                {
                    case 0:
                        avCtr = new AviationController(
                            bookValue:Convert.ToInt32(bookingsListBox.SelectedValue));
                        actGrid.Children.Add(avCtr);
                        break;
                    case 1:
                        transportCtrl = new TransportationController(
                            bookValue:Convert.ToInt32(bookingsListBox.SelectedValue));
                        actGrid.Children.Add(transportCtrl);
                        break;
                    case 2:
                        servicesCtrl = new ServicesController(
                            bookValue:Convert.ToInt32(bookingsListBox.SelectedValue));
                        actGrid.Children.Add(servicesCtrl);
                        break;
                    case 3:
                        hotelCruiseCtrl = new HotelCruiseController(
                            bookValue:Convert.ToInt32(bookingsListBox.SelectedValue));
                        actGrid.Children.Add(hotelCruiseCtrl);
                        break;
                    case 4:
                        roomListCtr = new RoomListCtr(
                            bookValue:Convert.ToInt32(bookingsListBox.SelectedValue));
                        actGrid.Children.Add(roomListCtr);
                        break;
                    case 5:
                        tasksCtr = new TasksCtr(bookValue:Convert.ToInt32(bookingsListBox.SelectedValue));
                        actGrid.Children.Add(tasksCtr);
                        break;
                }
            }), DispatcherPriority.Background);
        }

        private void FilesListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (filesListBox.SelectedIndex > -1)
            {
                setBookings();
            }
        }

        private void BookingsListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (bookingsListBox.SelectedIndex > -1)
            {
                actvListbox.SelectedIndex = -1;
                actvListbox.SelectedIndex = 0;
            }
        }

        private void activity_tabcontrol_selection_change(object sender, SelectionChangedEventArgs e)
        {
            setBookingDetails();
        }

        private void add_file_btn_click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addFileCtr = new AddFileCtr(popWin);
            popWin.popupContainer.Children.Add(addFileCtr);
            popWin.ShowDialog();
            setFiles();
            (sender as Border).IsEnabled = true;
        }

        private void FilesListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            popWin = new PopupWindow();
            addFileCtr = new AddFileCtr(popWin, (int)filesListBox.SelectedValue);
            popWin.popupContainer.Children.Add(addFileCtr);
            popWin.ShowDialog();
            int index = filesListBox.SelectedIndex;
            setFiles();
            filesListBox.SelectedIndex = index;
        }


        private void new_booking_btn_click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addBookingCtr = new AddBookingCtr(popWin, -1, (int)filesListBox.SelectedIndex, 
                (int)progCombo.SelectedIndex);
            popWin.popupContainer.Children.Add(addBookingCtr);
            popWin.ShowDialog();
            setBookings();
            (sender as Border).IsEnabled = true;
        }
        private void BookingsListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            popWin = new PopupWindow();
            addBookingCtr = new AddBookingCtr(popWin, (int)bookingsListBox.SelectedValue, 
                (int)filesListBox.SelectedIndex, (int)progCombo.SelectedIndex);
            popWin.popupContainer.Children.Add(addBookingCtr);
            popWin.ShowDialog();
            int index = bookingsListBox.SelectedIndex;
            setBookings();
            bookingsListBox.SelectedIndex = index;
        }

       

        
    }
}
