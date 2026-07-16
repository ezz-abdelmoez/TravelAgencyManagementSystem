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
using Travel_Company.pages.controller;
using Travel_Company.pages.manager_pages;
using Travel_Company.reports;

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for AllAccountsCtr.xaml
    /// </summary>
    public partial class BookingAccounting : UserControl
    {
        private AccountsController accountCtr = null;

        public static DataTable avTable,
            transportTable,
            serviceTable,
            hotelTable,
            programTable,
            roomTable;

        private PopupWindow popWin;

        private AviationController avCtr;
        private TransportationController transportCtr;
        private ServicesController servicesCtr;
        private HotelCruiseController hotelCtr;
        private RoomListCtr roomListCtr;
        private DayActivityCtr dayActivityCtr;

        private bool flag = false;

        public BookingAccounting(AccountsController accountCtr=null)
        {
            InitializeComponent();
            this.accountCtr = accountCtr;

            DataContext = this;

            setProgAndFiles();
            setBookingCombo();
            

            
        }

        private void setProgAndFiles()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                fileCombo.DataContext = CommonMethods.getFiles();
            }), DispatcherPriority.Background);
        }

        private void setBookingCombo()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;
        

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


                bookCombo.DataContext = DBFilter.filterBookings(MyHelper.fileId, 
                    -1, book_stat_combo.SelectedIndex, 
                    MyHelper.fdate, MyHelper.tdate, MyHelper.fromDateTime, 
                    MyHelper.toDateTime).DefaultView;
                bookCombo.SelectedIndex = 0;

            }), DispatcherPriority.Background);
        }

        public void setUpBooking()
        {
            
            if (flag)
            {
                return;
            }

            flag = true;


            MyHelper.totalCost = 0;
            MyHelper.totalSale = 0;
            MyHelper.profit = 0;
            MyHelper.paid = 0;
            MyHelper.remain = 0;

            totCost.Text = MyHelper.totalCost.ToString();
            totSale.Text = MyHelper.totalSale.ToString();
            totprofit.Text = (MyHelper.paid - MyHelper.totalCost).ToString();
            totpaid.Text = MyHelper.paid.ToString();

            // av tb
            av_qty_tb.Text = "0";
            av_paid_tb.Text = "0";
            av_remain_tb.Text = "0";
            av_tot_cost_tb.Text = "0";
            av_tot_sale_tb.Text = "0";
            av_profit_tb.Text = "0";

            // transport
            transport_profit_tb.Text = "0";
            transport_qty_tb.Text = "0";
            transport_paid_tb.Text ="0";
            transport_remain_tb.Text = "0";
            transport_tot_cost_tb.Text = "0";
            transport_tot_sale_tb.Text = "0";
            transport_profit_tb.Text = "0";

            // service
            service_profit_tb.Text = "0";
            service_qty_tb.Text = "0";
            service_paid_tb.Text = "0";
            service_remain_tb.Text = "0";
            service_tot_cost_tb.Text = "0";
            service_tot_sale_tb.Text = "0";
            service_profit_tb.Text = "0";

            // hotel 
            hotel_cruise_profit_tb.Text = "0";
            hotel_cruise_nights_tb.Text = "0";
            hotel_paid_tb.Text = "0";
            hotel_remain_tb.Text = "0";
            hotel_cruise_tot_cost_tb.Text = "0";
            hotel_cruise_tot_sale_tb.Text = "0";
            hotel_cruise_profit_tb.Text = "0";

            // roomlist
            roomlist_profit_tb.Text = "0";
            roomlist_nights_tb.Text = "0";
            sgl_tb.Text = "0";
            dbl_tb.Text = "0";
            tpl_tb.Text = "0";
            sgl_cost_tb.Text =  "0";
            dbl_cost_tb.Text =  "0";
            tpl_cost_tb.Text =  "0";
            sgl_sale_tb.Text =  "0";
            dbl_sale_tb.Text =  "0";
            tpl_sale_tb.Text = "0" ;
            roomlist_paid_tb.Text = "0";
            // roomlist_remain_tb.Text = "0";
            roomlist_tot_cost_tb.Text = "0";
            roomlist_tot_sale_tb.Text ="0";
            roomlist_profit_tb.Text = "0";

            // prog
            program_paid_tb.Text = "0";
            program_profit_tb.Text = "0";
            program_paid_tb.Background = Brushes.White;
            program_buy_price_tb.Text = "0";
            program_sale_price_tb.Text = "0";
            program_profit_tb.Text = "0";
            program_name_tb.Text = "0";

            if (bookCombo.SelectedIndex == -1)
            {
                finishBtn.Visibility = Visibility.Collapsed;
                return;
            }

            if (Convert.ToInt32((bookCombo.SelectedItem as DataRowView).Row["booking_status"])
                == 0)
            {
                finishBtn.Visibility = Visibility.Visible;
            }
            else
            {
                finishBtn.Visibility = Visibility.Collapsed;
            }

                

            getAviations();
            getTransport();
            getService();
            getHotel();
            getRoomlist();
            getProgram();

            flag = false;
        }

        private void getAviations()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                avTable = new DataTable();
                avTable = DBFilter.filterAviation(
                    bookId: Convert.ToInt32(bookCombo.SelectedValue), 
                    isAccounting:true, isAll:true
                    );
                try
                {

                    if (avTable.Rows.Count > 0)
                    {
                        avShowBtn.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        avShowBtn.Visibility = Visibility.Collapsed;
                        return;
                    }

                    av_qty_tb.Text = avTable.Rows[0]["total_qty"].ToString();
                    try
                    {
                        av_paid_tb.Text = AccountingQueries.getPaidAviation(
                            $" WHERE av_booking_id={Convert.ToInt32(bookCombo.SelectedValue)} "
                        ).Rows[0]["av_paid"].ToString();
                    }
                    catch
                    {
                        av_paid_tb.Text = "0";
                    }

                    av_remain_tb.Text = (
                        Convert.ToDouble(avTable.Rows[0]["total_sale"]) -
                        Convert.ToDouble(av_paid_tb.Text)).ToString();

                    av_tot_cost_tb.Text = avTable.Rows[0]["total_buy"].ToString();
                    av_tot_sale_tb.Text = avTable.Rows[0]["total_sale"].ToString();
                    av_profit_tb.Text = (
                        Convert.ToDouble(av_paid_tb.Text)-
                        Convert.ToDouble(avTable.Rows[0]["total_buy"])).ToString();
                    if (Convert.ToDouble(av_profit_tb.Text) < 0)
                        av_profit_tb.Background = Brushes.Red;
                    else
                    {
                        av_profit_tb.Background = Brushes.Green;
                    }
                     
                    MyHelper.totalCost += Convert.ToDouble(av_tot_cost_tb.Text);
                    MyHelper.totalSale += Convert.ToDouble(av_tot_sale_tb.Text);
                    MyHelper.profit += Convert.ToDouble(av_profit_tb.Text);
                    MyHelper.paid += Convert.ToDouble(av_paid_tb.Text);
                    MyHelper.remain += Convert.ToDouble(av_remain_tb.Text);

                    //MessageBox.Show(MyHelper.totalCost.ToString());

                    totCost.Text = MyHelper.totalCost.ToString();
                    totSale.Text = MyHelper.totalSale.ToString();
                    totprofit.Text = MyHelper.profit.ToString();
                    totpaid.Text = MyHelper.paid.ToString();

                }catch{}
                
            }), DispatcherPriority.Background);
        }

        private void getTransport()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                transportTable = new DataTable();
                transportTable = DBFilter.filterTransport(
                    bookId: Convert.ToInt32(bookCombo.SelectedValue), 
                    isAccounting:true, isAll:true
                );
                try
                {
                    

                    if (transportTable.Rows.Count > 0)
                    {
                        transportShowBtn.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        transportShowBtn.Visibility = Visibility.Collapsed;
                        return;
                    }

                    transport_qty_tb.Text = transportTable.Rows[0]["total_qty"].ToString();

                    try
                    {
                        transport_paid_tb.Text = AccountingQueries.getPaidTransport(
                            $" WHERE transport_booking_id={Convert.ToInt32(bookCombo.SelectedValue)} "
                        ).Rows[0]["transport_paid"].ToString();
                    }
                    catch
                    {
                        transport_paid_tb.Text = "0";
                    }

                    transport_remain_tb.Text = (
                        Convert.ToDouble(transportTable.Rows[0]["total_sale"])-
                        Convert.ToDouble(transport_paid_tb.Text)).ToString();

                    transport_tot_cost_tb.Text = transportTable.Rows[0]["total_buy"].ToString();
                    transport_tot_sale_tb.Text = transportTable.Rows[0]["total_sale"].ToString();
                    transport_profit_tb.Text = (
                        Convert.ToDouble(transport_paid_tb.Text)-
                        Convert.ToDouble(transportTable.Rows[0]["total_buy"])).ToString();
                    if (Convert.ToDouble(transport_profit_tb.Text) < 0)
                        transport_profit_tb.Background = Brushes.Red;
                    else
                    {
                        transport_profit_tb.Background = Brushes.Green;
                    }

                    MyHelper.totalCost += Convert.ToDouble(transport_tot_cost_tb.Text);
                    MyHelper.totalSale += Convert.ToDouble(transport_tot_sale_tb.Text);
                    MyHelper.profit += Convert.ToDouble(transport_profit_tb.Text);
                    MyHelper.paid += Convert.ToDouble(transport_paid_tb.Text);
                    MyHelper.remain += Convert.ToDouble(transport_remain_tb.Text);

                    //MessageBox.Show(MyHelper.totalCost.ToString());

                    totCost.Text = MyHelper.totalCost.ToString();
                    totSale.Text = MyHelper.totalSale.ToString();
                    totprofit.Text = MyHelper.profit.ToString();
                    totpaid.Text = MyHelper.paid.ToString();
                }catch{}
                
            }),
                DispatcherPriority.Background);
        }

        private void getService()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                serviceTable = new DataTable();
                serviceTable = DBFilter.filterService(
                    bookId: Convert.ToInt32(bookCombo.SelectedValue), 
                    isAccountting:true, isAll:true
                );
                try
                {
                    

                    if (serviceTable.Rows.Count > 0)
                    {
                        serviceShowBtn.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        serviceShowBtn.Visibility = Visibility.Collapsed;
                        return;
                    }


                    service_qty_tb.Text = serviceTable.Rows[0]["total_qty"].ToString();

                    try
                    {
                        service_paid_tb.Text = AccountingQueries.getPaidService(
                            $" WHERE service_booking_id={Convert.ToInt32(bookCombo.SelectedValue)} "
                        ).Rows[0]["service_paid"].ToString();
                    }
                    catch
                    {
                        service_paid_tb.Text = "0";
                    }

                    service_remain_tb.Text = (
                        Convert.ToDouble(serviceTable.Rows[0]["total_sale"])-
                        Convert.ToDouble(service_paid_tb.Text)).ToString();

                    service_tot_cost_tb.Text = serviceTable.Rows[0]["total_buy"].ToString();
                    service_tot_sale_tb.Text = serviceTable.Rows[0]["total_sale"].ToString();
                    service_profit_tb.Text = (
                        Convert.ToDouble(service_paid_tb.Text)-
                        Convert.ToDouble(serviceTable.Rows[0]["total_buy"])).ToString();

                    if (Convert.ToDouble(service_profit_tb.Text) < 0)
                        service_profit_tb.Background = Brushes.Red;
                    else
                    {
                        service_profit_tb.Background = Brushes.Green;
                    }

                    MyHelper.totalCost += Convert.ToDouble(service_tot_cost_tb.Text);
                    MyHelper.totalSale += Convert.ToDouble(service_tot_sale_tb.Text);
                    MyHelper.profit += Convert.ToDouble(service_profit_tb.Text);
                    MyHelper.paid += Convert.ToDouble(service_paid_tb.Text);
                    MyHelper.remain += Convert.ToDouble(service_remain_tb.Text);

                    //MessageBox.Show(MyHelper.totalCost.ToString());

                    totCost.Text = MyHelper.totalCost.ToString();
                    totSale.Text = MyHelper.totalSale.ToString();
                    totprofit.Text = MyHelper.profit.ToString();
                    totpaid.Text = MyHelper.paid.ToString();

                }catch{}
                
            }), 
                DispatcherPriority.Background);
        }

        private void getHotel()
        {
            Dispatcher.BeginInvoke(
                new Action(() =>
            {
                hotelTable = new DataTable();
                hotelTable = DBFilter.filterHotels(
                    bookId: Convert.ToInt32(bookCombo.SelectedValue), 
                    isAccounting:true, isAll:true
                );
                try
                {
                    

                    if (hotelTable.Rows.Count > 0)
                    {
                        hotelShowBtn.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        hotelShowBtn.Visibility = Visibility.Collapsed;
                        return;
                    }

                    hotel_cruise_nights_tb.Text = hotelTable.Rows[0]["total_nights"].ToString();

                    try
                    {
                        hotel_paid_tb.Text = AccountingQueries.getPaidHotel(
                            $" WHERE hotel_booking_id={Convert.ToInt32(bookCombo.SelectedValue)} "
                        ).Rows[0]["hotel_paid"].ToString();
                    }
                    catch
                    {
                        hotel_paid_tb.Text = "0";
                    }

                    hotel_remain_tb.Text = (
                        Convert.ToDouble(hotelTable.Rows[0]["total_sale"])-
                        Convert.ToDouble(hotel_paid_tb.Text)).ToString();
                    
                    hotel_cruise_tot_cost_tb.Text = hotelTable.Rows[0]["total_buy"].ToString();
                    hotel_cruise_tot_sale_tb.Text = hotelTable.Rows[0]["total_sale"].ToString();
                    hotel_cruise_profit_tb.Text = (
                        Convert.ToDouble(hotel_paid_tb.Text)-
                        Convert.ToDouble(hotelTable.Rows[0]["total_buy"])).ToString();

                    if (Convert.ToDouble(hotel_cruise_profit_tb.Text) < 0)
                        hotel_cruise_profit_tb.Background = Brushes.Red;
                    else
                    {
                        hotel_cruise_profit_tb.Background = Brushes.Green;
                    }

                    MyHelper.totalCost += Convert.ToDouble(hotel_cruise_tot_cost_tb.Text);
                    MyHelper.totalSale += Convert.ToDouble(hotel_cruise_tot_sale_tb.Text);
                    MyHelper.profit += Convert.ToDouble(hotel_cruise_profit_tb.Text);
                    MyHelper.paid += Convert.ToDouble(hotel_paid_tb.Text);
                    MyHelper.remain += Convert.ToDouble(hotel_remain_tb.Text);

                    //MessageBox.Show(MyHelper.totalCost.ToString());

                    totCost.Text = MyHelper.totalCost.ToString();
                    totSale.Text = MyHelper.totalSale.ToString();
                    totprofit.Text = MyHelper.profit.ToString();
                    totpaid.Text = MyHelper.paid.ToString();
                }catch{}
                
            }), 
                DispatcherPriority.Background);
        }

        private void getRoomlist()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                roomTable = new DataTable();
                roomTable = DBFilter.filterRoomList(
                    bookId: Convert.ToInt32(bookCombo.SelectedValue), 
                    isAccount:true, isAll:true
                );
                try
                {
                    

                    if (roomTable.Rows.Count > 0)
                    {
                        roomShowBtn.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        roomShowBtn.Visibility = Visibility.Collapsed;
                        return;
                    }

                    roomlist_nights_tb.Text = roomTable.Rows[0]["total_nights"].ToString();
                    sgl_tb.Text = roomTable.Rows[0]["total_sgl"].ToString();
                    dbl_tb.Text = roomTable.Rows[0]["total_dbl"].ToString();
                    tpl_tb.Text = roomTable.Rows[0]["total_tpl"].ToString();

                    sgl_cost_tb.Text = roomTable.Rows[0]["total_buy_sgl"].ToString();
                    dbl_cost_tb.Text = roomTable.Rows[0]["total_buy_dbl"].ToString();
                    tpl_cost_tb.Text = roomTable.Rows[0]["total_buy_tpl"].ToString();

                    sgl_sale_tb.Text = roomTable.Rows[0]["total_sale_sgl"].ToString();
                    dbl_sale_tb.Text = roomTable.Rows[0]["total_sale_dbl"].ToString();
                    tpl_sale_tb.Text = roomTable.Rows[0]["total_sale_tpl"].ToString();

                    // try
                    // {
                    //     roomlist_paid_tb.Text = AccountingQueries
                    //         .getPaidRoom(
                    //             $" WHERE room_booking_id={Convert.ToInt32(bookCombo.SelectedValue)} ")
                    //         .Rows[0]["tot_paid"]
                    //         .ToString();
                    // }
                    // catch
                    // {
                    //     roomlist_paid_tb.Text = "0";
                    // }

                    // roomlist_remain_tb.Text = (
                    //     Convert.ToDouble(roomTable.Rows[0]["total_sale"])-
                    //     Convert.ToDouble(roomlist_paid_tb.Text)).ToString();
                    
                    roomlist_tot_cost_tb.Text = roomTable.Rows[0]["total_buy"].ToString();
                    roomlist_tot_sale_tb.Text = roomTable.Rows[0]["total_sale"].ToString();
                    roomlist_paid_tb.Text = roomTable.Rows[0]["total_paid"].ToString();
                    roomlist_profit_tb.Text = (
                        Convert.ToDouble(roomlist_paid_tb.Text)-
                        Convert.ToDouble(roomTable.Rows[0]["total_buy"])).ToString();

                    if (Convert.ToDouble(roomlist_profit_tb.Text) < 0)
                        roomlist_profit_tb.Background = Brushes.Red;
                    else
                    {
                        roomlist_profit_tb.Background = Brushes.Green;
                    }

                    MyHelper.totalCost += Convert.ToDouble(roomlist_tot_cost_tb.Text);
                    MyHelper.totalSale += Convert.ToDouble(roomlist_tot_sale_tb.Text);
                    MyHelper.profit += Convert.ToDouble(roomlist_profit_tb.Text);
                    MyHelper.paid += Convert.ToDouble(roomlist_paid_tb.Text);
                    // MyHelper.remain += Convert.ToDouble(roomlist_remain_tb.Text);

                    //MessageBox.Show(MyHelper.totalCost.ToString());

                    totCost.Text = MyHelper.totalCost.ToString();
                    totSale.Text = MyHelper.totalSale.ToString();
                    totprofit.Text = MyHelper.profit.ToString();
                    totpaid.Text = MyHelper.paid.ToString();

                }catch{}
                
            }), 
                DispatcherPriority.Background);
        }

        private void getProgram()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                programTable = new DataTable();
                // programTable = DBFilter.filterProgrames(
                //     bookId: Convert.ToInt32(bookCombo.SelectedValue), 
                //     isAccount:true
                // );
                programTable = DBFilter.filterProgs(
                    bookId: Convert.ToInt32(bookCombo.SelectedValue), isAccounting:true
                );

                try
                {

                    if (programTable.Rows.Count > 0)
                    {
                        progShowBtn.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        progShowBtn.Visibility = Visibility.Collapsed;
                        return;
                    }

                    prog_qty_tb.Text = programTable.Rows[0]["tot_qty"].ToString();

                    program_name_tb.Text = programTable.Rows[0]["prog_name"].ToString();
                    program_buy_price_tb.Text = programTable.Rows[0]["tot_buy"].ToString();
                    program_sale_price_tb.Text = programTable.Rows[0]["tot_sale"].ToString();
                    program_paid_price_tb.Text = programTable.Rows[0]["tot_paid"].ToString();
                    program_profit_tb.Text = (programTable.Rows[0]["tot_profit"]).ToString();
                    if (Convert.ToDouble(program_profit_tb.Text) < 0)
                        program_profit_tb.Background = Brushes.Red;
                    else
                    {
                        program_profit_tb.Background = Brushes.Green;
                    }

                    if (Convert.ToDouble(programTable.Rows[0]["tot_buy"]) 
                        <= Convert.ToDouble(programTable.Rows[0]["tot_paid"]))
                    {
                        MyHelper.paid += Convert.ToDouble(program_sale_price_tb.Text);
                        program_paid_tb.Text = LocalizedLangs.Instance["paid"];
                        //program_paid_tb.Foreground = Brushes.White;
                        program_paid_tb.Background = Brushes.Green;
                    }
                    else
                    {
                        MyHelper.remain += Convert.ToDouble(program_sale_price_tb.Text);
                        program_paid_tb.Text = LocalizedLangs.Instance["not_paid"];
                        //program_paid_tb.Foreground = Brushes.White;
                        program_paid_tb.Background = Brushes.Red;
                    }
                    

                    MyHelper.totalCost += Convert.ToDouble(program_buy_price_tb.Text);
                    MyHelper.totalSale += Convert.ToDouble(program_sale_price_tb.Text);
                    MyHelper.profit += Convert.ToDouble(program_profit_tb.Text);
                    MyHelper.paid += Convert.ToDouble(program_paid_price_tb.Text);

                    //MessageBox.Show(MyHelper.totalCost.ToString());


                    totCost.Text = MyHelper.totalCost.ToString();
                    totSale.Text = MyHelper.totalSale.ToString();
                    totprofit.Text = MyHelper.profit.ToString();
                    totpaid.Text = MyHelper.paid.ToString();
                    // totremain.Text = MyHelper.remain.ToString();

                }
                catch(Exception ex)
                {
                    //MessageBox.Show(ex.Message);
                }
                
            }), DispatcherPriority.Background);
        }


        private void ProgCombo_OnSelectionChanged(object sender, TextChangedEventArgs e)
        {
            setBookingCombo();
        }

        private void BookCombo_OnSelectionChanged(object sender, TextChangedEventArgs e)
        {
            
            reopen.Visibility  = Visibility.Collapsed;
            if (bookCombo.SelectedIndex == -1)
            {
                finishBtn.Visibility = Visibility.Collapsed;
                printBorder.Visibility = Visibility.Collapsed;
                return;
            }else if (Convert.ToInt32((bookCombo.SelectedItem as DataRowView)
                          .Row["booking_status"]) == 1)
            {
                reopen.Visibility = Visibility.Visible;
            }
            // else if (
            //     Convert.ToInt32((bookCombo.SelectedItem as DataRowView)
            //         .Row["booking_status"]) != 0)
            // {
            //     finishBtn.Visibility = Visibility.Collapsed;
            // }

            //finishBtn.Visibility = Visibility.Visible;
            printBorder.Visibility = Visibility.Visible;
            setUpBooking();
        }

        private void FromDate_OnSelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            //refreshAllAccounting();
        }

        private void refreshRoomList_Click(object sender, MouseButtonEventArgs e)
        {
            accountCtr.bookingAccounting = null;
            accountCtr.showPages(6);
        }


        private void Book_stat_combo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
        }

        private void FinishBtn_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            finishBtn.IsEnabled = false;
            Dispatcher.BeginInvoke(new Action(() =>
            {
                FinishQueries.finishBooking(Convert.ToInt32(bookCombo.SelectedValue), 
                    Convert.ToDouble(totSale.Text)-Convert.ToDouble(totpaid.Text));
                accountCtr.bookingAccounting = null;
                accountCtr.showPages(6);
            }), DispatcherPriority.Background);

        }

      
        private void finishBooking()
        {
            try
            {
                FinishQueries.finishAviation(Convert.ToInt32(bookCombo.SelectedValue));
            }catch{}
            try
            {
                FinishQueries.finishTransport(Convert.ToInt32(bookCombo.SelectedValue));
            }catch{}
            try
            {
                FinishQueries.finishService(Convert.ToInt32(bookCombo.SelectedValue));
            }catch{}
            try
            {
                FinishQueries.finishHotel(Convert.ToInt32(bookCombo.SelectedValue));
            }catch{}
            try
            {
                FinishQueries.finishRoom(Convert.ToInt32(bookCombo.SelectedValue));
            }catch{}

            try
            {
                FinishQueries.finishProgram(Convert.ToInt32(bookCombo.SelectedValue));
            }catch{}

            // DB.Update($"UPDATE Bookings SET booking_status=1 " +
            //           $"WHERE booking_id={bookCombo.SelectedValue}");

            finishBtn.IsEnabled = true;
            setBookingCombo();
        }

        private void AvShowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            avCtr = new AviationController(
                bookValue: Convert.ToInt32(bookCombo.SelectedValue));
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(avCtr);
            popWin.ShowDialog();
        }

        private void TransportShowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            transportCtr = new TransportationController(
                bookValue: Convert.ToInt32(bookCombo.SelectedValue));
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(transportCtr);
            popWin.ShowDialog();
        }

        private void ServiceShowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            servicesCtr = new ServicesController(
                bookValue: Convert.ToInt32(bookCombo.SelectedValue));
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(servicesCtr);
            popWin.ShowDialog();
        }

        private void HotelShowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            hotelCtr = new HotelCruiseController(
                bookValue: Convert.ToInt32(bookCombo.SelectedValue));
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(hotelCtr);
            popWin.ShowDialog();
        }

        private void RoomShowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            roomListCtr = new RoomListCtr(
                bookValue: Convert.ToInt32(bookCombo.SelectedValue));
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(roomListCtr);
            popWin.ShowDialog();
        }


        private void ProgShowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            dayActivityCtr = new DayActivityCtr(1-1,
                Convert.ToInt32(programTable.Rows[0]["prog_id"]));
            dayActivityCtr.hideActivityBtn.Visibility = Visibility.Collapsed;
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(dayActivityCtr);
            popWin.ShowDialog();
        }


        private ReportsWindow reportsWindow;
        private void print_book_account_md(object sender, MouseButtonEventArgs e)
        {
            try
            {
                reportsWindow = new ReportsWindow("account_book");
                reportsWindow.setBookAccountReport(Convert.ToInt32(bookCombo.SelectedValue),
                    Convert.ToDouble(program_buy_price_tb.Text),
                    Convert.ToDouble(program_sale_price_tb.Text),
                    Convert.ToDouble(program_profit_tb.Text),
                    program_paid_tb.Text,
                    Convert.ToInt32(av_qty_tb.Text),
                    Convert.ToDouble(av_tot_cost_tb.Text),
                    Convert.ToDouble(av_tot_sale_tb.Text),
                    Convert.ToDouble(av_paid_tb.Text),
                    Convert.ToDouble(av_remain_tb.Text),

                    Convert.ToInt32(transport_qty_tb.Text),
                    Convert.ToDouble(transport_tot_cost_tb.Text),
                    Convert.ToDouble(transport_tot_sale_tb.Text),
                    Convert.ToDouble(transport_paid_tb.Text),
                    Convert.ToDouble(transport_remain_tb.Text),

                    Convert.ToInt32(service_qty_tb.Text),
                    Convert.ToDouble(service_tot_cost_tb.Text),
                    Convert.ToDouble(service_tot_sale_tb.Text),
                    Convert.ToDouble(service_paid_tb.Text),
                    Convert.ToDouble(service_remain_tb.Text),

                    Convert.ToInt32(hotel_cruise_nights_tb.Text),
                    Convert.ToDouble(hotel_cruise_tot_cost_tb.Text),
                    Convert.ToDouble(hotel_cruise_tot_sale_tb.Text),
                    Convert.ToDouble(hotel_paid_tb.Text),
                    Convert.ToDouble(hotel_remain_tb.Text),

                    Convert.ToInt32(sgl_tb.Text)
                    + Convert.ToInt32(dbl_tb.Text) + Convert.ToInt32(tpl_tb.Text),
                    Convert.ToDouble(roomlist_tot_cost_tb.Text),
                    Convert.ToDouble(roomlist_tot_sale_tb.Text),
                    Convert.ToDouble(roomlist_paid_tb.Text),
                    Convert.ToDouble(totSale)-Convert.ToDouble(totpaid),

                    Convert.ToDouble(totCost.Text),
                    Convert.ToDouble(totSale.Text),
                    Convert.ToDouble(totprofit.Text)
                );
                reportsWindow.Show();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void reopen_file_md(object sender, MouseButtonEventArgs e)
        {
            DB.Update($"UPDATE Bookings SET booking_status=0 " +
                      $"WHERE booking_id={bookCombo.SelectedValue}");
            setBookingCombo();
        }
    }
}
