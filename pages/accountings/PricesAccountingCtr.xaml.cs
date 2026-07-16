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

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for PricesAccountingCtr.xaml
    /// </summary>
    public partial class PricesAccountingCtr : UserControl
    {
        private int id = 0;
        private double avPercent = 0,
            transPercent = 0,
            servicePercent = 0,
            hotelPercent = 0,
            sglPercent = 0,
            dblPercent = 0,
            tplPercent = 0;

        private double avPrice = 0,
            transPrice = 0,
            servicePrice = 0,
            hotelPrice = 0,
            sglPrice = 0,
            dblPrice = 0,
            tplPrice = 0;

        public PricesAccountingCtr()
        {
            InitializeComponent();

            setPrices();
        }

        public void setPrices()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!CommonMethods.checkPrices())
                { 
                    CommonMethods.InsertDefaultPrices();
                }

            CommonMethods.pubRow = CommonMethods.getDefaultPrices().Rows[0];

            id = Convert.ToInt32(CommonMethods.pubRow["price_id"]);
            avPriceTB.Text = CommonMethods.pubRow["price_av"].ToString();
            avPercentTB.Text = CommonMethods.pubRow["price_av_percent"].ToString();

            transportPriceTB.Text = CommonMethods.pubRow["price_transport"].ToString();
            transportPercentTB.Text = CommonMethods.pubRow["price_transport_percent"].ToString();

            servicePriceTB.Text = CommonMethods.pubRow["price_service"].ToString();
            servicePercentTB.Text = CommonMethods.pubRow["price_service_percent"].ToString();

            hotelPriceTB.Text = CommonMethods.pubRow["price_hotel"].ToString();
            hotelPercentTB.Text = CommonMethods.pubRow["price_hotel_percent"].ToString();

            sglPriceTB.Text = CommonMethods.pubRow["price_sgl"].ToString();
            sglPercentTB.Text = CommonMethods.pubRow["price_sgl_percent"].ToString();

            dblPriceTB.Text = CommonMethods.pubRow["price_dbl"].ToString();
            dblPercentTB.Text = CommonMethods.pubRow["price_dbl_percent"].ToString();

            tplPriceTB.Text = CommonMethods.pubRow["price_tpl"].ToString();
            tplPercentTB.Text = CommonMethods.pubRow["price_tpl_percent"].ToString();


            if (Convert.ToDouble(avPriceTB.Text) > 0)
            {
                avRadioPrice.IsChecked = true;
            }else if (Convert.ToDouble(avPercentTB.Text) > 0)
            {
                avRadioPercent.IsChecked = true;
            }

            if (Convert.ToDouble(transportPriceTB.Text) > 0)
            {
                transportRadioPrice.IsChecked = true;
            }else if (Convert.ToDouble(transportPercentTB.Text) > 0)
            {
                transportRadioPercent.IsChecked = true;
            }

            if (Convert.ToDouble(servicePriceTB.Text) > 0)
            {
                serviceRadioPrice.IsChecked = true;
            }else if (Convert.ToDouble(servicePercentTB.Text) > 0)
            {
                serviceRadioPercent.IsChecked = true;
            }

            if (Convert.ToDouble(hotelPriceTB.Text) > 0)
            {
                hotelRadioPrice.IsChecked = true;
            }else if (Convert.ToDouble(hotelPercentTB.Text) > 0)
            {
                hotelRadioPercent.IsChecked = true;
            }

            if (Convert.ToDouble(sglPriceTB.Text) > 0)
            {
                sglRadioPrice.IsChecked = true;
            }else if (Convert.ToDouble(sglPercentTB.Text) > 0)
            {
                sglRadioPercent.IsChecked = true;
            }

            if (Convert.ToDouble(dblPriceTB.Text) > 0)
            {
                dblRadioPrice.IsChecked = true;
            }else if (Convert.ToDouble(dblPercentTB.Text) > 0)
            {
                dblRadioPercent.IsChecked = true;
            }

            if (Convert.ToDouble(tplPriceTB.Text) > 0)
            {
                tplRadioPrice.IsChecked = true;
            }else if (Convert.ToDouble(tplPercentTB.Text) > 0)
            {
                tplRadioPercent.IsChecked = true;
            }
            }), DispatcherPriority.Background);
        }

        private void AvRadioPrice_OnChecked(object sender, RoutedEventArgs e)
        {
            if (avRadioPrice.IsChecked.Value)
            {
                avPriceCon.IsEnabled = true;
                avPercentCon.IsEnabled = false;
            }
            else if(avRadioPercent.IsChecked.Value)
            {
                avPriceCon.IsEnabled = false;
                avPercentCon.IsEnabled = true;
            }

            if (transportRadioPrice.IsChecked.Value)
            {
                transportPriceCon.IsEnabled = true;
                transportPercentCon.IsEnabled = false;
            }
            else if(transportRadioPercent.IsChecked.Value)
            {
                transportPriceCon.IsEnabled = false;
                transportPercentCon.IsEnabled = true;
            }

            if (serviceRadioPrice.IsChecked.Value)
            {
                servicePriceCon.IsEnabled = true;
                servicePercentCon.IsEnabled = false;
            }
            else if(serviceRadioPercent.IsChecked.Value)
            {
                servicePriceCon.IsEnabled = false;
                servicePercentCon.IsEnabled = true;
            }

            if (hotelRadioPrice.IsChecked.Value)
            {
                hotelPriceCon.IsEnabled = true;
                hotelPercentCon.IsEnabled = false;
            }
            else if(hotelRadioPercent.IsChecked.Value)
            {
                hotelPriceCon.IsEnabled = false;
                hotelPercentCon.IsEnabled = true;
            }

            if (sglRadioPrice.IsChecked.Value)
            {
                sglPriceCon.IsEnabled = true;
                sglPercentCon.IsEnabled = false;
            }
            else if(sglRadioPercent.IsChecked.Value)
            {
                sglPriceCon.IsEnabled = false;
                sglPercentCon.IsEnabled = true;
            }

            if (dblRadioPrice.IsChecked.Value)
            {
                dblPriceCon.IsEnabled = true;
                dblPercentCon.IsEnabled = false;
            }
            else if(dblRadioPercent.IsChecked.Value)
            {
                dblPriceCon.IsEnabled = false;
                dblPercentCon.IsEnabled = true;
            }

            if (tplRadioPrice.IsChecked.Value)
            {
                tplPriceCon.IsEnabled = true;
                tplPercentCon.IsEnabled = false;
            }
            else if(tplRadioPercent.IsChecked.Value)
            {
                tplPriceCon.IsEnabled = false;
                tplPercentCon.IsEnabled = true;
            }

        }

        private void update_prices_img_md(object sender, MouseButtonEventArgs e)
        {
            avPercent = 0;
            transPercent = 0;
            servicePercent = 0;
            hotelPercent = 0;
            sglPercent = 0;
            dblPercent = 0;
            tplPercent = 0;

            avPrice = 0;
            transPrice = 0;
            servicePrice = 0;
            hotelPrice = 0;
            sglPrice = 0;
            dblPrice = 0;
            tplPrice = 0;

            if (avRadioPrice.IsChecked.Value)
            {
                if (avPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter aviation Price");
                    return;
                }
                avPrice = Convert.ToDouble(avPriceTB.Text);
            }else if (avRadioPercent.IsChecked.Value)
            {
                if (avPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter aviation percent");
                    return;
                }
                avPercent = Convert.ToDouble(avPercentTB.Text);
            }

            if (transportRadioPrice.IsChecked.Value)
            {
                if (transportPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter transport Price");
                    return;
                }
                transPrice = Convert.ToDouble(transportPriceTB.Text);
            }else if (transportRadioPercent.IsChecked.Value)
            {
                if (avPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter transport percent");
                    return;
                }
                transPercent = Convert.ToDouble(transportPercentTB.Text);
            }


            if (serviceRadioPrice.IsChecked.Value)
            {
                if (servicePriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter service Price");
                    return;
                }
                servicePrice = Convert.ToDouble(servicePriceTB.Text);
            }else if (serviceRadioPercent.IsChecked.Value)
            {
                if (servicePriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter service percent");
                    return;
                }
                servicePercent = Convert.ToDouble(servicePercentTB.Text);
            }

            if (hotelRadioPrice.IsChecked.Value)
            {
                if (hotelPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter hotel Price");
                    return;
                }
                hotelPrice = Convert.ToDouble(hotelPriceTB.Text);
            }else if (hotelRadioPercent.IsChecked.Value)
            {
                if (hotelPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter hotel percent");
                    return;
                }
                hotelPercent = Convert.ToDouble(hotelPercentTB.Text);
            }

            if (sglRadioPrice.IsChecked.Value)
            {
                if (sglPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter sgl Price");
                    return;
                }
                sglPrice = Convert.ToDouble(sglPriceTB.Text);
            }else if (sglRadioPercent.IsChecked.Value)
            {
                if (sglPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter sgl percent");
                    return;
                }
                sglPercent = Convert.ToDouble(sglPercentTB.Text);
            }

            if (dblRadioPrice.IsChecked.Value)
            {
                if (dblPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter dbl Price");
                    return;
                }
                dblPrice = Convert.ToDouble(dblPriceTB.Text);
            }else if (dblRadioPercent.IsChecked.Value)
            {
                if (dblPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter dbl percent");
                    return;
                }
                dblPercent = Convert.ToDouble(dblPercentTB.Text);
            }

            if (tplRadioPrice.IsChecked.Value)
            {
                if (tplPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter tpl Price");
                    return;
                }
                tplPrice = Convert.ToDouble(tplPriceTB.Text);
            }else if (tplRadioPercent.IsChecked.Value)
            {
                if (tplPriceTB.Text.Length == 0)
                {
                    MessageBox.Show("Enter tpl percent");
                    return;
                }
                tplPercent = Convert.ToDouble(tplPercentTB.Text);
            }


            CommonMethods.updateDefaultPrices(id, avPrice, avPercent, transPrice, transPercent, 
                servicePrice, servicePercent, hotelPrice, hotelPercent, sglPrice, sglPercent, 
                dblPrice, dblPercent, tplPrice, tplPercent);

        }
    }
}
