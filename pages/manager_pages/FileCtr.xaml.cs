using System;
using System.Collections.Generic;
using System.Data;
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
using Travel_Company.pages.add_controller;
using Travel_Company.pages.booking_page;
using Travel_Company.pages.controller;
using Travel_Company.reports;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for FileCtr.xaml
    /// </summary>
    public partial class FileCtr : UserControl
    {
        private PopupWindow popWin;
        private AddBookingCtr addBookingCtr;

        private TrProgCtr trProgCtr;

        private RoomListCtr roomListCtr;
        private AviationController aviationCtr;
        private TransportationController transportCtrl;
        private ServicesController servicesCtrl;
        private HotelCruiseController hotelCruiseCtrl;
        private TasksCtr tasksCtr;
        private BookingCtr bookingCtr;

        
        double totAv=0, totTrans=0, totService=0, totHotel=0, totRoomList, total=0;

        public FileCtr(BookingCtr bookingCtr)
        {
            InitializeComponent();
            this.bookingCtr = bookingCtr;

            setProgsAndFiles();
        }


        private void setFileDetails()
        {
            Dispatcher.BeginInvoke(new Action(()=>
            {
                DataRowView row = bookingCombo.SelectedItem as DataRowView;
                //progNameTB.Text = row["prog_name"].ToString();
                
                //statusTB.Text = row["booking_status"].ToString();
                //notesTB.Text = row["booking_notes"].ToString();
                //agentNameTB.Text = row["file_agent_name"].ToString();

                total = 0;

                //getTotalAviation();
                //getTotalTransport();
                //getTotalService();
                //getTotalHotelCruise();
                //getTotalRoomlist();

            }), DispatcherPriority.Background);
        }

        //public void getTotalAviation()
        //{
        //    Dispatcher.BeginInvoke(new Action(() =>
        //    {
        //        CommonMethods.pubTable = DBFilter.filterAviation(
        //            bookId: Convert.ToInt32(bookingCombo.SelectedValue), 
        //            isAccounting:true, isAll:true
        //            );;

        //        try
        //        {
        //            totAv = 0;
        //            foreach (DataRow row in CommonMethods.pubTable.Rows)
        //            {
        //                totAv += Convert.ToDouble(row["av_cost"]);
        //            }
        //        }
        //        catch (Exception)
        //        {
        //        }

        //        totalAvTB.Text = totAv.ToString();
        //        total += totAv;
        //        totalPayTB.Text = total.ToString();
        //    }), DispatcherPriority.Background);
        //}

        //public void getTotalTransport()
        //{
        //    Dispatcher.BeginInvoke(new Action(() =>
        //    {
        //        CommonMethods.pubTable =
        //            CommonMethods.getTransports(
        //                $" WHERE transport_booking_id={bookingCombo.SelectedValue} ");

        //        try
        //        {
        //            totTrans = 0;
        //            foreach (DataRow row in CommonMethods.pubTable.Rows)
        //            {
        //                totTrans += Convert.ToDouble(row["transport_cost"]);
        //            }
        //        }catch(Exception){}

        //        totalTransTB.Text = totTrans.ToString();
        //        total += totTrans;
        //        totalPayTB.Text = total.ToString();
        //    }), DispatcherPriority.Background);
        //}

        //public void getTotalService()
        //{
        //    Dispatcher.BeginInvoke(new Action(() =>
        //    {
        //        CommonMethods.pubTable =
        //            CommonMethods.getServices(
        //                $" WHERE service_booking_id={bookingCombo.SelectedValue} ");

        //        try
        //        {
        //            totService = 0;
        //            foreach (DataRow row in CommonMethods.pubTable.Rows)
        //            {
        //                totService += Convert.ToDouble(row["service_cost"]);
        //            }
        //        }catch (Exception) { }

        //    totalServiceTB.Text = totService.ToString();
        //        total += totService;
        //        totalPayTB.Text = total.ToString();
        //    }), DispatcherPriority.Background);
        //}

        //public void getTotalHotelCruise()
        //{
        //    Dispatcher.BeginInvoke(new Action(() =>
        //    {
        //        CommonMethods.pubTable =
        //            CommonMethods.getHotelCruise(
        //                $" WHERE hotel_booking_id={bookingCombo.SelectedValue} ");

        //        try
        //        {
        //            totHotel = 0;
        //            foreach (DataRow row in CommonMethods.pubTable.Rows)
        //            {
        //                totHotel += Convert.ToDouble(row["hotel_night_cost"])
        //                            * Convert.ToDouble(row["hotel_nights"]);
        //            }
        //        }
        //        catch (Exception) { }

        //        totalHotelTB.Text = totHotel.ToString();
        //        total += totHotel;
        //        totalPayTB.Text = total.ToString();
        //    }), DispatcherPriority.Background);
        //}

        //public void getTotalRoomlist()
        //{
        //    Dispatcher.BeginInvoke(new Action(() =>
        //    {
        //        CommonMethods.pubTable =
        //            CommonMethods.getRoomlist(
        //                $" WHERE room_booking_id={bookingCombo.SelectedValue} ");
        //        double sgltot = 0, dbltot = 0, trptot = 0;
        //        try
        //        {
                    
        //            totRoomList = 0;
        //            foreach (DataRow row in CommonMethods.pubTable.Rows)
        //            {
        //                sgltot += Convert.ToDouble(row["SGL"]) * Convert.ToDouble(row["SGL_price"]);
        //                dbltot += Convert.ToDouble(row["DBL"]) * Convert.ToDouble(row["DBL_price"]);
        //                trptot += Convert.ToDouble(row["TPL"]) * Convert.ToDouble(row["TPL_price"]);
        //            }
        //        }
        //        catch (Exception) { }

        //        sglTb.Text = sgltot.ToString();
        //        dbltb.Text = dbltot.ToString();
        //        tpltb.Text = trptot.ToString();

        //        total += sgltot+dbltot+trptot;

        //        totalPayTB.Text = total.ToString();
        //    }), DispatcherPriority.Background);
        //}

        private void setProgsAndFiles()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                progCombo.DataContext = CommonMethods.getPrograms();
                fileCombo.DataContext = CommonMethods.getFiles();
            }));
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookings();
        }

        private void BookingCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (bookingCombo.SelectedIndex == -1)
            {
                printBorder.Visibility = Visibility.Collapsed;
                // displayGrid.Visibility = Visibility.Collapsed;
                // actvListbox.Visibility = Visibility.Collapsed;
                mainGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                setFileDetails();
                actvListbox.SelectedIndex = 0;
                printBorder.Visibility = Visibility.Visible;
                // displayGrid.Visibility = Visibility.Visible;
                // actvListbox.Visibility = Visibility.Visible;
                mainGrid.Visibility = Visibility.Visible;
            }

        }

        private void ActvListbox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshTables();
        }

        public void refreshTables()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    displayGrid.Children.RemoveAt(0);
                }catch(Exception) {}

                switch (actvListbox.SelectedIndex)
                {
                    case 0:
                        trProgCtr = new TrProgCtr(bookValue:Convert.ToInt32(bookingCombo.SelectedValue));
                        displayGrid.Children.Add(trProgCtr);
                        break;
                    case 1:
                        aviationCtr = new AviationController(bookValue:Convert.ToInt32(bookingCombo.SelectedValue));
                        displayGrid.Children.Add(aviationCtr);
                        break;
                    case 2:
                        transportCtrl = new TransportationController(bookValue:Convert.ToInt32(bookingCombo.SelectedValue));
                        displayGrid.Children.Add(transportCtrl);
                        break;
                    case 3:
                        servicesCtrl = new ServicesController(bookValue:Convert.ToInt32(bookingCombo.SelectedValue));
                        displayGrid.Children.Add(servicesCtrl);
                        break;
                    case 4:
                        hotelCruiseCtrl = new HotelCruiseController(bookValue:Convert.ToInt32(bookingCombo.SelectedValue));
                        displayGrid.Children.Add(hotelCruiseCtrl);
                        break;
                    case 5:
                        roomListCtr = new RoomListCtr(Convert.ToInt32(bookingCombo.SelectedValue));
                        displayGrid.Children.Add(roomListCtr);
                        break;
                    case 6:
                        tasksCtr = new TasksCtr(bookValue:Convert.ToInt32(bookingCombo.SelectedValue));
                        displayGrid.Children.Add(tasksCtr);
                        break;
                }
                
            }));

            
        }

        private void setBookings()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                int fileId, progId;
                if (progCombo.SelectedIndex > -1) progId = (int)progCombo.SelectedValue;
                else progId = -1;

                if (fileCombo.SelectedIndex > -1) fileId = (int)fileCombo.SelectedValue;
                else fileId = -1;

                bookingCombo.DataContext = DBFilter.filterBookings(fileId,  -1,
                    openclose_combo.SelectedIndex).DefaultView;
                bookingCombo.SelectedIndex = 0;
                //if (bookingCombo.SelectedIndex == -1)
                //{
                //    printBorder.Visibility = Visibility.Collapsed;
                //    displayGrid.Visibility = Visibility.Collapsed;
                //    actvListbox.Visibility = Visibility.Collapsed;
                //}
                //else
                //{
                //    printBorder.Visibility = Visibility.Visible;
                //    displayGrid.Visibility = Visibility.Visible;
                //    actvListbox.Visibility = Visibility.Visible;
                //}
            }));
        }

        private void view_file_details_click(object sender, RoutedEventArgs e)
        {
            if (bookingCombo.SelectedIndex == -1) return;
            popWin = new PopupWindow();
            addBookingCtr = new AddBookingCtr(popWin, Convert.ToInt32(bookingCombo.SelectedValue), 0, 0);
            popWin.popupContainer.Children.Add(addBookingCtr);
            popWin.ShowDialog();
            setProgsAndFiles();
            setBookings();
        }

        private ReportsWindow reportsWindow;
        private void print_arrival_report_md(object sender, MouseButtonEventArgs e)
        {
            if (bookingCombo.SelectedIndex == -1) return;
            try
            {
                reportsWindow = new ReportsWindow("book", CommonMethods.pubTable,
                    Convert.ToInt32(bookingCombo.SelectedValue));
                reportsWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void refresh_md(object sender, MouseButtonEventArgs e)
        {
            bookingCtr.fileCtr = null;
            bookingCtr.showPage(2);
        }
    }
}
