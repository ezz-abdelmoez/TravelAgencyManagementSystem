
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.Dictionaries;

namespace Travel_Company.pages.controller
{
    public partial class AddAviationController : UserControl
    {
        private PopupWindow popWin;
        private int id = -1;
        private Window win;
        private bool req = false;


        public AddAviationController(PopupWindow popWin, int id=-1, int dup =-1)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.id = id;

            // if (MainWindow.isMaster == 1)
            // {
            //     saleLabel.Visibility = Visibility.Visible;
            //     salePriceTB.Visibility = Visibility.Visible;
            // }
            //MessageBox.Show(this.id.ToString());
            travelDate.SelectedDate = DateTime.Now;
            arrivalDate.SelectedDate = DateTime.Now;
            departureTime.Value = DateTime.Now;
            departureTime.Value = DateTime.Now;
            arrivalTime.Value = DateTime.Now;

            // get files
            //this.Dispatcher.BeginInvoke(new Action(() =>
            //{
            //    bookingCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ").DefaultView;
            //}));

            bookingCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ").DefaultView;

            if (id > -1)
            {
                setUpdateLayout(id);
            }else if (dup > -1)
            {
                setUpdateLayout(dup, true);
            }
            else
            {
                deleteBtn.Visibility = Visibility.Collapsed;
            }

        }

