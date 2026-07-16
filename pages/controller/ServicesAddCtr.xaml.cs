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
using Travel_Company.classses;
using Travel_Company.Dictionaries;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for ServicesAddCtr.xaml
    /// </summary>
    public partial class ServicesAddCtr : UserControl
    {

        private PopupWindow popWin;
        public int id = -1;
        private bool req = false;
        private Window win;


        public ServicesAddCtr(PopupWindow popWin, int id=-1, int dup=-1)
        {
            InitializeComponent();

            this.popWin = popWin;
            this.id = id;

            // if (MainWindow.isMaster == 1)
            // {
            //     saleLabel.Visibility = Visibility.Visible;
            //     salePriceTB.Visibility = Visibility.Visible;
            // }

            travelDate.SelectedDate = DateTime.Now;
            arrivalDate.SelectedDate = DateTime.Now;
            departureTime.Value = DateTime.Now;
            departureTime.Value = DateTime.Now;
            arrivalTime.Value = DateTime.Now;

      
            bookCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ").DefaultView;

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

        private void setUpdateLayout(int serId, bool copy=false)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = CommonMethods.getServices($" WHERE service_id={serId} ");
                if (CommonMethods.pubTable.Rows.Count > 0)
                {
                    CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                    

                    travelDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["service_t_date"]);
                    arrivalDate.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["service_s_date"]);
                    bookCombo.SelectedValue = Convert.ToString(CommonMethods.pubRow["booking_id"]);
                    try
                    {
                        departureTime.Value = Convert.ToDateTime(CommonMethods.pubRow["service_departure"]);
                        arrivalTime.Value = Convert.ToDateTime(CommonMethods.pubRow["service_arrival"]);
                    }
                    catch (Exception ex) { }
                    fromLocationTB.Text = Convert.ToString(CommonMethods.pubRow["service_from_location"]);
                    toLocationTB.Text = Convert.ToString(CommonMethods.pubRow["service_to_location"]);
                    typeTB.Text = Convert.ToString(CommonMethods.pubRow["service_type"]);
                    qtyTB.Text = Convert.ToString(CommonMethods.pubRow["service_qty"]);
                    priceTB.Text = Convert.ToString(CommonMethods.pubRow["service_buy_price"]);
                    salePriceTB.Text = Convert.ToString(CommonMethods.pubRow["service_sale_price"]);
                }
                if(!copy)
                {
                    // priceTB.IsEnabled = false;
                    // qtyTB.IsEnabled = false;
                    if (Convert.ToBoolean(CommonMethods.pubRow["service_paid"]))
                    {
                        saveBtn.IsEnabled = false;
                    }
                }
            }));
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
            travelReq.Visibility = Visibility.Collapsed;
            arrivalDateReq.Visibility = Visibility.Collapsed;
            fromLocationReq.Visibility = Visibility.Collapsed;
            toLocationReq.Visibility = Visibility.Collapsed;
            arrivalTimeReq.Visibility = Visibility.Collapsed;
            departureReq.Visibility = Visibility.Collapsed;
            priceReq.Visibility = Visibility.Collapsed;
            typeReq.Visibility = Visibility.Collapsed;
            qtyReq.Visibility = Visibility.Collapsed;
        }

        private void addNewService()
        {
            resetReq();

            if (bookCombo.SelectedIndex == -1)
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
            if (typeTB.Text.Length == 0)
            {
                req = true;
                typeReq.Visibility = Visibility.Visible;
                typeReq.Content = LocalizedLangs.Instance["this_field_required"];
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

            CommonMethods.insertService(
                Convert.ToInt32(bookCombo.SelectedValue), 
                travelDate.SelectedDate.Value, 
                arrivalDate.SelectedDate.Value, 
                fromLocationTB.Text, 
                toLocationTB.Text, 
                departureTime.Value.Value, 
                arrivalTime.Value.Value, 
                typeTB.Text, 
                MyHelper.totalCost, MyHelper.totalSale, Convert.ToInt32(qtyTB.Text));

            try
            {
                id = Convert.ToInt32(DB.getData("SELECT MAX(service_id) as sid FROM Service")
                    .Rows[0]["sid"]);
            }
            catch
            {
                id = 1;
            }
            CommonMethods.insertTransacation(
                Convert.ToInt32(bookCombo.SelectedValue), 
                id,
                3,
                (Convert.ToDouble(priceTB.Text)*Convert.ToDouble(qtyTB.Text)),
                "",
                -1
            );

            


            popWin.Close();
        }

        // update avaition
        private void updateService()
        {
           resetReq();
           if (bookCombo.SelectedIndex == -1)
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
            if (typeTB.Text.Length == 0)
            {
                req = true;
                typeReq.Visibility = Visibility.Visible;
                typeReq.Content = LocalizedLangs.Instance["this_field_required"];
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

            MyHelper.checkUpdate(Convert.ToInt32(bookCombo.SelectedValue), 
                "service", id, MyHelper.profit, 3);

            MyHelper.totalSale = 0;
            if (salePriceTB.Text.Length > 0)
                MyHelper.totalSale = Convert.ToDouble(salePriceTB.Text);

            MyHelper.totalCost = 0;
            if (priceTB.Text.Length > 0)
                MyHelper.totalCost = Convert.ToDouble(priceTB.Text);

            CommonMethods.updateService(id, Convert.ToInt32(bookCombo.SelectedValue), 
                travelDate.SelectedDate.Value, arrivalDate.SelectedDate.Value, 
                fromLocationTB.Text, 
                toLocationTB.Text, departureTime.Value.Value, 
                arrivalTime.Value.Value, typeTB.Text,
                MyHelper.totalCost, MyHelper.totalSale, Convert.ToInt32(qtyTB.Text));

            popWin.Close();
        }

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Service", "Are You Sure?"))
            {
                CommonMethods.deleteService(id);
                popWin.Close();
            }
        }

        private void PriceTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void QtyTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        private void ServicesAddCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
        }
    }
}
