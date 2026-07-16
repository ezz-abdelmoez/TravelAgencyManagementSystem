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
using Travel_Company.Dictionaries;

namespace Travel_Company.pages.prog
{
    /// <summary>
    /// Interaction logic for AddTrProgCtr.xaml
    /// </summary>
    public partial class AddTrProgCtr : UserControl
    {

        private int id;
        private Window win;
        private bool req = false;

        public AddTrProgCtr(int id=-1, int dup =-1)
        {
            InitializeComponent();

            this.id = id;

            bookCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ");
            progCombo.DataContext = CommonMethods.getPrograms();

            if (id > -1)
            {
                setLayout(id);
            }else if (dup > -1)
            {
                setLayout(dup);
            }
        }



        private void setLayout(int idd)
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getProgs($" WHERE tp_id={idd} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                qtyTB.Text = CommonMethods.pubRow["tp_qty"].ToString();

                bookCombo.SelectedValue = CommonMethods.pubRow["booking_id"].ToString();
                bookCombo.SelectedIndex = 
                    bookCombo.Items.IndexOf(CommonMethods.pubRow["booking_name"]);

                progCombo.SelectedValue = CommonMethods.pubRow["prog_id"].ToString();
                progCombo.SelectedIndex = 
                    progCombo.Items.IndexOf(CommonMethods.pubRow["prog_name"]);

                notesTB.Text = CommonMethods.pubRow["tp_notes"].ToString();
            }
        }



        private void saveBtn_Click(object sender, RoutedEventArgs e)
        {
         
            if (id == -1)
                addProgram();
            else
                updateProgram();
          
        }


        private void SaveBtn_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (id == -1)
                    addProgram();
                else
                    updateProgram();
            }
        }

        private void addProgram()
        {
            reqReset();
            if(bookCombo.SelectedIndex == -1)
            {
                req = true;
                bookReq.Visibility = Visibility.Visible;
                bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if(progCombo.SelectedIndex == -1)
            {
                req = true;
                progReq.Visibility = Visibility.Visible;
                progReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }


            if (req)
            {
                return;
            }

         

            CommonMethods.dataRowView = progCombo.SelectedItem as DataRowView;

            if (CommonMethods.dataRowView["total_buy"] is DBNull)
            {
                CommonMethods.dataRowView["total_buy"] = 0;
            }

            if (CommonMethods.dataRowView["total_sale"] is DBNull)
            {
                CommonMethods.dataRowView["total_sale"] = 0;
            }

            MyHelper.profit = Convert.ToDouble( CommonMethods.dataRowView["total_buy"]) 
                              * Convert.ToDouble(qtyTB.Text);
            if (CommonMethods.updateSafe(MyHelper.profit, "-") == 0)
            {
                return;
            }

           

            CommonMethods.insertProgs(
                Convert.ToInt32(progCombo.SelectedValue), 
                Convert.ToInt32(bookCombo.SelectedValue), 
                Convert.ToInt32(qtyTB.Text), 
                Convert.ToDouble( CommonMethods.dataRowView["total_buy"]),
                Convert.ToDouble( CommonMethods.dataRowView["total_sale"]),
                notesTB.Text
                );

            try
            {
                id = Convert.ToInt32(DB.getData("SELECT MAX(tp_id) as avId FROM TrProgram")
                    .Rows[0]["avId"]);
            }
            catch
            {
                id = 1;
            }

            CommonMethods.insertTransacation(
                Convert.ToInt32(bookCombo.SelectedValue), 
                id,
                0,
                MyHelper.profit,
                "",
                -1
            );

            win.Close();
        }

        private void reqReset()
        {
            req = false;
            bookReq.Visibility = Visibility.Collapsed;
            progReq.Visibility = Visibility.Collapsed;
            qtyReq.Visibility = Visibility.Collapsed;
        }

        private void updateProgram()
        {
            reqReset();
            if(bookCombo.SelectedIndex == -1)
            {
                req = true;
                bookReq.Visibility = Visibility.Visible;
                bookReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if(progCombo.SelectedIndex == -1)
            {
                req = true;
                progReq.Visibility = Visibility.Visible;
                progReq.Content = LocalizedLangs.Instance["this_field_required"];
            }

            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyReq.Visibility = Visibility.Visible;
                qtyReq.Content = LocalizedLangs.Instance["this_field_required"];
            }


            if (req)
            {
                return;
            }



            CommonMethods.dataRowView = progCombo.SelectedItem as DataRowView;

            
            if (CommonMethods.dataRowView["total_buy"] is DBNull)
            {
                CommonMethods.dataRowView["total_buy"] = 0;
            }
            if (CommonMethods.dataRowView["total_sale"] is DBNull)
            {
                CommonMethods.dataRowView["total_sale"] = 0;
            }

            MyHelper.profit = Convert.ToDouble( CommonMethods.dataRowView["total_buy"]) 
                              * Convert.ToDouble(qtyTB.Text);

            MyHelper.checkUpdate(Convert.ToInt32(bookCombo.SelectedValue), 
                "prog", id, MyHelper.profit, 0);

            CommonMethods.updateProgs(
                id,
                Convert.ToInt32(progCombo.SelectedValue), 
                Convert.ToInt32(bookCombo.SelectedValue), 
                Convert.ToInt32(qtyTB.Text), 
                Convert.ToDouble( CommonMethods.dataRowView["total_buy"]),
                Convert.ToDouble( CommonMethods.dataRowView["total_sale"]),
                notesTB.Text
            );

            win.Close();
        
        }


        private void AddTrProgCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            win = Window.GetWindow(this);
            win.ResizeMode = ResizeMode.NoResize;
            win.SizeToContent = SizeToContent.WidthAndHeight;
            win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private void QtyTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        
    }
}
