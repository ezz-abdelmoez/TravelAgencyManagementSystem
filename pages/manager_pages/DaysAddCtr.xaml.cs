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

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for DaysAddCtr.xaml
    /// </summary>
    public partial class DaysAddCtr : UserControl
    {
        private PopupWindow popWin;
        public int id = -1;
        public int progId = -1;

        public DaysAddCtr(PopupWindow popWin, int id=-1, int dup=-1)
        {
            InitializeComponent();

            this.popWin = popWin;
            this.id = id;

            progCombo.DataContext = CommonMethods.getPrograms();

            if (id > -1)
            {
                setUpdateLayout(id);
            }else if (dup > -1)
            {
                setUpdateLayout(dup);
            }
        }

        private void setUpdateLayout(int dayID)
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods.getProgramDays($" WHERE day_id={dayID} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                progCombo.SelectedValue = CommonMethods.pubRow["day_prog_id"].ToString();
                dayNameTB.Text = CommonMethods.pubRow["day_name"].ToString();
                descriptionTB.Text = CommonMethods.pubRow["day_description"].ToString();
                notes.Text = CommonMethods.pubRow["day_notes"].ToString();
                num.Text = CommonMethods.pubRow["day_number"].ToString();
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
                    addProgram();
                else
                    updateProgram();
            }));
        }

        private void addProgram()
        {
            if (dayNameTB.Text.Length == 0 || descriptionTB.Text.Length == 0 
                || num.Text.Length == 0
                || notes.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            if (progCombo.Visibility != Visibility.Collapsed)
                progId = (int)progCombo.SelectedValue;

            DB.Insert(
                " INSERT INTO ProgDays(day_name, day_description, day_prog_id, day_notes, day_number) " +
                $"VALUES('{dayNameTB.Text}', '{descriptionTB.Text}', {progId}, '{notes.Text}', " +
                $"{num.Text}) "
                );

            popWin.Close();
        }

        private void updateProgram()
        {
            if (dayNameTB.Text.Length == 0 || descriptionTB.Text.Length == 0
                || num.Text.Length == 0
                || notes.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            if (progCombo.Visibility != Visibility.Collapsed)
                progId = (int)progCombo.SelectedValue;

            DB.Update(
                $" UPDATE ProgDays SET day_name='{dayNameTB.Text}'," +
                $" day_description='{descriptionTB.Text}', " +
                $"day_prog_id={progId}, " +
                $"day_notes='{notes.Text}', " +
                $"day_number={num.Text} " +
                $"WHERE day_id={id}" 
                );

            popWin.Close();
        }

        
    }
}
