using CrystalDecisions.CrystalReports.Engine;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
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
using System.Windows.Shapes;
using System.Windows.Threading;
using CrystalDecisions.Shared;
using Travel_Company.classses;
using Travel_Company.data_sets;
using Travel_Company.DataSet1TableAdapters;
using System.Net;
using Travel_Company.reports.accounts;

namespace Travel_Company.reports
{
    /// <summary>
    /// Interaction logic for ReportsWindow.xaml
    /// </summary>
    public partial class ReportsWindow : Window
    {
        private ActiveTaskCrystalReport activeTaskCrystalReport;
        private TransportCrt transportCrt;
        private ServiceCryReport serviceCryReport;
        private HotelCryReport hotecryReport;
        private RoomListCryReport roomListCryReport;
        private AviationCryReport aviationCryReport;

        private BookingCryReport bookingCryReport;

        private BookReport bookReport;

        private string printType;
        private DataTable dataTable;
        private int bookId;

        public ReportsWindow(string printType = "", DataTable dataTable = null, int bookId = 0)
        {
            InitializeComponent();
            this.printType = printType;
            this.dataTable = dataTable;
            this.bookId = bookId;
            
            
        }

        private void ReportsWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            switch (printType)
            {
                case "av":
                    setAvReport(dataTable);
                    break;
                case "tasks":
                    setActiveTasks(dataTable);
                    break;
                case "transport":
                    setTransportReport(dataTable);
                    break;
                case "service":
                    setServiceReport(dataTable);
                    break;
                case "hotel":
                    setHotelReport(dataTable);
                    break;
                case "roomlist":
                    setRoomListReport(dataTable);
                    break;
                case "book":
                    setArrivalReport(bookId);
                    break;
                case "account_book":
                    //setBookAccountReport();
                    break;
            }
        }

        public void setBookAccountReport(int bookId=8, 
            double progCost=0, double progSale=0, 
            double progProfit=0, string progStatus="", 
            int avQty=0, double avCost=0, double avSale=0, double avPaid=0, double avRemain=0, 
            int transportQty=0, double transportCost=0, double transportSale=0, double transportPaid=0, double transportRemain=0, 
            int serviceQty=0, double serviceCost=0, double serviceSale=0, double servicePaid=0, double serviceRemain=0, 
            int hotelNights=0, double hotelCost=0, double hotelSale=0, double hotelPaid=0, double hotelRemain=0, 
            int roomRooms=0, double roomCost=0, double roomSale=0, double roomPaid=0, double roomRemain=0,
            double totalCost=0, double totalSale=0, double totalProfit=0
            )
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                reportViewer1.Owner = this;
                
                bookReport = 
                    new BookReport();

