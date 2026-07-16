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
    /// Interaction logic for TransportTasks.xaml
    /// </summary>
    public partial class TransportTasks : UserControl
    {
        private bool req = false;
        private int id = -1;

        public TransportTasks()
        {
            InitializeComponent();
        }

        private void TransportTasks_OnLoaded(object sender, RoutedEventArgs e)
        {
            refreshTasks();
        }

        private void refreshTasks()
        {
            transportListView.SelectionChanged -= TransportListView_OnSelectionChanged;
            transportListView.DataContext = CommonMethods.getTransports(
                $" WHERE av_is_task=Yes AND av_booking_id={FileTasksControll.Instance.bookingCombo.SelectedValue} ").DefaultView;
            transportListView.SelectionChanged += TransportListView_OnSelectionChanged;
        }

        private void resetReq()
        {
            req = false;
            travel_date_req.Visibility = Visibility.Collapsed;
            fromLocationTB.require_label.Visibility = Visibility.Collapsed;
            toLocationTB.require_label.Visibility = Visibility.Collapsed;
            qtyTB.require_label.Visibility = Visibility.Collapsed;
          
        }

        private void resetFields()
        {
            id = -1;
            transportDate.Text = "";
            qtyTB.Text = "";
            fromLocationTB.Text = "";
            toLocationTB.Text = "";
        }

        private void QtyTB_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkNum(sender, e);
        }

        private void add_transport_task_btn_click(object sender, RoutedEventArgs e)
        {
            resetReq();
            if (!transportDate.SelectedDate.HasValue)
            {
                req = true;
                travel_date_req.Visibility = Visibility.Visible;
            }
            if (fromLocationTB.Text.Length == 0)
            {
                req = true;
                fromLocationTB.require_label.Visibility = Visibility.Visible;
            }
            if (toLocationTB.Text.Length == 0)
            { 
                req = true;
                toLocationTB.require_label.Visibility = Visibility.Visible;
            }
            if (qtyTB.Text.Length == 0)
            {
                req = true;
                qtyTB.require_label.Visibility = Visibility.Visible;
            }
            if(!req)
            {
                if ((sender as Button).Name == "updateBtn" && id != -1)
                {
                    CommonMethods.updateTransportTask(id,
                        Convert.ToInt32(FileTasksControll.Instance.bookingCombo.SelectedValue), 
                        transportDate.SelectedDate.Value, 
                        fromLocationTB.Text, toLocationTB.Text, 
                        Convert.ToInt32(qtyTB.Text));
                }
                else
                {
                    CommonMethods.insertTransportTask(
                        Convert.ToInt32(FileTasksControll.Instance.bookingCombo.SelectedValue), 
                        transportDate.SelectedDate.Value, 
                        fromLocationTB.Text, toLocationTB.Text,
                        Convert.ToInt32(qtyTB.Text));
                }
                
                resetFields();
                updateBtn.Visibility = Visibility.Collapsed;
                refreshTasks();
            }
        }

        private void delete_task_md(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;
            CommonMethods.deleteAvTask(
                Convert.ToInt32(CommonMethods.dataRowView["transport_id"]), 
                CommonMethods.dataRowView["transport_task_status"].ToString());
        }

        private void TransportListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            resetFields();
            updateBtn.Visibility = Visibility.Visible;
            CommonMethods.dataRowView = (sender as ListView).SelectedItem as DataRowView;
            transportDate.SelectedDate = Convert.ToDateTime(CommonMethods.dataRowView["transport_t_date"]);
            fromLocationTB.Text = CommonMethods.dataRowView["transport_from_location"].ToString();
            toLocationTB.Text = CommonMethods.dataRowView["transport_to_location"].ToString();
            qtyTB.Text = CommonMethods.dataRowView["transport_qty"].ToString();
            id = Convert.ToInt32(CommonMethods.dataRowView["transport_id"]);
        }
    }
}
