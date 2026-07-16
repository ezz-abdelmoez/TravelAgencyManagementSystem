using System;
using System.Collections.Generic;
using System.Data;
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

namespace Travel_Company.pages.booking_page
{
    /// <summary>
    /// Interaction logic for ClientDetailsCtr.xaml
    /// </summary>
    public partial class ClientDetailsCtr : UserControl
    {
        private PopupWindow popWin;
        private ClientAddCtr clientAddCtr;
        private DataView dataView;
        private DataRowView row;
        int id;
        private string qu = "";
        private string mainQuery;
        public static int fileId = -1;



        public ClientDetailsCtr()
        {
            InitializeComponent();

            setUpProgs();
        }

        private void setUpProgs()
        {
            progCombo.DataContext = CommonMethods.getPrograms();
            progCombo.SelectedIndex = 0;
        }

        private void progCombo_SelectionChanged(object sender, TextChangedEventArgs e)
        {
            BookingCtr.progId = (int)progCombo.SelectedValue;
            fileCombo.DataContext = CommonMethods.getFiles();
            fileCombo.SelectedIndex = 0;
        }

        private void fileCombo_SelectionChanged(object sender, TextChangedEventArgs e)
        {
            if (fileCombo.SelectedIndex > -1)
            {
                BookingCtr.fileId = (int)fileCombo.SelectedValue;
                fileId = (int)fileCombo.SelectedValue;
                setupFilesClients();
            }
        }

        private void setupFilesClients()
        {
            mainQuery = $" WHERE client_file_id="+ fileCombo.SelectedValue;
            refreshClients();
        }

        private void refreshClients()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                dataView = new DataView();
                dataView = CommonMethods.getClients(mainQuery).DefaultView;
                clientListView.DataContext = dataView;
                clientNameCombo.DataContext = dataView;
                total.Text = clientListView.Items.Count.ToString();
            }));
        }

        private void addClientBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Button).IsEnabled = false;
            popWin = new PopupWindow();
            clientAddCtr = new ClientAddCtr(popWin);
            popWin.popupContainer.Children.Add(clientAddCtr);
            popWin.ShowDialog();
            clientNameCombo.DataContext = CommonMethods.getClients().DefaultView;
            (sender as Button).IsEnabled = true;
        }

        private void delete_client_click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Client", "Are you Sure"))
            {
                id = Convert.ToInt32(((sender as Button).DataContext as DataRowView).Row["client_id"]);
                DB.Delete($"DELETE * FROM Clients WHERE client_id={id}");
                refreshClients();
            }
        }

        private void edit_client_click(object sender, RoutedEventArgs e)
        {
            row = (sender as Button).DataContext as DataRowView;

            (sender as Button).IsEnabled = false;
            popWin = new PopupWindow();
            clientAddCtr = new ClientAddCtr(popWin);

            clientAddCtr.fNameTB.Text = row["client_f_name"].ToString();
            clientAddCtr.lNameTB.Text = row["client_l_name"].ToString();
            clientAddCtr.emailTB.Text = row["client_email"].ToString();
            clientAddCtr.passTB.Text = row["client_pass_num"].ToString();
            clientAddCtr.homePhoneTB.Text = row["client_home_phone"].ToString();
            clientAddCtr.faxNumberTB.Text = row["client_fax_num"].ToString();
            clientAddCtr.zipCodeTB.Text = row["client_zip_code"].ToString();
            clientAddCtr.stateTB.Text = row["client_state"].ToString();
            clientAddCtr.noteTB.Text = row["client_notes"].ToString();
            clientAddCtr.mobilPhoneTB.Text = row["client_mobile_phone"].ToString();
            clientAddCtr.countryTB.Text = row["client_country"].ToString();
            clientAddCtr.city.Text = row["client_city"].ToString();
            

            popWin.popupContainer.Children.Add(clientAddCtr);
            popWin.ShowDialog();
            refreshClients();
            clientNameCombo.DataContext = CommonMethods.getClients().DefaultView;
            (sender as Button).IsEnabled = true;


        }

        private void filterClients()
        {
            qu = " AND ";
            if (clientNameCombo.Text.Length > 0)
            {
                qu += $" client_f_name LIKE '{clientNameCombo.Text}' OR " +
                    $"client_l_name LIKE '{clientNameCombo.Text}' ";
            }

            if (qu == " AND ")
                qu = "";

            
            clientListView.DataContext = CommonMethods.getClients(mainQuery+qu).DefaultView;
        }

        private void clientNameCombo_TextChanged(object sender, TextChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                filterClients();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }


        private void BookCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            
        }
    }
}
