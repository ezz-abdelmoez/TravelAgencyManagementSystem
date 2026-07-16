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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Travel_Company.classses;
using ListBox = System.Windows.Controls.ListBox;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
using UserControl = System.Windows.Controls.UserControl;

namespace Travel_Company.pages.add_controller
{
    /// <summary>
    /// Interaction logic for AddActivityCtr.xaml
    /// </summary>
    public partial class AddActivityCtr : UserControl
    {
        private PopupWindow popWin;
        public int id = -1;
        private int dayId;

        private string imgName;
        private string img;
        private OpenFileDialog openFileDialog;

      

        public AddActivityCtr(PopupWindow popWin, int id=-1, int progIndex=-1)
        {
            InitializeComponent();

            this.popWin = popWin;
            this.id = id;

            progCombo.DataContext = CommonMethods.getPrograms().DefaultView;
            //dayCombo.DataContext = CommonMethods.getProgramDays().DefaultView;

            

            if (id> -1)
            {
                setLayout();
            }
            else
            {
                progCombo.SelectedIndex = progIndex;
            }
        }

        private void setLayout()
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = CommonMethods
                .getActivity($" WHERE activity_id={id} ");
            if (CommonMethods.pubTable.Rows.Count > 0)
            {
                CommonMethods.pubRow = CommonMethods.pubTable.Rows[0];
                activityNameTB.Text = CommonMethods.pubRow["activity_name"].ToString();
                activDescriptionTB.Text = CommonMethods.pubRow["activity_description"].ToString();
                notes.Text = CommonMethods.pubRow["activity_notes"].ToString();
                try
                {
                    startTime.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["activity_start_time"]);
                    endTime.SelectedDate = Convert.ToDateTime(CommonMethods.pubRow["activity_end_time"]);
                }
                catch{}
                
                progCombo.SelectedValue = CommonMethods.pubRow["prog_id"].ToString();
                progCombo.SelectedIndex = progCombo.Items.IndexOf(CommonMethods.pubRow["prog_name"]);
               

                //dayCombo.SelectedValue = CommonMethods.pubRow["day_id"];
                activityCostTB.Text = CommonMethods.pubRow["activity_buy_price"].ToString();
                activitySalePriceTB.Text = CommonMethods.pubRow["activity_sale_price"].ToString();

                try
                {
                    activityImg.Source = new BitmapImage(new Uri(CommonMethods.pubRow["activity_img"].ToString()));
                }catch{}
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
                    addActivity();
                else
                    updateActivity();
            }));
        }

        private void addActivity()
        {
            if (
                progCombo.SelectedIndex == -1 ||
                //dayCombo.SelectedIndex == -1 ||
                activityNameTB.Text.Length == 0 
                || activDescriptionTB.Text.Length == 0
                || !startTime.SelectedDate.HasValue 
                || !endTime.SelectedDate.HasValue 
                || activityCostTB.Text.Length == 0
                || activitySalePriceTB.Text.Length == 0
               )
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            // if (dayCombo.Visibility != Visibility.Collapsed)
            //     dayId = (int)dayCombo.SelectedValue;
            dayId = Convert.ToInt32(progCombo.SelectedValue);

            CommonMethods.insertActivity(activityNameTB.Text,
                activDescriptionTB.Text, 
                startTime.SelectedDate.Value, endTime.SelectedDate.Value, 
                MainWindow.userId, 
                notes.Text, dayId, 
                Convert.ToDouble(activityCostTB.Text), 
                Convert.ToDouble(activitySalePriceTB.Text),
                img, imgName
            );


            popWin.Close();
        }


        private void updateActivity()
        {
            if (progCombo.SelectedIndex == -1 ||
                //dayCombo.SelectedIndex == -1 ||
                activityNameTB.Text.Length == 0 
                || activDescriptionTB.Text.Length == 0
                || !startTime.SelectedDate.HasValue
                || !endTime.SelectedDate.HasValue
                || activityCostTB.Text.Length == 0
                || activitySalePriceTB.Text.Length == 0
                                                )
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            dayId = Convert.ToInt32(progCombo.SelectedValue);

            CommonMethods.updateActivity(activityNameTB.Text,
                activDescriptionTB.Text, 
                startTime.SelectedDate.Value, endTime.SelectedDate.Value, 
                MainWindow.userId, 
                notes.Text, dayId, 
                Convert.ToDouble(activityCostTB.Text),
                Convert.ToDouble(activitySalePriceTB.Text), 
                img, imgName, id
                );

            
            popWin.Close();
        }

  

        private void DeleteBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Activity", "Are you sure?"))
            {
                //DB.Delete($"DELETE * FROM DayActivity WHERE activity_id={id}");
                CommonMethods.deleteActivity(id);
                popWin.Close();
            }
        }

        private void image_pick_btn_click(object sender, RoutedEventArgs e)
        {
            openFileDialog = MyHelper.pickImage();
            if (openFileDialog != null)
            {
                imgName = openFileDialog.SafeFileName;
                img = Path.GetDirectoryName(openFileDialog.FileName);
                activityImg.Source = new BitmapImage(new Uri(openFileDialog.FileName));;
            }
        }

        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // dayCombo.DataContext = CommonMethods.getProgramDays(
            //     $" WHERE day_prog_id={progCombo.SelectedValue} ").DefaultView;
        }

        private void ActivitySalePriceTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }
    }
}
