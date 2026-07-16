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
    /// Interaction logic for HintedTextBox.xaml
    /// </summary>
    public partial class HintedTextBox : UserControl
    {
        private string hint;
        public string Hint
        {
            get { return hint; }
            set
            {
                hint = value;
                placeholderTb.Text = hint;
            }
        }

        private string text;
        public string Text
        {
            get { return text; }
            set
            {
                text = value;
                txtSearch.Text = text;
            }
        }



        public HintedTextBox()
        {
            InitializeComponent();
        }

        private void TxtSearch_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            text = txtSearch.Text;
        }
    }
}
