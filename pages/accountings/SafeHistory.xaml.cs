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

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for SafeHistory.xaml
    /// </summary>
    public partial class SafeHistory : UserControl
    {
        public SafeHistory()
        {
            InitializeComponent();

            safeHistListView.DataContext = DB.getData("SELECT SafeBalance.*, Users.user_name FROM " +
                                                      "SafeBalance LEFT JOIN Users ON " +
                                                      "SafeBalance.b_added_by=Users.user_id").DefaultView;
        }
    }
}
