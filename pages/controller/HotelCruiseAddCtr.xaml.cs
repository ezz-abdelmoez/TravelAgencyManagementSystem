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
using Travel_Company.Dictionaries;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for HotelCruiseAddCtr.xaml
    /// </summary>
    public partial class HotelCruiseAddCtr : UserControl
    {

        private PopupWindow popWin;
        public int id = -1;
        private bool req = false;
        private Window win;


        public HotelCruiseAddCtr(PopupWindow popWin, int id=-1, int dup=-1)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.id = id;
            // travelDate.SelectedDate = DateTime.Now;
            fromDate.SelectedDate = DateTime.Now;
            //toDate.SelectedDate = DateTime.Now.AddDays(1);
            //
            // if (MainWindow.isMaster == 1)
            // {
            //     salePriceTB.Visibility = Visibility.Visible;
            //     saleLabel.Visibility = Visibility.Visible;
            // }

            
            bookingCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ");

            if (id != -1)
            {
                setUpdateLayout(id);
            }
            else if (dup != -1)
            {
                setUpdateLayout(dup, true);
            }else
            {
                deleteBtn.Visibility = Visibility.Collapsed;
                nightsTB.Text = "1";
            }

        }

        private void setUpdateLayout(int hotelId, bool copy=false)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = CommonMethods.getHotelCruise($" WHERE hotel_id={hotelId} ");
                if (CommonMethods.pubTable.Rows.Count > 0)
                {
                    CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];

                    // travelDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["hotel_t_date"]);
                    fromDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["hotel_f_date"]);
                    toDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["hotel_to_date"]);
                    bookingCombo.SelectedValue = Convert.ToString(CommonMethods.pubRow["booking_id"]);
                    nightsTB.Text = Convert.ToString(CommonMethods.pubRow["hotel_nights"]);
                    priceTB.Text = Convert.ToString(CommonMethods.pubRow["hotel_night_buy_price"]);
                    salePriceTB.Text = Convert.ToString(CommonMethods.pubRow["hotel_night_sale_price"]);
                    hostNameTB.Text = Convert.ToString(CommonMethods.pubRow["hotel_host_name"]);
                    statusTB.Text = Convert.ToString(CommonMethods.pubRow["hotel_status"]);
                    basisTB.Text = Convert.ToString(CommonMethods.pubRow["hotel_basis"]);
                    qtyTB.Text = Convert.ToString(CommonMethods.pubRow["hotel_qty"]);

                }
                if(!copy)
                {
                    // nightsTB.IsEnabled = false;
                    // priceTB.IsEnabled = false;
                    // qtyTB.IsEnabled = false;
                    if (Convert.ToBoolean(CommonMethods.pubRow["hotel_paid"]))
                    {
                        saveBtn.IsEnabled = false;
                    }
                }
            }), DispatcherPriority.Background);
        }


        private void cancelBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void saveBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (id == -1)
                    addNewService();
                else
                    updateService();
            }));
        }

        private void resetReq()
        {
            req = false;
            bookReq.Visibility = Visibility.Collapsed;
            fromDateReq.Visibility = Visibility.Collapsed;
            priceReq.Visibility = Visibility.Collapsed;
            nightReq.Visibility = Visibility.Collapsed;
            statusReq.Visibility = Visibility.Collapsed;
            basisReq.Visibility = Visibility.Collapsed;
            hostNameReq.Visibility = Visibility.Collapsed;
            qtyReq.Visibility = Visibility.Collapsed;
        }

        private void addNewService()
        {
            resetReq();
            if (bookingCombo.SelectedIndex == -1)
            {
                req = true;
                bookReq.Visibility = Visibility.Visible;
                bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!fromDate.SelectedDate.HasValue )
            {
                req = true;
                fromDateReq.Visibility = Visibility.Visible;
                fromDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (priceTB.Text.Length == 0 )
            {
                req = true;
                priceReq.Visibility = Visibility.Visible;
                priceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (nightsTB.Text.Length == 0  )
            {
                req = true;
                nightReq.Visibility = Visibility.Visible;
                nightReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if ( statusTB.Text.Length == 0 )
            {
                req = true;
                statusReq.Visibility = Visibility.Visible;
                statusReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (basisTB.Text.Length == 0)
            {
                req = true;
                basisReq.Visibility = Visibility.Visible;
                basisReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (hostNameTB.Text.Length == 0)
            {
                req = true;
                hostNameReq.Visibility = Visibility.Visible;
                hostNameReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
         

            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
            if (req) return;

            MyHelper.profit = Convert.ToDouble(priceTB.Text) 
                * Convert.ToDouble(nightsTB.Text) * Convert.ToDouble(qtyTB.Text);


            if (CommonMethods.updateSafe(MyHelper.profit, "-") == 0)
            {
                return;
            }

            MyHelper.totalSale = 0;
            if (salePriceTB.Text.Length > 0)
                MyHelper.totalSale = Convert.ToDouble(salePriceTB.Text)
                                     * Convert.ToDouble(nightsTB.Text) * Convert.ToDouble(qtyTB.Text);

            MyHelper.totalCost = 0;
            if (priceTB.Text.Length > 0)
                MyHelper.totalCost = Convert.ToDouble(priceTB.Text) 
                                     * Convert.ToDouble(nightsTB.Text) * Convert.ToDouble(qtyTB.Text);

            CommonMethods.insertHotelCruise(
                Convert.ToInt32(bookingCombo.SelectedValue), 
                Convert.ToInt32(nightsTB.Text),
                hostNameTB.Text, 
                fromDate.SelectedDate.Value, 
                toDate.SelectedDate.Value,
                basisTB.Text, 
                statusTB.Text, 
                MyHelper.totalCost, MyHelper.totalSale, Convert.ToInt32(qtyTB.Text));

            try
            {
                id = Convert.ToInt32(DB.getData("SELECT MAX(hotel_id) as hid FROM HotelCrusis")
                    .Rows[0]["hid"]);
            }
            catch
            {
                id = 1;
            }
                    
            CommonMethods.insertTransacation(
                Convert.ToInt32(bookingCombo.SelectedValue), 
                id,
                4,
                MyHelper.profit,
                "",
                -1
            );

            

            popWin.Close();
        }

        // update avaition
        private void updateService()
        {
            resetReq();
            if (bookingCombo.SelectedIndex == -1)
            {
                req = true;
                bookReq.Visibility = Visibility.Visible;
                bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!fromDate.SelectedDate.HasValue )
            {
                req = true;
                fromDateReq.Visibility = Visibility.Visible;
                fromDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (priceTB.Text.Length == 0 )
            {
                req = true;
                priceReq.Visibility = Visibility.Visible;
                priceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (nightsTB.Text.Length == 0  )
            {
                req = true;
                nightReq.Visibility = Visibility.Visible;
                nightReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if ( statusTB.Text.Length == 0 )
            {
                req = true;
                statusReq.Visibility = Visibility.Visible;
                statusReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (basisTB.Text.Length == 0)
            {
                req = true;
                basisReq.Visibility = Visibility.Visible;
                basisReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (hostNameTB.Text.Length == 0)
            {
                req = true;
                hostNameReq.Visibility = Visibility.Visible;
                hostNameReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
         

            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
            if (req) return;

            MyHelper.profit = Convert.ToDouble(priceTB.Text) 
                              * Convert.ToDouble(nightsTB.Text) * Convert.ToDouble(qtyTB.Text);

            MyHelper.checkUpdate(Convert.ToInt32(bookingCombo.SelectedValue), 
                "hotel", id, MyHelper.profit, 4);

            MyHelper.totalSale = 0;
            if (salePriceTB.Text.Length > 0)
                MyHelper.totalSale = Convert.ToDouble(salePriceTB.Text) 
                    * Convert.ToDouble(nightsTB.Text) * Convert.ToDouble(qtyTB.Text);

            MyHelper.totalCost = 0;
            if (priceTB.Text.Length > 0)
                MyHelper.totalCost = Convert.ToDouble(priceTB.Text) 
                    * Convert.ToDouble(nightsTB.Text) * Convert.ToDouble(qtyTB.Text);

            CommonMethods.updateHotelCruise(id, Convert.ToInt32(bookingCombo.SelectedValue), 
                Convert.ToInt32(nightsTB.Text),hostNameTB.Text, fromDate.SelectedDate.Value, 
                toDate.SelectedDate.Value, basisTB.Text, statusTB.Text,
                MyHelper.totalCost, MyHelper.totalSale, Convert.ToInt32(qtyTB.Text));

            popWin.Close();
        }

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure(LocalizedLangs.Instance["delete_hotel"], 
                LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.deleteHotelCruise(id);
                popWin.Close();
            }
        }

        private void NightsTB_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                toDate.SelectedDate = fromDate.SelectedDate;
                toDate.SelectedDate = toDate.SelectedDate.Value.AddDays(Convert.ToDouble(nightsTB.Text)-1);
            }catch{}
        }


        private void NightsTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        private void PriceTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void HotelCruiseAddCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
        }
    }
}