                CommonMethods.pubTable = 
                    CommonMethods.getBookings($" where booking_id={bookId} ");

                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    if (Convert.ToInt32(row["booking_status"]) == 0)
                    {
                        row["booking_status_text"] = "OPN";
                    }else if (Convert.ToInt32(row["booking_status"]) == 1)
                    {
                        row["booking_status_text"] = "CLOSED";
                    }else if (Convert.ToInt32(row["booking_status"]) == 2)
                    {
                        row["booking_status_text"] = "HOLD";
                    }
                }

                bookReport.Database.Tables["Bookings"]
                    .SetDataSource(CommonMethods.pubTable);

                bookReport.Database.Tables["Programes"]
                    .SetDataSource(CommonMethods
                        .getPrograms());

                bookReport.SetParameterValue("prog_cost", progCost);
                bookReport.SetParameterValue("prog_sale", progSale);
                bookReport.SetParameterValue("prog_profit", progProfit);
                bookReport.SetParameterValue("prog_paid", progStatus);


                bookReport.SetParameterValue("av_qty", avQty);
                bookReport.SetParameterValue("av_cost", avCost);
                bookReport.SetParameterValue("av_sale", avSale);
                bookReport.SetParameterValue("av_paid", avPaid);
                bookReport.SetParameterValue("av_remain", avRemain);

                bookReport.SetParameterValue("transport_qty", transportQty);
                bookReport.SetParameterValue("transport_cost", transportCost);
                bookReport.SetParameterValue("transport_sale", transportSale);
                bookReport.SetParameterValue("transport_paid", transportPaid);
                bookReport.SetParameterValue("transport_remain", transportRemain);

                bookReport.SetParameterValue("service_qty", serviceQty);
                bookReport.SetParameterValue("service_cost", serviceCost);
                bookReport.SetParameterValue("service_sale", serviceSale);
                bookReport.SetParameterValue("service_paid", servicePaid);
                bookReport.SetParameterValue("service_remain", serviceRemain);

                bookReport.SetParameterValue("hotel_nights", hotelNights);
                bookReport.SetParameterValue("hotel_cost", hotelCost);
                bookReport.SetParameterValue("hotel_sale", hotelSale);
                bookReport.SetParameterValue("hotel_paid", hotelPaid);
                bookReport.SetParameterValue("hotel_remain", hotelRemain);

                bookReport.SetParameterValue("room_rooms", roomRooms);
                bookReport.SetParameterValue("room_cost", roomCost);
                bookReport.SetParameterValue("room_sale", roomSale);
                bookReport.SetParameterValue("room_paid", roomPaid);
                bookReport.SetParameterValue("room_remain", roomRemain);


                bookReport.SetParameterValue("total_cost", totalCost);
                bookReport.SetParameterValue("total_sale", totalSale);
                bookReport.SetParameterValue("total_profit", totalProfit);


                reportViewer1.ViewerCore.ReportSource = bookReport;

            }), DispatcherPriority.Background);

        }


        public void setActiveTasks(DataTable tasksTable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                reportViewer1.Owner = this;
                
                activeTaskCrystalReport = 
                    new ActiveTaskCrystalReport();

                activeTaskCrystalReport.Database.Tables["Tasks"]
                    .SetDataSource(tasksTable);

                activeTaskCrystalReport.Database.Tables["Contacts"]
                    .SetDataSource(CommonMethods
                        .getContacts());

                


                activeTaskCrystalReport.SetParameterValue("title", "All Tasks");

                reportViewer1.ViewerCore.ReportSource = activeTaskCrystalReport;

            }), DispatcherPriority.Background);

        }

        public void setTransportReport(DataTable tasksTable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                reportViewer1.Owner = this;
                
                transportCrt = 
                    new TransportCrt();

                transportCrt.Database.Tables["Transport"]
                    .SetDataSource(tasksTable);

                transportCrt.Database.Tables["Bookings"]
                    .SetDataSource(CommonMethods
                        .getBookings());


                reportViewer1.ViewerCore.ReportSource = transportCrt;

            }), DispatcherPriority.Background);

        }

        public void setServiceReport(DataTable tasksTable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                reportViewer1.Owner = this;
                
                serviceCryReport = new ServiceCryReport();

                serviceCryReport.Database.Tables["Service"]
                    .SetDataSource(tasksTable);

                serviceCryReport.Database.Tables["Bookings"]
                    .SetDataSource(CommonMethods
                        .getBookings());


                reportViewer1.ViewerCore.ReportSource = serviceCryReport;

            }), DispatcherPriority.Background);

        }

        public void setHotelReport(DataTable tasksTable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                reportViewer1.Owner = this;

                hotecryReport = new HotelCryReport();

                hotecryReport.Database.Tables["HotelCrusis"]
                    .SetDataSource(tasksTable);

                hotecryReport.Database.Tables["Bookings"]
                    .SetDataSource(CommonMethods
                        .getBookings());


                reportViewer1.ViewerCore.ReportSource = hotecryReport;

            }), DispatcherPriority.Background);

        }

        public void setRoomListReport(DataTable tasksTable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                reportViewer1.Owner = this;

                roomListCryReport = new RoomListCryReport();

                roomListCryReport.Database.Tables["RoomList"]
                    .SetDataSource(tasksTable);

                roomListCryReport.Database.Tables["Bookings"]
                    .SetDataSource(CommonMethods
                        .getBookings());


                reportViewer1.ViewerCore.ReportSource = roomListCryReport;

            }), DispatcherPriority.Background);

        }

        public void setAvReport(DataTable tasksTable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                reportViewer1.Owner = this;

                aviationCryReport = new AviationCryReport();

                aviationCryReport.Database.Tables["Bookings"]
                    .SetDataSource(CommonMethods.getBookings());

                aviationCryReport.Database.Tables["Aviation"]
                    .SetDataSource(tasksTable);


                reportViewer1.ViewerCore.ReportSource = aviationCryReport;

            }), DispatcherPriority.Background);

        }

        public void setArrivalReport(int bookId)
        {
            // Dispatcher.BeginInvoke(new Action(() =>
            // {
                reportViewer1.Owner = this;

                bookingCryReport = new BookingCryReport();

                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = 
                    CommonMethods.getBookings($" where booking_id={bookId} ");

                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    if (Convert.ToInt32(row["booking_status"]) == 0)
                    {
                        row["booking_status_text"] = "OPN";
                    }else if (Convert.ToInt32(row["booking_status"]) == 1)
                    {
                        row["booking_status_text"] = "CLOSED";
                    }else if (Convert.ToInt32(row["booking_status"]) == 2)
                    {
                        row["booking_status_text"] = "HOLD";
                    }
                }

                bookingCryReport.Database.Tables["Files"]
                    .SetDataSource(CommonMethods.getFiles());

                bookingCryReport.Database.Tables["Bookings"]
                    .SetDataSource(CommonMethods.pubTable);

                bookingCryReport.Database.Tables["Programes"]
                    .SetDataSource(CommonMethods.getPrograms());

                bookingCryReport.Database.Tables[0]
                    .SetDataSource(CommonMethods.getAviations($" where av_booking_id={bookId} "
                    ));

                bookingCryReport.Database.Tables["Transport"]
                    .SetDataSource(CommonMethods.getTransports($" where transport_booking_id={bookId} "));

                bookingCryReport.Database.Tables["Service"]
                    .SetDataSource(CommonMethods.getServices($" where service_booking_id={bookId} "));

                bookingCryReport.Database.Tables["RoomList"]
                    .SetDataSource(CommonMethods.getRoomlist($" where room_booking_id={bookId} "));

                bookingCryReport.Database.Tables["HotelCrusis"]
                    .SetDataSource(CommonMethods.getHotelCruise($" where hotel_booking_id={bookId} "));

                //bookingCryReport.SetParameterValue("for_the_date", DateTime.Now.Date.ToString());

                reportViewer1.ViewerCore.ReportSource = bookingCryReport;

            // }), DispatcherPriority.Background);

        }


        
    }
}