        private void setUpdateLayout(int avId, bool copy=false)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = CommonMethods.getAviations($" WHERE av_id={avId} ");
                if (CommonMethods.pubTable.Rows.Count > 0)
                {
                    CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                    bookingCombo.SelectedValue = CommonMethods.pubRow["av_booking_id"].ToString();
                    travelDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["av_t_date"]);
                    arrivalDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["av_a_date"]);
                    departureTime.Value = Convert.ToDateTime(CommonMethods.pubRow["av_departure"]);
                    arrivalTime.Value = Convert.ToDateTime(CommonMethods.pubRow["av_arrival"]);
                    qtyTB.Text = CommonMethods.pubRow["av_qty"].ToString();
                    fromLocationTB.Text = CommonMethods.pubRow["av_from_location"].ToString();
                    toLocationTB.Text = CommonMethods.pubRow["av_to_location"].ToString();
                    flightNumTB.Text = CommonMethods.pubRow["av_flt_num"].ToString();
                    priceTB.Text = CommonMethods.pubRow["av_buy_price"].ToString();
                    salePriceTB.Text = CommonMethods.pubRow["av_sale_price"].ToString();
                }
                if(!copy)
                {
                    // qtyTB.IsEnabled = false;
                    // priceTB.IsEnabled = false;
                    if (Convert.ToBoolean(CommonMethods.pubRow["av_paid"]))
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
                    addNewAviation();
                else
                    updateAviation();
            }));
        }

        private void resetReq()
        {
            req = false;
            travelReq.Visibility = Visibility.Collapsed;
            arrivalDateReq.Visibility = Visibility.Collapsed;
            fromLocationReq.Visibility = Visibility.Collapsed;
            toLocationReq.Visibility = Visibility.Collapsed;
            arrivalTimeReq.Visibility = Visibility.Collapsed;
            departureReq.Visibility = Visibility.Collapsed;
            priceReq.Visibility = Visibility.Collapsed;
            flightNumReq.Visibility = Visibility.Collapsed;
            qtyReq.Visibility = Visibility.Collapsed;
        }

        private void addNewAviation()
        {
            resetReq();

            if (!travelDate.SelectedDate.HasValue)
            {
                req = true;
                travelReq.Visibility = Visibility.Visible;
                travelReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!arrivalDate.SelectedDate.HasValue )
            {
                req = true;
                arrivalDateReq.Visibility = Visibility.Visible;
                arrivalDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (fromLocationTB.Text.Length == 0 )
            {
                req = true;
                fromLocationReq.Visibility = Visibility.Visible;
                fromLocationReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (toLocationTB.Text.Length == 0)
            {
                req = true;
                toLocationReq.Visibility = Visibility.Visible;
                toLocationReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (!arrivalTime.Value.HasValue)
            {
                req = true;
                arrivalTimeReq.Visibility = Visibility.Visible;
                arrivalTimeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!departureTime.Value.HasValue )
            {
                req = true;
                departureReq.Visibility = Visibility.Visible;
                departureReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (priceTB.Text.Length == 0 )
            {
                req = true;
                priceReq.Visibility = Visibility.Visible;
                priceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (flightNumTB.Text.Length == 0)
            {
                req = true;
                flightNumReq.Visibility = Visibility.Visible;
                flightNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
       

            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
            if(req) return;

            MyHelper.profit = Convert.ToDouble(priceTB.Text) * Convert.ToDouble(qtyTB.Text);
            if (CommonMethods.updateSafe(MyHelper.profit, "-") == 0)
            {
                return;
            }

            MyHelper.totalSale = 0;
            if (salePriceTB.Text.Length > 0)
                MyHelper.totalSale = Convert.ToDouble(salePriceTB.Text);

            MyHelper.totalCost = 0;
            if (priceTB.Text.Length > 0)
                MyHelper.totalCost = Convert.ToDouble(priceTB.Text);

            CommonMethods.insertAviation(travelDate.SelectedDate.Value, 
                arrivalDate.SelectedDate.Value, 
                fromLocationTB.Text, toLocationTB.Text, departureTime.Value.Value,
                arrivalTime.Value.Value,
                flightNumTB.Text, 
                MyHelper.totalCost, 
                MyHelper.totalSale,
                Convert.ToInt32(qtyTB.Text), 
                Convert.ToInt32(bookingCombo.SelectedValue));

            try
            {
                id = Convert.ToInt32(DB.getData("SELECT MAX(av_id) as avId FROM Aviation")
                    .Rows[0]["avId"]);
            }
            catch
            {
                id = 1;
            }

            CommonMethods.insertTransacation(
                Convert.ToInt32(bookingCombo.SelectedValue), 
                id,
                1,
                (Convert.ToDouble(priceTB.Text)*Convert.ToDouble(qtyTB.Text)),
                "",
                -1
            );

            
            popWin.Close();
        }

        // update aviation
        private void updateAviation()
        {
            resetReq();

            if (!travelDate.SelectedDate.HasValue)
            {
                req = true;
                travelReq.Visibility = Visibility.Visible;
                travelReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!arrivalDate.SelectedDate.HasValue )
            {
                req = true;
                arrivalDateReq.Visibility = Visibility.Visible;
                arrivalDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (fromLocationTB.Text.Length == 0 )
            {
                req = true;
                fromLocationReq.Visibility = Visibility.Visible;
                fromLocationReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (toLocationTB.Text.Length == 0)
            {
                req = true;
                toLocationReq.Visibility = Visibility.Visible;
                toLocationReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (!arrivalTime.Value.HasValue)
            {
                req = true;
                arrivalTimeReq.Visibility = Visibility.Visible;
                arrivalTimeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!departureTime.Value.HasValue )
            {
                req = true;
                departureReq.Visibility = Visibility.Visible;
                departureReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (priceTB.Text.Length == 0 )
            {
                req = true;
                priceReq.Visibility = Visibility.Visible;
                priceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (flightNumTB.Text.Length == 0)
            {
                req = true;
                flightNumReq.Visibility = Visibility.Visible;
                flightNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }


            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
            if(req) return;

            MyHelper.profit = Convert.ToDouble(priceTB.Text) * Convert.ToDouble(qtyTB.Text);

            MyHelper.checkUpdate(Convert.ToInt32(bookingCombo.SelectedValue), 
                "av", id, MyHelper.profit, 1);

           

            MyHelper.totalSale = 0;
            if (salePriceTB.Text.Length > 0)
                MyHelper.totalSale = Convert.ToDouble(salePriceTB.Text);

            MyHelper.totalCost = 0;
            if (priceTB.Text.Length > 0)
                MyHelper.totalCost = Convert.ToDouble(priceTB.Text);

            CommonMethods.updateAviation(id, travelDate.SelectedDate.Value, 
                arrivalDate.SelectedDate.Value,
                fromLocationTB.Text, toLocationTB.Text, departureTime.Value.Value,
                arrivalTime.Value.Value,
                flightNumTB.Text,
                MyHelper.totalCost,
                MyHelper.totalSale,
                Convert.ToInt32(qtyTB.Text),
                Convert.ToInt32(bookingCombo.SelectedValue));

            popWin.Close();
        }

        

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Aviation", "Are you Sure?"))
            {
                CommonMethods.deleteAviation(id);
                popWin.Close();
            }
        }

        private void QtyTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        private void PriceTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void AddAviationController_OnLoaded(object sender, RoutedEventArgs e)
        {
            win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
        }
    }
}