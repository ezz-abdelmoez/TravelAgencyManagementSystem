using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.booking_page
{
    /// <summary>
    /// Interaction logic for ClientAddCtr.xaml
    /// </summary>
    public partial class ClientAddCtr : UserControl
    {
        private PopupWindow popWin;
        private string gen = "male";

        private int clientId=-1;


        private string imgName;
        private string img;
        private OpenFileDialog openFileDialog;

        public ClientAddCtr(PopupWindow popWin, int clientId=-1, int dup=-1)
        {
            InitializeComponent();

            this.popWin = popWin;
            this.clientId = clientId;

            bookingCombo.DataContext = CommonMethods.getBookings();

            if (clientId > 0)
            {
                setUpdateLayout(clientId);
            }else if (dup > 0)
            {
                setUpdateLayout(dup);
            }
        }

        private void setUpdateLayout(int ID)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = CommonMethods.getClients($" WHERE client_id={ID} ");
                if (CommonMethods.pubTable.Rows.Count > 0)
                {
                    CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];

                    fNameTB.Text = CommonMethods.pubRow["client_f_name"].ToString();
                    lNameTB.Text = CommonMethods.pubRow["client_l_name"].ToString();
                    emailTB.Text = CommonMethods.pubRow["client_email"].ToString();
                    passTB.Text = CommonMethods.pubRow["client_pass_num"].ToString();
                    homePhoneTB.Text = CommonMethods.pubRow["client_home_phone"].ToString();
                    faxNumberTB.Text = CommonMethods.pubRow["client_fax_num"].ToString();
                    zipCodeTB.Text = CommonMethods.pubRow["client_zip_code"].ToString();
                    stateTB.Text = CommonMethods.pubRow["client_state"].ToString();
                    noteTB.Text = CommonMethods.pubRow["client_notes"].ToString();
                    mobilPhoneTB.Text = CommonMethods.pubRow["client_mobile_phone"].ToString();
                    countryTB.Text = CommonMethods.pubRow["client_country"].ToString();
                    city.Text = CommonMethods.pubRow["client_city"].ToString();
                    bookingCombo.SelectedValue = CommonMethods.pubRow["client_booking_id"].ToString();
                    try
                    {
                        clientImg.Source = new BitmapImage(
                            new Uri(CommonMethods.pubRow["client_img"].ToString()));
                    }
                    catch{}
                }
            }));
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
        
            if (clientId == -1)
            {
                addClient();
            }
            else
            {
                updateClient();
            }
            
        }

        private void SaveBtn_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (clientId == -1)
                {
                    addClient();
                }
                else
                {
                    updateClient();
                }
            }
        }

        private void addClient()
        {
            if (fNameTB.Text.Length == 0
                || lNameTB.Text.Length == 0 ||
                passTB.Text.Length == 0 ||
                city.Text.Length == 0
                || stateTB.Text.Length == 0 ||
                countryTB.Text.Length == 0 ||
                mobilPhoneTB.Text.Length == 0)
            {
                MessageBox.Show("Fill All Fields");
                return;
            }

            
            if(maleRadio.IsChecked== true)
            {
                gen = "male";
            }
            else
            {
                gen = "female";
            }

            CommonMethods.insertClient(
                fNameTB.Text, lNameTB.Text, homePhoneTB.Text, 
                mobilPhoneTB.Text,
                passTB.Text, Convert.ToInt32(bookingCombo.SelectedValue),
                MainWindow.userId, 
                city.Text, countryTB.Text, zipCodeTB.Text, faxNumberTB.Text, 
                noteTB.Text, emailTB.Text, 
                gen, stateTB.Text, img, imgName);

            popWin.Close();
        }

        private void updateClient()
        {
            if (fNameTB.Text.Length == 0 
                || lNameTB.Text.Length == 0 ||
                passTB.Text.Length == 0 || 
                city.Text.Length == 0 
                || stateTB.Text.Length == 0 ||
                 countryTB.Text.Length == 0 ||
                 mobilPhoneTB.Text.Length == 0 )
            {
                MessageBox.Show("Fill All Fields");
                return;
            }

            if (maleRadio.IsChecked == true)
            {
                gen = "male";
            }
            else
            {
                gen = "female";
            }


            CommonMethods.updateClient(
                clientId, fNameTB.Text, lNameTB.Text,
                homePhoneTB.Text, mobilPhoneTB.Text,
                passTB.Text, Convert.ToInt32(bookingCombo.SelectedValue), 
                MainWindow.userId, 
                city.Text, countryTB.Text, zipCodeTB.Text, faxNumberTB.Text,
                noteTB.Text, emailTB.Text, 
                gen, stateTB.Text, img, imgName);

            popWin.Close();
        }

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if(CommonMethods.beSure("Delete Client", "Are you Sure"))
            {
                CommonMethods.deleteClient(clientId);
            }
        }


        private void image_pick_btn_click(object sender, RoutedEventArgs e)
        {
            openFileDialog = MyHelper.pickImage();
            if (openFileDialog != null)
            {
                imgName = openFileDialog.SafeFileName;
                img = Path.GetDirectoryName(openFileDialog.FileName);
                clientImg.Source = new BitmapImage(new Uri(openFileDialog.FileName));
            }
        }

        private void HomePhoneTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

      
    }
}
