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

namespace Travel_Company.cust_report
{
    /// <summary>
    /// Interaction logic for BookReportCtr.xaml
    /// </summary>
    public partial class BookReportCtr : UserControl
    {
        public BookReportCtr()
        {
            InitializeComponent();

            roomListView.DataContext = CommonMethods.getRoomlist();
        }
    }
}
