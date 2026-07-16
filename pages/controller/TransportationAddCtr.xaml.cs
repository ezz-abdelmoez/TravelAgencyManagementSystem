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
using Travel_Company.classses;
using static SAPBusinessObjects.WPF.ViewerShared.PageView.ObjectAdorner;
using Travel_Company.Dictionaries;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for TransportationAddCtr.xaml
    /// </summary>
    public partial class TransportationAddCtr : UserControl
    {

        private PopupWindow popWin;
        public int id = -1;
        private bool req = false;
        private Window win;


        public TransportationAddCtr(PopupWindow popWin, int id = -1, int dup=-1)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.id = id;
            //
            // if (MainWindow.isMaster == 1)
            // {
            //     saleLabel.Visibility = Visibility.Visible;
            //     salePriceTB.Visibility = Visibility.Visible;
            // }

            travelDate.SelectedDate = DateTime.Now;
            arrivalDate.SelectedDate = DateTime.Now;
            time.Value = DateTime.Now;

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

        private void setUpdateLayout(int transID, bool copy=false)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = CommonMethods.getTransports($" WHERE transport_id={transID} ");
                if (CommonMethods.pubTable.Rows.Count > 0)
                {
                    CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                    travelDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["transport_t_date"]);
                    arrivalDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["transport_r_date"]);

                    bookingCombo.SelectedValue = Convert.ToString(CommonMethods.pubRow["booking_id"]);

                    fromLocationTB.Text = Convert.ToString(CommonMethods.pubRow["transport_from_location"]);
                    toLocationTB.Text = Convert.ToString(CommonMethods.pubRow["transport_to_location"]);
                    busNumTB.Text = Convert.ToString(CommonMethods.pubRow["transport_bus_num"]);
                    try
                    {
                        time.Value = Convert.ToDateTime(CommonMethods.pubRow["transport_time"]);
                    }catch{}

                    statusTB.Text = Convert.ToString(CommonMethods.pubRow["transport_status"]);
                    qtyTB.Text = Convert.ToString(CommonMethods.pubRow["transport_qty"]);
                    priceTB.Text = Convert.ToString(CommonMethods.pubRow["transport_buy_price"]);
                    salePriceTB.Text = Convert.ToString(CommonMethods.pubRow["transport_sale_price"]);
                }
                if(!copy)
                {
                    // priceTB.IsEnabled = false;
                    // qtyTB.IsEnabled = false;

                    if (Convert.ToBoolean(CommonMethods.pubRow["transport_paid"]))
                    {
                        saveBtn.IsEnabled = false;
                    }
                }
            }));
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (id == -1)
                    addNewTransport();
                else
                    updateTransport();
            }));
        }

        private void resetReq()
        {
            req = false;
            bookReq.Visibility = Visibility.Collapsed;
            travelReq.Visibility = Visibility.Collapsed;
            arrivalDateReq.Visibility = Visibility.Collapsed;
            fromLocationReq.Visibility = Visibility.Collapsed;
            toLocationReq.Visibility = Visibility.Collapsed;
            timeReq.Visibility = Visibility.Collapsed;
            priceReq.Visibility = Visibility.Collapsed;
            qtyReq.Visibility = Visibility.Collapsed;
            busNumReq.Visibility = Visibility.Collapsed;
            statusReq.Visibility = Visibility.Collapsed;
        }

        private void addNewTransport()
        {
            resetReq();
           if (bookingCombo.SelectedIndex == -1)
           {
               req = true;
               bookReq.Visibility = Visibility.Visible;
               bookReq.Content = LocalizedLangs.Instance["this_field_required"];
           }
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

            if (!arrivalDate.SelectedDate.HasValue)
            {
                req = true;
                arrivalDateReq.Visibility = Visibility.Visible;
                arrivalDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
           
            if (priceTB.Text.Length == 0 )
            {
                req = true;
                priceReq.Visibility = Visibility.Visible;
                priceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (busNumTB.Text.Length == 0)
            {
                req = true;
                busNumReq.Visibility = Visibility.Visible;
                busNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (statusTB.Text.Length == 0)
            {
                req = true;
                statusReq.Visibility = Visibility.Visible;
                statusReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!time.Value.HasValue)
            {
                req = true;
                timeReq.Visibility = Visibility.Visible;
                timeReq.Content = LocalizedLangs.Instance["this_field_required"];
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

            CommonMethods.insertTransport(Convert.ToInt32(bookingCombo.SelectedValue), 
                travelDate.SelectedDate.Value, arrivalDate.SelectedDate.Value, 
                fromLocationTB.Text, 
                toLocationTB.Text, time.Value.Value, 
                busNumTB.Text, statusTB.Text, 
                MyHelper.totalCost, MyHelper.totalSale, Convert.ToInt32(qtyTB.Text));

            try
            {
                id = Convert.ToInt32(DB.getData("SELECT MAX(transport_id) as tid FROM Transport")
                    .Rows[0]["tid"]);
            }
            catch
            {
                id = 1;
            }

            CommonMethods.insertTransacation(
                Convert.ToInt32(bookingCombo.SelectedValue), 
                id,
                2,
                (Convert.ToDouble(priceTB.Text)*Convert.ToDouble(qtyTB.Text)),
                "",
                -1
            );

            

            popWin.Close();
        }

        private void updateTransport()
        {
            // if (bookingCombo.SelectedIndex == -1 || 
            //     !travelDate.SelectedDate.HasValue 
            //     || !arrivalDate.SelectedDate.HasValue 
            //     || fromLocationTB.Text.Length == 0 
            //     || toLocationTB.Text.Length == 0
            //     || busNumTB.Text.Length == 0 || 
            //     qtyTB.Text.Length == 0 || 
            //     !time.Value.HasValue || priceTB.Text.Length == 0 
            //     || statusTB.Text.Length == 0)
            // {
            //     MessageBox.Show("Please fill all Field");
            //     return;
            // }

            resetReq();
           if (bookingCombo.SelectedIndex == -1)
           {
               req = true;
               bookReq.Visibility = Visibility.Visible;
               bookReq.Content = LocalizedLangs.Instance["this_field_required"];
           }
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

            if (!arrivalDate.SelectedDate.HasValue)
            {
                req = true;
                arrivalDateReq.Visibility = Visibility.Visible;
                arrivalDateReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
           
            if (priceTB.Text.Length == 0 )
            {
                req = true;
                priceReq.Visibility = Visibility.Visible;
                priceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (busNumTB.Text.Length == 0)
            {
                req = true;
                busNumReq.Visibility = Visibility.Visible;
                busNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (statusTB.Text.Length == 0)
            {
                req = true;
                statusReq.Visibility = Visibility.Visible;
                statusReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (!time.Value.HasValue)
            {
                req = true;
                timeReq.Visibility = Visibility.Visible;
                timeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
       

            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
            if(req) return;

            MyHelper.profit = Convert.ToDouble(priceTB.Text) * Convert.ToDouble(qtyTB.Text);

            MyHelper.checkUpdate(Convert.ToInt32(bookingCombo.SelectedValue), 
                "transport", id, MyHelper.profit, 2);

            MyHelper.totalSale = 0;
            if (salePriceTB.Text.Length > 0)
                MyHelper.totalSale = Convert.ToDouble(salePriceTB.Text);

            MyHelper.totalCost = 0;
            if (priceTB.Text.Length > 0)
                MyHelper.totalCost = Convert.ToDouble(priceTB.Text);

            CommonMethods.updateTransport(
                id, 
                Convert.ToInt32(bookingCombo.SelectedValue),
                travelDate.SelectedDate.Value, arrivalDate.SelectedDate.Value, fromLocationTB.Text, 
                toLocationTB.Text, time.Value.Value, busNumTB.Text, statusTB.Text,
                MyHelper.totalCost, MyHelper.totalSale, Convert.ToInt32(qtyTB.Text)
                );

            popWin.Close();
        }


        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Transportation", "Are you Sure?"))
            {
                CommonMethods.deleteTransport(id);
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

        private void TransportationAddCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
        }
    }
}
