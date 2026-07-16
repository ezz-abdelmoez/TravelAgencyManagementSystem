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
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using Travel_Company.pages.accountings;
using DataVis = System.Windows.Forms.DataVisualization;

namespace Travel_Company.pages.analysis
{
    /// <summary>
    /// Interaction logic for AnalysisCtr.xaml
    /// </summary>
    public partial class AnalysisCtr : UserControl
    {
        private double av = 0,
            avCost = 0, avPaid=0,
            transport = 0,
            transportCost = 0, transportPaid=0,
            service = 0,
            serviceCost = 0, servicePaid=0,
            hotel = 0,
            hotelCost = 0, hotelPaid=0,
            room = 0,
            roomCost = 0, roomPaid=0,
            prog = 0,
            progCost = 0, progPaid=0,
            totCost=0, totSale = 0, profit=0, totPaid=0;
        private string qAv = "", qTransport="", qService="", qHotel="", qRoom="", qProg="";
        private SafeCtr safeCtr;


        public AnalysisCtr(SafeCtr safeCtr)
        {
            InitializeComponent();

            this.safeCtr = safeCtr;
            chart1.Series[0].BorderWidth = 4;
            fromDate.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        }

        public void setUpAll()
        {
            chart1.Series[0].Points.Clear();


            totSale = 0;
            totCost = 0;
            totPaid = 0;
            profit = 0;

            

            setUpAviationSales();
            setUpTransportSales();
            setUpServiceSales();
            setUpHotelSales();
            setUpRoomListSales();
            setUpProgSales();
        }

