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

namespace Travel_Company.cust_ctr
{
    /// <summary>
    /// Interaction logic for TopHitTextBox.xaml
    /// </summary>
    public partial class TopHitTextBox : UserControl
    {
        private int txtWidth;

        public int TxtWidth
        {
            get { return txtWidth; }
            set { txtWidth = value; }
        }

        private bool isreq;

        public bool IsReq
        {
            get { return isreq; }
            set { isreq = value; }
        }


        private string hintTxt;

        public string HintText
        {
            get { return hintTxt; }
            set
            {
                hintTxt = value;
                placeHolderTB.Content = hintTxt;
            }
        }

        private string mainTxt;

        public string Text
        {
            get { return mainTxt != null ? mainTxt : ""; }
            set
            {
                mainTxt = value;
                txtSearch.Text = mainTxt;
            }
        }



        public TopHitTextBox()
        {
            InitializeComponent();
        }

        private void TxtSearch_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            mainTxt = txtSearch.Text;
        }
    }
}
