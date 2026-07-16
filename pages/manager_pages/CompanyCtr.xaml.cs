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

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for CompanyCtr.xaml
    /// </summary>
    public partial class CompanyCtr : UserControl
    {
        private PopupWindow popWin;
        private CompanyAddCtr companyAddCtr;


        public CompanyCtr()
        {
            InitializeComponent();

            refreshCompanies();
        }

        public void refreshCompanies()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                companyListView.DataContext = CommonMethods.getCompany();
            }), DispatcherPriority.Background);
        }

        private void addCompanyBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Button).IsEnabled = false;
            popWin = new PopupWindow();
            companyAddCtr = new CompanyAddCtr(popWin, this);
            companyAddCtr.update = false;
            companyAddCtr.saveBtn.Content = "Save";
            popWin.popupContainer.Children.Add(companyAddCtr);
            popWin.ShowDialog();

            (sender as Button).IsEnabled = true;
        }

        private void editCompanyBtn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Button).DataContext as DataRowView;

            (sender as Button).IsEnabled = false;
            popWin = new PopupWindow();
            companyAddCtr = new CompanyAddCtr(popWin, this);
            companyAddCtr.update = true;
            companyAddCtr.id = Convert.ToInt32(row["CoId"]);
            companyAddCtr.saveBtn.Content = "Update";

            companyAddCtr.companyNameTB.Text = Convert.ToString(row["co_name"]);
            companyAddCtr.companyAddressTB.Text = Convert.ToString(row["co_address"]);
            companyAddCtr.compLocationTB.Text = Convert.ToString(row["co_location"]);
            companyAddCtr.companyPhoneTB.Text = Convert.ToString(row["co_phone"]);
            companyAddCtr.companyMobileTB.Text = Convert.ToString(row["co_mobile"]);
            companyAddCtr.companyMailTB.Text = Convert.ToString(row["co_mail"]);
            companyAddCtr.companyWebTB.Text = Convert.ToString(row["co_webiste"]);


            popWin.popupContainer.Children.Add(companyAddCtr);
            popWin.ShowDialog();
            (sender as Button).IsEnabled = true;
        }

        private void deleteCompanyBtn_Click(object sender, RoutedEventArgs e)
        {
            int id = Convert.ToInt32(((sender as Button).DataContext as DataRowView).Row["co_id"]);
            DB.Delete($"DELETE * FROM Company WHERE co_id={id}");
            refreshCompanies();
        }

    }
}
