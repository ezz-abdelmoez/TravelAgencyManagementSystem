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

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for RoomListAddCtr.xaml
    /// </summary>
    public partial class RoomListAddCtr : UserControl
    {
        private PopupWindow popWin;
        public int id = -1;
        private Window win;
        private bool req = false;


        public RoomListAddCtr(PopupWindow popWin, int id=-1, int dup=-1)
        {
            InitializeComponent();

            this.popWin = popWin;
            this.id = id;

            // if (MainWindow.isMaster == 0)
            // {
            //     singleSalePriceTB.Visibility = Visibility.Collapsed;
            //     dblSalePriceTB.Visibility = Visibility.Collapsed;
            //     trpSalePriceTB.Visibility = Visibility.Collapsed;
            //
            //     singleSaleLabel.Visibility = Visibility.Collapsed;
            //     dblSaleLabel.Visibility = Visibility.Collapsed;
            //     tplSaleLabel.Visibility = Visibility.Collapsed;
            // }


            getBookings();

            if (id != -1)
            {
                setUpdateLayout(id);
            }else if (dup != -1)
            {
                setUpdateLayout(dup, true);
            }
        }

        private void setUpdateLayout(int roomId, bool copy=false)
        {
            CommonMethods.pubTable = CommonMethods.getRoomlist($" WHERE room_id={roomId} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                bookCombo.SelectedValue = Convert.ToString(CommonMethods.pubRow["booking_id"]);
                passNameTB.Text = Convert.ToString(CommonMethods.pubRow["room_pass_name"]);
                singleNumTB.Text = Convert.ToString(CommonMethods.pubRow["SGL"]);
                dobleNumTb.Text = Convert.ToString(CommonMethods.pubRow["DBL"]);
                trpNumTB.Text = Convert.ToString(CommonMethods.pubRow["TPL"]);

                singleNamesTB.Text = CommonMethods.pubRow["sgl_names"].ToString();
                doubleNamesTB.Text = CommonMethods.pubRow["dbl_names"].ToString();
                tripleNamesTB.Text = CommonMethods.pubRow["tpl_names"].ToString();

                singlePriceTB.Text = Convert.ToString(CommonMethods.pubRow["sgl_buy_price"]);
                dblPriceTb.Text = Convert.ToString(CommonMethods.pubRow["dbl_buy_price"]);
                trpPriceTB.Text = Convert.ToString(CommonMethods.pubRow["tpl_buy_price"]);

                singleSalePriceTB.Text = Convert.ToString(CommonMethods.pubRow["sgl_sale_price"]);
                dblSalePriceTB.Text = Convert.ToString(CommonMethods.pubRow["dbl_sale_price"]);
                trpSalePriceTB.Text = Convert.ToString(CommonMethods.pubRow["tpl_sale_price"]);

                nightsTB.Text = CommonMethods.pubRow["room_nights"].ToString();
            }
            if(!copy)
            {
                // singlePriceTB.IsEnabled = false;
                // dblPriceTb.IsEnabled = false;
                // trpPriceTB.IsEnabled = false;
                //
                // singleNumTB.IsEnabled = false;
                // dobleNumTb.IsEnabled = false;
                // trpNumTB.IsEnabled = false;
                //
                // nightsTB.IsEnabled = false;

                if (Convert.ToBoolean(CommonMethods.pubRow["room_paid"]))
                {
                    saveBtn.IsEnabled = false;
                }
            }

        }

        private void getBookings()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                bookCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ");
            }), System.Windows.Threading.DispatcherPriority.Background);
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
                    addRoom();
                else
                    updateRoom();
            }));
        }

        private void resetReq()
        {
            req = false;
            passReq.Visibility = Visibility.Collapsed;
            singleReq.Visibility = Visibility.Collapsed;
            dobleNumReq.Visibility = Visibility.Collapsed;
            trpNumReq.Visibility = Visibility.Collapsed;
            singlePriceReq.Visibility = Visibility.Collapsed;
            dblPriceReq.Visibility = Visibility.Collapsed;
            trpPriceReq.Visibility = Visibility.Collapsed;
            nightsReq.Visibility = Visibility.Collapsed;
        }

        private void addRoom()
        {
            resetReq();
            if (passNameTB.Text.Length == 0)
            {
                req = true;
                passReq.Visibility = Visibility.Visible;
                passReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (singleNumTB.Text.Length == 0)
            {
                req = true;
                singleReq.Visibility = Visibility.Visible;
                singleReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (dobleNumTb.Text.Length == 0)
            {
                req = true;
                dobleNumReq.Visibility = Visibility.Visible;
                dobleNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (trpNumTB.Text.Length == 0)
            {
                req = true;
                trpNumReq.Visibility = Visibility.Visible;
                trpNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (singlePriceTB.Text.Length == 0)
            {
                req = true;
                singlePriceReq.Visibility = Visibility.Visible;
                singlePriceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (dblPriceTb.Text.Length == 0)
            {
                req = true;
                dblPriceReq.Visibility = Visibility.Visible;
                dblPriceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (trpPriceTB.Text.Length == 0)
            {
                req = true;
                trpPriceReq.Visibility = Visibility.Visible;
                trpPriceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (nightsTB.Text.Length == 0)
            {
                req = true;
                nightsReq.Visibility = Visibility.Visible;
                nightsReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

          
            win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;

            if (req) return;


            MyHelper.sglCost = 0;
            MyHelper.sglSalePrice = 0;
            MyHelper.dblCost = 0;
            MyHelper.dblSalePrice = 0;
            MyHelper.tplCost = 0;
            MyHelper.tplSalePrice = 0;

            if (singlePriceTB.Text.Length > 0) MyHelper.sglCost = Convert.ToDouble(singlePriceTB.Text);
            if (singleSalePriceTB.Text.Length > 0) MyHelper.sglSalePrice = Convert.ToDouble(singleSalePriceTB.Text);

            if (dblPriceTb.Text.Length > 0) MyHelper.dblCost = Convert.ToDouble(dblPriceTb.Text);
            if (dblSalePriceTB.Text.Length > 0) MyHelper.dblSalePrice = Convert.ToDouble(dblSalePriceTB.Text);

            if (trpPriceTB.Text.Length > 0) MyHelper.tplCost = Convert.ToDouble(trpPriceTB.Text);
            if (trpSalePriceTB.Text.Length > 0) MyHelper.tplSalePrice = Convert.ToDouble(trpSalePriceTB.Text);

            MyHelper.totalCost = (MyHelper.sglCost
                                  *Convert.ToDouble(singleNumTB.Text)
                                  *Convert.ToDouble(nightsTB.Text)) +
                                 (MyHelper.dblCost
                                  *Convert.ToDouble(dobleNumTb.Text)
                                  *Convert.ToDouble(nightsTB.Text)) +
                                 (MyHelper.tplCost
                                  *Convert.ToDouble(trpNumTB.Text)
                                  *Convert.ToDouble(nightsTB.Text));
            if (CommonMethods.updateSafe(MyHelper.totalCost, "-") == 0)
            {
                return;
            }

            CommonMethods.insertRoomList(
                Convert.ToInt32(bookCombo.SelectedValue), 
                passNameTB.Text, 
                Convert.ToInt32(singleNumTB.Text), 
                MyHelper.sglCost, MyHelper.sglSalePrice,
                Convert.ToInt32(dobleNumTb.Text),
                MyHelper.dblCost, MyHelper.dblSalePrice,
                Convert.ToInt32(trpNumTB.Text),
                MyHelper.tplCost, MyHelper.tplSalePrice,
                Convert.ToInt32(nightsTB.Text),
                singleNamesTB.Text,
                doubleNamesTB.Text,
                tripleNamesTB.Text
            );

            try
            {
                id = Convert.ToInt32(DB.getData("SELECT MAX(room_id) as mid FROM RoomList")
                    .Rows[0]["mid"]);
            }
            catch
            {
                id = 1;
            }

            CommonMethods.insertTransacation(
                Convert.ToInt32(bookCombo.SelectedValue), 
                id,
                5,
                MyHelper.totalCost,
                "",
                -1
            );



            
            
            popWin.Close();
        }

        private void updateRoom()
        {
            resetReq();
            if (passNameTB.Text.Length == 0)
            {
                req = true;
                passReq.Visibility = Visibility.Visible;
                passReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (singleNumTB.Text.Length == 0)
            {
                req = true;
                singleReq.Visibility = Visibility.Visible;
                singleReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (dobleNumTb.Text.Length == 0)
            {
                req = true;
                dobleNumReq.Visibility = Visibility.Visible;
                dobleNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (trpNumTB.Text.Length == 0)
            {
                req = true;
                trpNumReq.Visibility = Visibility.Visible;
                trpNumReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (singlePriceTB.Text.Length == 0)
            {
                req = true;
                singlePriceReq.Visibility = Visibility.Visible;
                singlePriceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (dblPriceTb.Text.Length == 0)
            {
                req = true;
                dblPriceReq.Visibility = Visibility.Visible;
                dblPriceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (trpPriceTB.Text.Length == 0)
            {
                req = true;
                trpPriceReq.Visibility = Visibility.Visible;
                trpPriceReq.Content = LocalizedLangs.Instance["this_field_required"];
            }
            if (nightsTB.Text.Length == 0)
            {
                req = true;
                nightsReq.Visibility = Visibility.Visible;
                nightsReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

          
            win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;

            if (req) return;


            MyHelper.profit = (MyHelper.sglCost
                                  *Convert.ToDouble(singleNumTB.Text)
                                  *Convert.ToDouble(nightsTB.Text)) +
                                 (MyHelper.dblCost
                                  *Convert.ToDouble(dobleNumTb.Text)
                                  *Convert.ToDouble(nightsTB.Text)) +
                                 (MyHelper.tplCost
                                  *Convert.ToDouble(trpNumTB.Text)
                                  *Convert.ToDouble(nightsTB.Text));

            MyHelper.checkUpdate(Convert.ToInt32(bookCombo.SelectedValue), 
                "room", id, MyHelper.profit, 5);

            if (singlePriceTB.Text.Length > 0) MyHelper.sglCost = Convert.ToDouble(singlePriceTB.Text);
            if (singleSalePriceTB.Text.Length > 0) MyHelper.sglSalePrice = Convert.ToDouble(singleSalePriceTB.Text);

            if (dblPriceTb.Text.Length > 0) MyHelper.dblCost = Convert.ToDouble(dblPriceTb.Text);
            if (dblSalePriceTB.Text.Length > 0) MyHelper.dblSalePrice = Convert.ToDouble(dblSalePriceTB.Text);

            if (trpPriceTB.Text.Length > 0) MyHelper.tplCost = Convert.ToDouble(trpPriceTB.Text);
            if (trpSalePriceTB.Text.Length > 0) MyHelper.tplSalePrice = Convert.ToDouble(trpSalePriceTB.Text);

            CommonMethods.updateRoomList(id, Convert.ToInt32(bookCombo.SelectedValue), 
                passNameTB.Text,
                Convert.ToInt32(singleNumTB.Text),
                MyHelper.sglCost, MyHelper.sglSalePrice,
                Convert.ToInt32(dobleNumTb.Text),
                MyHelper.dblCost, MyHelper.dblSalePrice,
                Convert.ToInt32(trpNumTB.Text),
                MyHelper.tplCost, MyHelper.tplSalePrice,
                Convert.ToInt32(nightsTB.Text),
                singleNamesTB.Text,
                doubleNamesTB.Text,
                tripleNamesTB.Text
            );

            popWin.Close();
        }


        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete RoomList", "Are you Sure?"))
            {
                CommonMethods.deleteRoomList(id);
                popWin.Close();
            }
        }

        private void NightsTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        private void SinglePriceTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void RoomListAddCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
        }
    }
}
