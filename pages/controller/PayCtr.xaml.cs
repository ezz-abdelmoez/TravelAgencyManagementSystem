using System;
using System.Collections.Generic;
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
using Travel_Company.classses;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for PayCtr.xaml
    /// </summary>
    public partial class PayCtr : UserControl
    {
        private Action<double> payAction;
        private bool isPay = false;

        public PayCtr(Action<double> payAction, string paidValue)
        {
            InitializeComponent();

            this.payAction = payAction;

            reqValue.Content = "( " + paidValue + " )";
        }

        private void get_value_to_pay_click(object sender, RoutedEventArgs e)
        {
            if(valueTB.Text.Length > 0  
               && Convert.ToDouble(valueTB.Text) > 0
               )
            {
                Window.GetWindow(this).Close();
                payAction.Invoke(Convert.ToDouble(valueTB.Text));
            }
        }

        private void ValueTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void PayCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            var win = Window.GetWindow(this);
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.SizeToContent = SizeToContent.Manual;
            win.ResizeMode = ResizeMode.NoResize;
            win.Closing += onCloseWin;
        }

        private void onCloseWin(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //MessageBox.Show("closing");
        }
    }
}
