using System;
using System.Collections.Generic;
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
using System.Windows.Threading;
using Travel_Company.classses;
using ListView = System.Windows.Controls.ListView;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.add_controller
{
    /// <summary>
    /// Interaction logic for AddFileCtr.xaml
    /// </summary>
    public partial class AddFileCtr : UserControl
    {
        private PopupWindow popWin;
        public int id = -1;
        

        private OpenFileDialog openFileDialog;
        private string img="", imgPath="";

        public AddFileCtr(PopupWindow popWin, int id=-1)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.id = id;

            if (id != -1)
            {
                //saveBtn.Content = "Update";
                setUpdateLayout();
            }
            else
            {
                deleteBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void setUpdateLayout()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = CommonMethods.getFiles($" WHERE file_id={id} ");
                if (CommonMethods.pubTable.Rows.Count > 0)
                {
                    CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];

                    fileNameTB.Text = CommonMethods.pubRow["file_name"].ToString();
                    //agentNameTB.Text = CommonMethods.pubRow["file_agent_name"].ToString();
                    //coName.Text = CommonMethods.pubRow["file_co_name"].ToString();
                    coAddress.Text = CommonMethods.pubRow["file_co_address"].ToString();
                    mailTB.Text = CommonMethods.pubRow["file_co_mail"].ToString();
                    //typeTB.Text = CommonMethods.pubRow["file_type"].ToString();
                    mobileTB.Text = CommonMethods.pubRow["file_co_mobile"].ToString();
                    phoneTB.Text = CommonMethods.pubRow["file_co_phone"].ToString();
                    websiteTB.Text = CommonMethods.pubRow["file_co_website"].ToString();
                    notesTB.Text = CommonMethods.pubRow["file_notes"].ToString();

                    try
                    {
                        logo.Source = new BitmapImage(new Uri(CommonMethods.pubRow["file_logo"].ToString()));
                    }
                    catch(Exception ex)
                    {   
                        //MessageBox.Show(ex.Message);
                    }
                }
            }), DispatcherPriority.Background);
        }

        private void cancelBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            popWin.Close();
        }

        private void saveBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (id == -1)
                    addFile();
                else
                    updateFile();
            }));
        }

        private void addFile()
        {
            if (fileNameTB.Text.Length == 0 
                                            || phoneTB.Text.Length == 0 
                                            || mobileTB.Text.Length == 0)
            {
                MessageBox.Show("Please fill all required Field");
                return;
            }
            CommonMethods.insertFile(fileNameTB.Text, notesTB.Text, 
                "", notesTB.Text, 
                "", coAddress.Text, mailTB.Text, mobileTB.Text, 
                phoneTB.Text, websiteTB.Text, img, imgPath);

            popWin.Close();
        }

        private void updateFile()
        {
            if (fileNameTB.Text.Length == 0 
                || phoneTB.Text.Length == 0 || mobileTB.Text.Length == 0)
            {
                MessageBox.Show("Please fill all required Field");
                return;
            }
            CommonMethods.updateFile(id, fileNameTB.Text, notesTB.Text,
                "", "", 
                "", coAddress.Text, mailTB.Text, mobileTB.Text,
                phoneTB.Text, websiteTB.Text, 
                img, imgPath);

            popWin.Close();
        }

        private void pick_img_btn_click(object sender, RoutedEventArgs e)
        {
            logo.Source = null;
            img = "";
            openFileDialog = MyHelper.pickImage();
            try
            {
                if (openFileDialog != null)
                {
                    imgPath = Path.GetDirectoryName(openFileDialog.FileName);
                    logo.Source = new BitmapImage(new Uri(openFileDialog.FileName));
                    img = openFileDialog.SafeFileName;
                }
            }catch(Exception) {}
        }

        private void clear_img_btn_click(object sender, RoutedEventArgs e)
        {
            logo.Source = null;
            img = "";
        }

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete File", "Are you sure"))
            {
                CommonMethods.deleteFile(id);
                popWin.Close();
            }
        }

        private void MobileTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }
    }
}
