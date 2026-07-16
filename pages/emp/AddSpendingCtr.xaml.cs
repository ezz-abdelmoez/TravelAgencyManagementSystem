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
using Travel_Company.classses;
using MessageBox = System.Windows.MessageBox;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.emp
{
    /// <summary>
    /// Interaction logic for AddSpendingCtr.xaml
    /// </summary>
    public partial class AddSpendingCtr : UserControl
    {
        private PopupWindow popWin;
        private int empId = -1;
        private int ttype = 0, spendDir=-1;
        private string dir = "";
        private bool isSpend;

        public AddSpendingCtr(PopupWindow popWin, int empId=-1, bool isSpend=true)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.empId = empId;
            this.isSpend = isSpend;

            spendDate.SelectedDate = DateTime.Now;

            if (empId > 0)
            {
                descriptionTB.Visibility = Visibility.Collapsed;
                desLabel.Visibility = Visibility.Collapsed;
            }
            else
            {
                spendTypeCombo.Visibility = Visibility.Collapsed;
                typeLabel.Visibility = Visibility.Collapsed;
            }

            if (!isSpend)
            {
                titleT.Content = "Revenues Details";
            }
        }


        private void saveBtn_Click(object sender, MouseButtonEventArgs e)
        {
            addNewSpend();
        }

        private void addNewSpend()
        {
            if (!spendDate.SelectedDate.HasValue 
                || valueTB.Text.Length == 0
                )
            {
                MessageBox.Show("fill all required fields");
                return;
            }

            if (empId == -1 && descriptionTB.Text.Length == 0)
            {
                MessageBox.Show("Description?");
                return;
            }
            else if(empId > -1 && spendTypeCombo.SelectedIndex == -1)
            {
                MessageBox.Show("Spend Type?");
                return;
            }

            ttype = -1;
            if (spendTypeCombo.SelectedIndex != -1)
            {
                ttype = spendTypeCombo.SelectedIndex;
            }

            if (isSpend)
            {
               
                spendDir = -1;
                dir = "-";
            }
            else
            {
                ttype = -2;
                spendDir = 1;
                dir = "+";
            }
            CommonMethods.InsertSpendings(
                Convert.ToInt32(valueTB.Text), 
                descriptionTB.Text, 
                notes.Text, spendDate.SelectedDate.Value, empId, ttype, 
                spendDir, dir
                );
            popWin.Close();
        }

        private void ValueTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }
    }
}
