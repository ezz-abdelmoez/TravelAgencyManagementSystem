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

namespace Travel_Company.pages.tasks
{
    /// <summary>
    /// Interaction logic for AvTasks.xaml
    /// </summary>
    public partial class AvTasks : UserControl
    {
        private bool req = false;
        private int id = -1;

        public AvTasks()
        {
            InitializeComponent();

            
        }

        private void AvTasks_OnLoaded(object sender, RoutedEventArgs e)
        {
            refreshTasks();
        }

        private void refreshTasks()
        {
            aviationListView.SelectionChanged -= AviationListView_OnSelectionChanged;
            aviationListView.DataContext = CommonMethods.getAviations(
                $" WHERE av_is_task=Yes AND av_booking_id={FileTasksControll.Instance.bookingCombo.SelectedValue} ").DefaultView;
            aviationListView.SelectionChanged += AviationListView_OnSelectionChanged;
        }

        private void resetAvReq()
        {
            req = false;
            av_travel_date_req.Visibility = Visibility.Collapsed;
            avFromLocationTB.require_label.Visibility = Visibility.Collapsed;
            avToLocationTB.require_label.Visibility = Visibility.Collapsed;
            avQtyTB.require_label.Visibility = Visibility.Collapsed;
          
        }

        private void resetFields()
        {
            id = -1;
            av_travelDate.Text = "";
            avQtyTB.Text = "";
            avFromLocationTB.Text = "";
            avToLocationTB.Text = "";
        }

        private void add_av_task_btn_click(object sender, RoutedEventArgs e)
        {
            // MessageBox.Show(avFromLocationTB.Text.Length.ToString());
            // return;
            resetAvReq();
            if (!av_travelDate.SelectedDate.HasValue)
            {
                req = true;
                av_travel_date_req.Visibility = Visibility.Visible;
            }
            if (avFromLocationTB.Text.Length == 0)
            {
                req = true;
                avFromLocationTB.require_label.Visibility = Visibility.Visible;
            }
            if (avToLocationTB.Text.Length == 0)
            { 
                req = true;
                avToLocationTB.require_label.Visibility = Visibility.Visible;
            }
            if (avQtyTB.Text.Length == 0)
            {
                req = true;
                avQtyTB.require_label.Visibility = Visibility.Visible;
            }
            if(!req)
            {
                if ((sender as Button).Name == "updateBtn" && id != -1)
                {
                    CommonMethods.updateAvTask(id,
                        Convert.ToInt32(FileTasksControll.Instance.bookingCombo.SelectedValue), 
                        av_travelDate.SelectedDate.Value, 
                        avFromLocationTB.Text, avToLocationTB.Text, 
                        Convert.ToInt32(avQtyTB.Text));
                }
                else
                {
                    CommonMethods.insertAvTask(
                        Convert.ToInt32(FileTasksControll.Instance.bookingCombo.SelectedValue), 
                        av_travelDate.SelectedDate.Value, 
                        avFromLocationTB.Text, avToLocationTB.Text,
                        Convert.ToInt32(avQtyTB.Text));
                }
              

                update_viewbox.Visibility = Visibility.Collapsed;
                refreshTasks();
            }
        }


        private void AviationListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            resetFields();
            update_viewbox.Visibility = Visibility.Visible;
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            av_travelDate.SelectedDate = Convert.ToDateTime(CommonMethods.dataRowView["av_t_date"]);
            avFromLocationTB.Text = CommonMethods.dataRowView["av_from_location"].ToString();
            avToLocationTB.Text = CommonMethods.dataRowView["av_to_location"].ToString();
            avQtyTB.Text = CommonMethods.dataRowView["av_qty"].ToString();
            id = Convert.ToInt32(CommonMethods.dataRowView["av_id"]);
        }

        private void AvQtyTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        private void delete_task_md(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
            CommonMethods.deleteAvTask(
                Convert.ToInt32(CommonMethods.dataRowView["av_id"]), 
                CommonMethods.dataRowView["av_task_status"].ToString());
        }
    }
}
