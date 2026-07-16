using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Travel_Company.classses;
using Travel_Company.pages.controller;
using Travel_Company.pages.manager_pages;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.sub_controller
{
    /// <summary>
    /// Interaction logic for ContactDetailsController.xaml
    /// </summary>
    public partial class ContactDetailsController : UserControl
    {
        private PopupWindow popWin;
        public int contactId = -1;

        private string imgName="";
        private string img="";
        private OpenFileDialog openFileDialog;

        public ContactDetailsController(PopupWindow popWin, int contactId=-1, int dup=-1)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.contactId = contactId;

            if (contactId > -1)
            {
                setUpdateLayout(contactId);
            }else if (dup > -1)
            {
                setUpdateLayout(dup);
            }
        }

        private void setUpdateLayout(int contactID)
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getContacts($" WHERE contact_id={contactID} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                contactId = Convert.ToInt32(CommonMethods.pubRow["contact_id"]);
                companyTB.Text = Convert.ToString(CommonMethods.pubRow["contact_company"]);
                fNameTB.Text = Convert.ToString(CommonMethods.pubRow["contact_f_name"]);
                lNameTB.Text = Convert.ToString(CommonMethods.pubRow["contact_l_name"]);
                emailTB.Text = Convert.ToString(CommonMethods.pubRow["contact_email"]);
                jobTitleTB.Text = Convert.ToString(CommonMethods.pubRow["contact_job_title"]);
                businessPhoneTB.Text = Convert.ToString(CommonMethods.pubRow["contact_business_phone"]);
                homePhoneTB.Text = Convert.ToString(CommonMethods.pubRow["contact_home_phone"]);
                mobilPhoneTB.Text = Convert.ToString(CommonMethods.pubRow["contact_mobile_phone"]);
                faxNumberTB.Text = Convert.ToString(CommonMethods.pubRow["contact_fax_num"]);
                street.Text = Convert.ToString(CommonMethods.pubRow["contact_address"]);
                city.Text = Convert.ToString(CommonMethods.pubRow["contact_city"]);
                stateTB.Text = Convert.ToString(CommonMethods.pubRow["contact_state"]);
                zipCodeTB.Text = Convert.ToString(CommonMethods.pubRow["contact_zip_code"]);
                countryTB.Text = Convert.ToString(CommonMethods.pubRow["contact_country"]);
                webPageTB.Text = Convert.ToString(CommonMethods.pubRow["contact_webpage"]);
                noteTB.Text = Convert.ToString(CommonMethods.pubRow["contact_notes"]);
                try
                {
                    iconImg.Source = new BitmapImage(new Uri(CommonMethods.pubRow["contact_img"].ToString()));
                }catch{}
            }
        }

        // add new contact
        private void addNewContact()
        {
            if (fNameTB.Text.Length == 0 || lNameTB.Text.Length == 0 
                                         || jobTitleTB.Text.Length == 0
                                         || mobilPhoneTB.Text.Length ==0)
                MessageBox.Show("Enter first name, last name, job titl, and mobile phone");
            else 
            {
                CommonMethods.insertContacts(
                    fNameTB.Text, lNameTB.Text, companyTB.Text,  
                    emailTB.Text, jobTitleTB.Text, 
                    businessPhoneTB.Text, homePhoneTB.Text, mobilPhoneTB.Text, 
                    faxNumberTB.Text, street.Text, 
                    city.Text, stateTB.Text, zipCodeTB.Text, countryTB.Text, 
                    webPageTB.Text, noteTB.Text,
                    img, imgName
                    );

                popWin.Close();
            }
        }

        private void updateContact()
        {
            if (fNameTB.Text.Length == 0 || lNameTB.Text.Length == 0 
                                         || jobTitleTB.Text.Length == 0
                                         || mobilPhoneTB.Text.Length ==0)
                MessageBox.Show("Enter first name, last name, job title, and mobile phone");
            else 
            {
                CommonMethods.updateContacts(contactId, fNameTB.Text, 
                    lNameTB.Text, companyTB.Text,  emailTB.Text, jobTitleTB.Text, 
                    businessPhoneTB.Text, homePhoneTB.Text, 
                    mobilPhoneTB.Text, faxNumberTB.Text, street.Text, 
                    city.Text, stateTB.Text, zipCodeTB.Text, countryTB.Text, 
                    webPageTB.Text, noteTB.Text, img, imgName);


                popWin.Close();
            }
            
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (contactId == -1)
                    addNewContact();
                else
                    updateContact();
            }));
        }

        private void pick_img_click(object sender, RoutedEventArgs e)
        {
            openFileDialog = MyHelper.pickImage();
            if (openFileDialog != null)
            {
                imgName = openFileDialog.SafeFileName;
                img = Path.GetDirectoryName(openFileDialog.FileName);
                iconImg.Source = new BitmapImage(new Uri(openFileDialog.FileName));;
            }
        }

        private void BusinessPhoneTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }
    }
}
