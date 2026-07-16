using System;
using System.Collections.Generic;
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

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for CompanyAddCtr.xaml
    /// </summary>
    public partial class CompanyAddCtr : UserControl
    {
        private PopupWindow popWin;
        public bool update = false;
        private CompanyCtr companyCtr;
        public int id = -1;


        public CompanyAddCtr(PopupWindow popWin, CompanyCtr companyCtr)
        {
            InitializeComponent();

            this.popWin = popWin;
            this.companyCtr = companyCtr;
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!update)
                    addCompany();
                else
                    updateCompany();
            }));
        }

        private void addCompany()
        {
            if (companyNameTB.Text.Length == 0 || companyAddressTB.Text.Length == 0 || companyPhoneTB.Text.Length == 0
                || companyMobileTB.Text.Length == 0 || compLocationTB.Text.Length == 0 || companyMailTB.Text.Length == 0 || companyWebTB.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }
            DB.Insert("INSERT INTO Company(co_name, co_address, co_mail, co_mobile, " +
                "co_phone, co_website, co_locaiton) " +
                $"VALUES('{companyNameTB.Text}', '{companyAddressTB.Text}', '{companyMailTB.Text}', " +
                $" '{companyMobileTB.Text}'," +
                $"'{companyPhoneTB.Text}', '{companyWebTB.Text}', '{compLocationTB.Text}')");

            companyCtr.refreshCompanies();
        }

        private void updateCompany()
        {
            if (companyNameTB.Text.Length == 0 || companyAddressTB.Text.Length == 0 || companyPhoneTB.Text.Length == 0
                || companyMobileTB.Text.Length == 0 || compLocationTB.Text.Length == 0 || companyMailTB.Text.Length == 0 || companyWebTB.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }
            DB.Update($"UPDATE Company SET co_name='{companyNameTB.Text}', " +
                $"co_address='{companyAddressTB.Text}', co_mail='{companyMailTB.Text}', " +
                $"co_mobile='{companyMobileTB.Text}', co_phone='{companyPhoneTB.Text}', " +
                $"co_website='{companyWebTB.Text}', co_location='{compLocationTB.Text}'" +
                $"  WHERE co_id={id}");

            companyCtr.refreshCompanies();
        }


    }
}
