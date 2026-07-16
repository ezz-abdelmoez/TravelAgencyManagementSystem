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
    /// Interaction logic for TopDatePicker.xaml
    /// </summary>
    public partial class TopDatePicker : UserControl
    {
        

        private DateTime selectDateTime;

        public DateTime SelectDateTime
        {
            get { return selectDateTime; }
            set { selectDateTime = value; }
        }



        public TopDatePicker()
        {
            InitializeComponent();
        }
    }
}
