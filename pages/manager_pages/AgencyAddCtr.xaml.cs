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
using Travel_Company.classses;
using Travel_Company.Dictionaries;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for AgencyAddCtr.xaml
    /// </summary>
    public partial class AgencyAddCtr : UserControl
    {
        private PopupWindow popWin;
        public int id = -1;

        public AgencyAddCtr(PopupWindow popWin, int id=-1, int dup=-1)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.id = id;

            if (id > -1)
            {
                setUpdateLayout(id);
            }else if (dup > -1)
            {
                setUpdateLayout(dup);
            }
        }

        private void setUpdateLayout(int id)
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getAggency($" WHERE agency_id={id} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                agenNameTB.Text = CommonMethods.pubRow["agency_name"].ToString();
                agenAddressTB.Text = CommonMethods.pubRow["agency_address"].ToString();
                agenMailTB.Text = CommonMethods.pubRow["agency_mail"].ToString();
                agenMobileTB.Text = CommonMethods.pubRow["agency_mobile"].ToString();
                agenPhoneTB.Text = CommonMethods.pubRow["agency_phone"].ToString();
            }

        }


        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (id == -1)
                    addCompany();
                else
                    updateCompany();
            }));
        }

        private void addCompany()
        {
            if (agenNameTB.Text.Length == 0 || agenAddressTB.Text.Length == 0 
                                            ||  agenMobileTB.Text.Length == 0)
            {
                MessageBox.Show(LocalizedLangs.Instance["fill_required_fields"]);
                
                return;
            }
            CommonMethods.insertAggency(agenNameTB.Text, agenAddressTB.Text, 
                agenMailTB.Text, agenPhoneTB.Text, agenMobileTB.Text);

            popWin.Close();
        }

        private void updateCompany()
        {
            if (agenNameTB.Text.Length == 0 || agenAddressTB.Text.Length == 0 
                ||  agenMobileTB.Text.Length == 0)
            {
                MessageBox.Show(LocalizedLangs.Instance["fill_required_fields"]);
                return;
            }
            CommonMethods.updateAggency(id, agenAddressTB.Text, agenAddressTB.Text, agenMailTB.Text, 
                agenPhoneTB.Text, agenMobileTB.Text);

            popWin.Close();
        }

    }
}
