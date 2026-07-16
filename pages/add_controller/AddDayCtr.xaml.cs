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

namespace Travel_Company.pages.add_controller
{
    /// <summary>
    /// Interaction logic for AddDayCtr.xaml
    /// </summary>
    public partial class AddDayCtr : UserControl
    {
        private PopupWindow popWin;
        public int id = -1;

        public AddDayCtr(PopupWindow popWin, int id=-1, int progIndex=-1)
        {
            InitializeComponent();
                
            this.popWin = popWin;
            this.id = id;


            progCombo.DataContext = CommonMethods.getPrograms();

            if (id > -1)
            {
                setLayout();    
            }
            else
            {
                if (progIndex > -1)
                {
                    progCombo.SelectedIndex = progIndex;
                }
                deleteBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void setLayout()
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods
                .getProgramDays($" WHERE day_id={id} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                dayNameTB.Text = CommonMethods.pubRow["day_name"].ToString();
                notes.Text = CommonMethods.pubRow["day_notes"].ToString();
                descriptionTB.Text = CommonMethods.pubRow["day_description"].ToString();
                num.Text = CommonMethods.pubRow["day_number"].ToString();
                progCombo.SelectedValue = CommonMethods.pubRow["prog_id"].ToString();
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
            if (progCombo.SelectedIndex == -1||dayNameTB.Text.Length == 0 
                                             || descriptionTB.Text.Length == 0
                || num.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            DB.Insert(
                " INSERT INTO ProgDays(day_name, day_description, day_prog_id, day_notes, day_number) " +
                $"VALUES('{dayNameTB.Text}', '{descriptionTB.Text}', " +
                $"{progCombo.SelectedValue}, '{notes.Text}', " +
                $"{num.Text}) "
                );

            popWin.Close();
        }

        private void updateProgram()
        {
            if (progCombo.SelectedIndex == -1||dayNameTB.Text.Length == 0 || descriptionTB.Text.Length == 0
                || num.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            DB.Update(
                $" UPDATE ProgDays SET day_name='{dayNameTB.Text}'," +
                $" day_description='{descriptionTB.Text}', " +
                $"day_prog_id={progCombo.SelectedValue}, " +
                $"day_notes='{notes.Text}', " +
                $"day_number={num.Text} " +
                $"WHERE day_id={id}"
                );
            popWin.Close();
        }



        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Day", "Are you Sure"))
            {
                DB.Delete($"DELETE * FROM ProgDays WHERE day_id={id}");
                popWin.Close();
            }
        }

        private void UIElement_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }
    }
}