        private void setUpAviationSales()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                qAv = "";
                if (fromDate.Text.Length > 0 && toDate.Text.Length > 0)
                {
                    qAv += $" WHERE av_t_date BETWEEN {fromDate.SelectedDate.Value.ToOADate()} AND " +
                             $"{toDate.SelectedDate.Value.ToOADate()} AND booking_deleted=0 ";
                }else if (fromDate.Text.Length > 0)
                {
                    qAv += $" WHERE av_t_date >= {fromDate.SelectedDate.Value.ToOADate()} AND booking_deleted=0  ";
                }else if (toDate.Text.Length > 0)
                {
                    qAv += $" WHERE av_t_date <= {toDate.SelectedDate.Value.ToOADate()} AND booking_deleted=0  ";
                }
                av = 0;
                avCost = 0;
                avPaid = 0;
                BookingAccounting.avTable = new DataTable();
                BookingAccounting.avTable = AccountingQueries.getAviationAccounts(qAv);
                foreach (DataRow row in BookingAccounting.avTable.Rows)
                {
                    try
                    {
                        av += Convert.ToDouble(row["total_sale"]);
                    }catch{}
                    try
                    {
                        avCost += Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try
                    {
                        avPaid += Convert.ToDouble(row["total_paid"]);
                    }catch{}
                    
                }

                chart1.Series[0].Points.Add(av).AxisLabel = LocalizedLangs.Instance["aviation"]
                                                            + "\n" + av;
                // chart1.Series[0].Points.Add(av).AxisLabel = LocalizedLangs.Instance["aviation"]
                //                                             + "\n" + avPaid;
                totSale += av;
                totCost += avCost;
                totPaid += avPaid;

                tot_saleTB.Text = totSale.ToString();
                totcostTB.Text = totCost.ToString();
                tot_paid.Text = totPaid.ToString();
                tot_profitTB.Text = (totPaid - totCost).ToString();

            }), DispatcherPriority.Background);
        }

        private void setUpTransportSales()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                qTransport = "";
                if (fromDate.Text.Length > 0 && toDate.Text.Length > 0)
                {
                    qTransport += $" WHERE transport_t_date BETWEEN {fromDate.SelectedDate.Value.ToOADate()} AND " +
                           $"{toDate.SelectedDate.Value.ToOADate()} ";
                }else if (fromDate.Text.Length > 0)
                {
                    qTransport += $" WHERE transport_t_date >= {fromDate.SelectedDate.Value.ToOADate()} ";
                }else if (toDate.Text.Length > 0)
                {
                    qTransport += $" WHERE transport_t_date <= {toDate.SelectedDate.Value.ToOADate()} ";
                }

                transport = 0;
                transportCost = 0;
                transportPaid = 0;
                BookingAccounting.transportTable = new DataTable();
                BookingAccounting.transportTable = AccountingQueries.getTransportAccounts(qTransport);
                foreach (DataRow row in BookingAccounting.transportTable.Rows)
                {
                    try
                    {
                        transport += Convert.ToDouble(row["total_sale"]);
                    }catch{}
                    try
                    {
                        transportCost += Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try
                    {
                        transportPaid += Convert.ToDouble(row["total_paid"]);
                    }catch{}
                }

                chart1.Series[0].Points.Add(transport).AxisLabel = LocalizedLangs.Instance["transport"]
                                                                   + "\n" + transport;
                // chart1.Series[0].Points.Add(transport).AxisLabel = LocalizedLangs.Instance["transport"]
                //                                                    + "\n" + transportPaid;
                totSale += transport;
                totCost += transportCost;
                totPaid += transportPaid;

                tot_saleTB.Text = totSale.ToString();
                totcostTB.Text = totCost.ToString();
                tot_paid.Text = totPaid.ToString();
                tot_profitTB.Text = (totPaid - totCost).ToString();
            }), DispatcherPriority.Background);
        }

        private void setUpServiceSales()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {

                qService = "";
                if (fromDate.Text.Length > 0 && toDate.Text.Length > 0)
                {
                    qService += $" WHERE service_t_date BETWEEN {fromDate.SelectedDate.Value.ToOADate()} AND " +
                                  $"{toDate.SelectedDate.Value.ToOADate()} ";
                }else if (fromDate.Text.Length > 0)
                {
                    qService += $" WHERE service_t_date >= {fromDate.SelectedDate.Value.ToOADate()} ";
                }else if (toDate.Text.Length > 0)
                {
                    qService += $" WHERE service_t_date <= {toDate.SelectedDate.Value.ToOADate()} ";
                }

                service = 0;
                serviceCost = 0;
                servicePaid = 0;
                BookingAccounting.serviceTable = new DataTable();
                BookingAccounting.serviceTable = AccountingQueries.getServicesAccounts(qService);
                foreach (DataRow row in BookingAccounting.serviceTable.Rows)
                {
                    try
                    {
                        service += Convert.ToDouble(row["total_sale"]);
                    }catch{}
                    try
                    {
                        serviceCost += Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try
                    {
                        serviceCost += Convert.ToDouble(row["total_paid"]);
                    }catch{}
                    
                    
                }

                chart1.Series[0].Points.Add(service).AxisLabel = LocalizedLangs.Instance["services"]
                                                                 + "\n" + service;
                // chart1.Series[0].Points.Add(servicePaid).AxisLabel = LocalizedLangs.Instance["paid"]
                //                                                  + "\n" + servicePaid;
                totSale += service;
                totCost += serviceCost;
                totPaid += servicePaid;

                tot_saleTB.Text = totSale.ToString();
                totcostTB.Text = totCost.ToString();
                tot_profitTB.Text = (totPaid - totCost).ToString();
            }), DispatcherPriority.Background);
        }

        private void setUpHotelSales()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                qHotel = "";
                if (fromDate.Text.Length > 0 && toDate.Text.Length > 0)
                {
                    qHotel += $" WHERE hotel_t_date BETWEEN {fromDate.SelectedDate.Value.ToOADate()} AND " +
                              $"{toDate.SelectedDate.Value.ToOADate()} ";
                }else if (fromDate.Text.Length > 0)
                {
                    qHotel += $" WHERE hotel_t_date >= {fromDate.SelectedDate.Value.ToOADate()} ";
                }else if (toDate.Text.Length > 0)
                {
                    qHotel += $" WHERE hotel_t_date <= {toDate.SelectedDate.Value.ToOADate()} ";
                }

                hotel = 0;
                hotelCost = 0;
                hotelPaid = 0;
                BookingAccounting.hotelTable = new DataTable();
                BookingAccounting.hotelTable = AccountingQueries.getHotelCruiseAccounts(qHotel);
                foreach (DataRow row in BookingAccounting.hotelTable.Rows)
                {
                    try
                    {
                        hotel += Convert.ToDouble(row["total_sale"]);
                    }catch{}
                    try
                    {
                        hotelCost += Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try
                    {
                        hotelPaid += Convert.ToDouble(row["total_paid"]);
                    }catch{}
                    
                    
                }

                chart1.Series[0].Points.Add(hotel).AxisLabel = LocalizedLangs.Instance["hotel_cruise"]
                                                               + "\n" + hotel;
                // chart1.Series[0].Points.Add(hotelPaid).AxisLabel = LocalizedLangs.Instance["paid"]
                //                                                + "\n" + hotelPaid;
                totSale += hotel;
                totCost += hotelCost;
                totPaid += hotelPaid;

                tot_saleTB.Text = totSale.ToString();
                totcostTB.Text = totCost.ToString();
                tot_paid.Text = totPaid.ToString();
                tot_profitTB.Text = (totPaid - totCost).ToString();

            }), DispatcherPriority.Background);
        }

        private void setUpRoomListSales()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                qRoom = "";
                if (fromDate.Text.Length > 0 && toDate.Text.Length > 0)
                {
                    qRoom += $" WHERE room_t_date BETWEEN {fromDate.SelectedDate.Value.ToOADate()} AND " +
                             $"{toDate.SelectedDate.Value.ToOADate()} ";
                }else if (fromDate.Text.Length > 0)
                {
                    qRoom += $" WHERE room_t_date >= {fromDate.SelectedDate.Value.ToOADate()} ";
                }else if (toDate.Text.Length > 0)
                {
                    qRoom += $" WHERE room_t_date <= {toDate.SelectedDate.Value.ToOADate()} ";
                }

                room = 0;
                roomCost = 0;
                roomPaid = 0;
                BookingAccounting.roomTable = new DataTable();
                BookingAccounting.roomTable = AccountingQueries.getRoomListAccounts(qRoom);
                foreach (DataRow row in BookingAccounting.roomTable.Rows)
                {
                    try
                    {
                        room += Convert.ToDouble(row["total_sale"]);
                    }catch{}
                    try
                    {
                        roomCost += Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try
                    {
                        roomPaid += Convert.ToDouble(row["total_paid"]);
                    }catch{}
                    
                    
                }

                chart1.Series[0].Points.Add(room).AxisLabel = LocalizedLangs.Instance["roomlist"]
                                                              + "\n" + room;
                // chart1.Series[0].Points.Add(roomPaid).AxisLabel = LocalizedLangs.Instance["paid"]
                //                                               + "\n" + roomPaid;
                totSale += room;
                totCost += roomCost;
                totPaid += roomPaid;
                tot_saleTB.Text = totSale.ToString();
                totcostTB.Text = totCost.ToString();
                tot_profitTB.Text = (totPaid - totCost).ToString();

            }), DispatcherPriority.Background);
        }

        private void setUpProgSales()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                qProg = "";
                if (fromDate.Text.Length > 0 && toDate.Text.Length > 0)
                {
                    qProg += $" WHERE booking_date BETWEEN {fromDate.SelectedDate.Value.ToOADate()} AND booking_status=0 " +
                             $"{toDate.SelectedDate.Value.ToOADate()} ";
                }else if (fromDate.Text.Length > 0)
                {
                    qProg += $" WHERE booking_date >= {fromDate.SelectedDate.Value.ToOADate()} AND booking_status=0 ";
                }else if (toDate.Text.Length > 0)
                {
                    qProg += $" WHERE booking_date <= {toDate.SelectedDate.Value.ToOADate()} AND booking_status=0 ";
                }
                else
                {
                    qProg += $" WHERE booking_status=0 ";
                }

                


                if (fromDate.SelectedDate.HasValue)
                {
                    MyHelper.fdate = true;
                    MyHelper.fromDateTime = fromDate.SelectedDate.Value;
                }
                else
                {
                    MyHelper.fdate = false;
                    MyHelper.fromDateTime = new DateTime();
                }

                if (toDate.SelectedDate.HasValue)
                {
                    MyHelper.tdate = true;
                    MyHelper.toDateTime = toDate.SelectedDate.Value;
                }
                else
                {
                    MyHelper.tdate = false;
                    MyHelper.toDateTime = new DateTime();
                }

                prog = 0;
                progCost = 0;
                progPaid = 0;
                BookingAccounting.programTable = new DataTable();
                BookingAccounting.programTable = DBFilter.filterProgs(isAccounting:true, 
                    fdate:MyHelper.fdate, tdate:MyHelper.tdate, fromDate:MyHelper.fromDateTime, 
                    toDate:MyHelper.toDateTime);
                // BookingAccounting.programTable = CommonMethods.getBookings(qProg);
                foreach (DataRow row in BookingAccounting.programTable.Rows)
                {
                    try
                    {
                        prog += Convert.ToDouble(row["tot_sale"]);
                    }catch{}
                    try
                    {
                        progCost += Convert.ToDouble(row["tot_buy"]);
                    }catch{}
                    try
                    {
                        progPaid += Convert.ToDouble(row["tot_paid"]);
                    }catch{}
                }

                chart1.Series[0].Points.Add(prog).AxisLabel = LocalizedLangs.Instance["program"]
                                                                  + "\n" + prog;
                // chart1.Series[0].Points.Add(progPaid).AxisLabel = LocalizedLangs.Instance["program"]
                //                                               + "\n" + progPaid;
                totSale += prog;
                totCost += progCost;
                totPaid += progPaid;
                tot_saleTB.Text = totSale.ToString();
                totcostTB.Text = totCost.ToString();
                tot_profitTB.Text = (totPaid - totCost).ToString();

            }), DispatcherPriority.Background);
        }


        private void ChartType_Click(object sender, RoutedEventArgs e)
        {
            switch (((RadioButton)sender).Name)
            {
                case "ColRadio":
                    chart1.Series[0].ChartType = DataVis.Charting.SeriesChartType.Column;
                    break;
                case "BarRadio":
                    chart1.Series[0].ChartType = DataVis.Charting.SeriesChartType.Bar;
                    break;
                case "PieRadio":
                    chart1.Series[0].ChartType = DataVis.Charting.SeriesChartType.Pie;
                    break;
                case "LineRadio":
                    chart1.Series[0].ChartType = DataVis.Charting.SeriesChartType.Line;
                    break;
            }
        }

        //private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        //{
        //    chart1.Series[0].Points.Clear();

        //    foreach (var point in dataTextbox.Text.Split(new[]{"\r\n", "\r", "\n"}, StringSplitOptions.None))
        //    {
        //        var info = point.Split(new[]{","}, StringSplitOptions.None);
        //        var label = info[0];
        //        var value = double.Parse(info[1]);

        //        chart1.Series[0].Points.Add(value).AxisLabel = label;
        //    }
        //}
        private void refresh_md(object sender, MouseButtonEventArgs e)
        {
            safeCtr.analysisCtr = null;
            safeCtr.showPage(5);
        }

        private void FromDate_OnSelectedDateChanged(object sender, TextChangedEventArgs e)
        {
            setUpAll();
        }

        
    }
}
