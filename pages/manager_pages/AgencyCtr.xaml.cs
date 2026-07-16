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
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.pages.controller;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for AgencyCtr.xaml
    /// </summary>
    public partial class AgencyCtr : UserControl
    {
        private ManagerController mgCtr;
        private PopupWindow popWin;
        private AgencyAddCtr agencyAddCtr;


        public AgencyCtr(ManagerController mgCtr=null)
        {
            InitializeComponent();
            this.mgCtr = mgCtr;

            refreshAgency();
        }


        public void refreshAgency()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                agencyListView.DataContext = CommonMethods.getAggency();
            }), DispatcherPriority.Background);
        }

        private void addAgencyBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            agencyAddCtr = new AgencyAddCtr(popWin);
            popWin.popupContainer.Children.Add(agencyAddCtr);
            popWin.ShowDialog();

            (sender as Border).IsEnabled = true;
        }

        private void editAgencyBtn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            agencyAddCtr = new AgencyAddCtr(popWin, Convert.ToInt32(row["agency_id"]));
            popWin.popupContainer.Children.Add(agencyAddCtr);
            popWin.ShowDialog();
            (sender as Border).IsEnabled = true;
        }

        private void deleteAgencyBtn_Click(object sender, RoutedEventArgs e)
        {
            int id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["agency_id"]);
            DB.Delete($"DELETE * FROM Aggency WHERE agency_id={id}");
            refreshAgency();
        }

        private void copyAgencyBtn_Click(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            agencyAddCtr = new AgencyAddCtr(popWin, -1, Convert.ToInt32(row["agency_id"]));
            popWin.popupContainer.Children.Add(agencyAddCtr);
            popWin.ShowDialog();
            (sender as Border).IsEnabled = true;
        }

        private void RefreshTask_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            //mgCtr.agencyCtr = null;
            //mgCtr.showPage(4);
        }
    }
}
