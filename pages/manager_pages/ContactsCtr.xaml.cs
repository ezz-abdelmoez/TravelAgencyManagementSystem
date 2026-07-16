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
using Travel_Company.pages.controller;
using Travel_Company.pages.emp;
using Travel_Company.pages.sub_controller;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for ContactsCtr.xaml
    /// </summary>
    public partial class ContactsCtr : UserControl
    {
        private EmployeesController employeesController;
        private PopupWindow popWin;
        private ContactDetailsController contactDetailsCtr;
        private DataView dataView;

        public ContactsCtr(EmployeesController employeesController)
        {
            InitializeComponent();
            this.employeesController = employeesController;

            refreshContacts();
        }


        #region ContactsTab
        private void newContactBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;

            popWin = new PopupWindow();
            contactDetailsCtr = new ContactDetailsController(popWin);
            popWin.popupContainer.Children.Add(contactDetailsCtr);
            popWin.ShowDialog();
            (sender as Border).IsEnabled = true;

            refreshContacts();
        }

        public void refreshContacts()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                dataView = new DataView();
                dataView = CommonMethods.getContacts().DefaultView;
                contactsListView.DataContext = dataView;
                contactNameCombo.DataContext = dataView;
                mobilePhoneCombo.DataContext = dataView;
                stateCombo.DataContext = CommonMethods.getContacts("", "", 
                    " SELECT contact_state FROM Contacts GROUP BY contact_state ORDER BY contact_state ").DefaultView;
                cityCombo.DataContext = CommonMethods.getContacts("", "", 
                    " SELECT contact_city FROM Contacts GROUP BY contact_city ORDER BY contact_city ").DefaultView;;
                countryCombo.DataContext = CommonMethods.getContacts("", "", 
                    " SELECT contact_country FROM Contacts GROUP BY contact_country ORDER BY contact_country ").DefaultView;;
                totalNumTB.Text = contactsListView.Items.Count.ToString();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void editContactBtn_OnClick(object sender, RoutedEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;

            popWin = new PopupWindow();
            contactDetailsCtr = new ContactDetailsController(popWin, (int)row["contact_id"]);
            popWin.popupContainer.Children.Add(contactDetailsCtr);
            popWin.ShowDialog();
            (sender as Border).IsEnabled = true;

            refreshContacts();
        }

        private void deleteContactBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Contact", "Are you sure?"))
            {
                int id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["contact_id"]);
                CommonMethods.deleteContact(id);
                refreshContacts();
            }
        }


        #endregion

        private void filterContact()
        {
            string city = "", country = "", phone = "", name = "", state="";

            if (cityCombo.Text.Length > 0) city = cityCombo.Text;
            else city = "";

            if (stateCombo.Text.Length > 0) state = stateCombo.Text;
            else state = "";

            if(countryCombo.Text.Length > 0) country = countryCombo.Text;
            else country = "";

            if (contactNameCombo.Text.Length > 0) name = contactNameCombo.Text;
            else name = "";

            if (mobilePhoneCombo.Text.Length > 0) phone = mobilePhoneCombo.Text;
            else phone = "";
            
            dataView = new DataView();
            dataView = DBFilter.filterContact(name, city, state, country, phone).DefaultView;
            contactsListView.DataContext = dataView;
            totalNumTB.Text = contactsListView.Items.Count.ToString();
        }

        private void mobilePhoneCombo_TextChanged(object sender, TextChangedEventArgs e)
        {
            filterContact();
        }

        private void RefreshContact_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            employeesController.contactsCtr = null;
            employeesController.showPage(0);
        }

        private void copyContactBtn_OnClick(object sender, MouseButtonEventArgs e)
        {
            DataRowView row = (sender as Border).DataContext as DataRowView;
            (sender as Border).IsEnabled = false;

            popWin = new PopupWindow();
            contactDetailsCtr = new ContactDetailsController(popWin, -1,Convert.ToInt32(row["contact_id"]));
            popWin.popupContainer.Children.Add(contactDetailsCtr);
            popWin.ShowDialog();
            (sender as Border).IsEnabled = true;
            refreshContacts();
        }
    }
}
