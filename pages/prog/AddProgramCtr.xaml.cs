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
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using Travel_Company.pages.manager_pages;
using ListBox = System.Windows.Controls.ListBox;

namespace Travel_Company.pages.add_controller
{
    /// <summary>
    /// Interaction logic for AddProgramCtr.xaml
    /// </summary>
    public partial class AddProgramCtr : UserControl
    {
        private PopupWindow popWin;
        public int id = -1;
        private bool req=false;
        

        public AddProgramCtr(PopupWindow popWin, int id=-1)
        {
            InitializeComponent();
            
            this.id = id;
            this.popWin = popWin;

            // bookCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ");

            if (id > -1)
            {
                setLayout();
            }

           
        }

        private void setLayout()
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getPrograms($" WHERE prog_id={id} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                progNameTB.Text = CommonMethods.pubRow["prog_name"].ToString();
                // progTypeTB.Text = CommonMethods.pubRow["prog_type"].ToString();
                // bookCombo.SelectedValue = CommonMethods.pubRow["booking_id"].ToString();
                // bookCombo.SelectedIndex = 
                //     bookCombo.Items.IndexOf(CommonMethods.pubRow["booking_name"]);
                //progPriceTB.Text = CommonMethods.pubRow["prog_buy_price"].ToString();
                notesTB.Text = CommonMethods.pubRow["prog_notes"].ToString();
            }
        }



        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (id == -1)
                addProgram();
            else
                updateProgram();
        
        }

        private void AddProgramCtr_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (id == -1)
                addProgram();
            else
                updateProgram();
        }

        private void addProgram()
        {
            reqReset();
            // if(bookCombo.SelectedIndex == -1)
            // {
            //     req = true;
            //     bookReq.Visibility = Visibility.Visible;
            //     bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            // }

            if (progNameTB.Text.Length == 0)
            {
                req = true;
                nameReq.Visibility = Visibility.Visible;
                nameReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (progTypeTB.Text.Length == 0)
            {
                req = true;
                typeReq.Visibility = Visibility.Visible;
                typeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }


            if (req)
            {
                return;
            }

            CommonMethods.insertProgrem(progNameTB.Text, progTypeTB.Text, notesTB.Text);

           popWin.Close();
        }

        private void reqReset()
        {
            req = false;
            nameReq.Visibility = Visibility.Collapsed;
            typeReq.Visibility = Visibility.Collapsed;
            bookReq.Visibility = Visibility.Collapsed;
        }

        private void updateProgram()
        {
            reqReset();

            // if(bookCombo.SelectedIndex == -1)
            // {
            //     req = true;
            //     bookReq.Visibility = Visibility.Visible;
            //     bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            // }

            if (progNameTB.Text.Length == 0)
            {
                req = true;
                nameReq.Visibility = Visibility.Visible;
                nameReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (progTypeTB.Text.Length == 0)
            {
                req = true;
                typeReq.Visibility = Visibility.Visible;
                typeReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

           

            if (req)
            {
                return;
            }
            CommonMethods.updateProgrames(id, progNameTB.Text, progTypeTB.Text, notesTB.Text);
            popWin.Close();
        
        }

        private void delete_btn_click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Program", "Are you sure?"))
            {
                CommonMethods.deleteProgram(id);
                popWin.Close();
            }
        }

        private void AddProgramCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            var win = Window.GetWindow(this);
            win.ResizeMode = ResizeMode.NoResize;
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

       
    }
}
