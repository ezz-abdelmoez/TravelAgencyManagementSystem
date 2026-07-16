using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.pages.add_controller;
using ListView = System.Windows.Controls.ListView;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for ProgramsDetails.xaml
    /// </summary>
    public partial class ProgramsDetails : UserControl
    {
        private DataRowView dataRowView;
        private AddProgramCtr addProgramCtr;
        private AddDayCtr addDayCtr;
        private AddActivityCtr addActivityCtr;
        private PopupWindow popWin;

        private ManagerPage mg;

        public ProgramsDetails(ManagerPage mg=null, int progID=-1)
        {
            InitializeComponent();
            this.mg = mg;

            if (progID > 0)
            {
                setupProgrames(progID);
                progsListBox.Visibility = Visibility.Collapsed;
                newProgBtn.Visibility = Visibility.Collapsed;
                return;
            }

            // setup programes
            setupProgrames();
        }


        public void setupProgrames(int progID=-1)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                
                if (progsListBox.SelectedIndex <= 0)
                {
                    MyHelper.profit = 0;
                }
                else
                {
                    MyHelper.progId = progsListBox.SelectedIndex;
                }
                progsListBox.DataContext = CommonMethods.getPrograms();
                if (progsListBox.Items.Count == 0)
                {
                    progsContainerGrid.Visibility = Visibility.Collapsed;
                }
                else
                {
                    progsContainerGrid.Visibility = Visibility.Visible;
                    if (progID > 0)
                    {
                        progsListBox.SelectedValue = progID;
                    }
                    else
                    {
                        progsListBox.SelectedIndex = MyHelper.progId;
                    }
                    
                }
                
            }), DispatcherPriority.Background);
        }
        private void setupDays()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                totDay.Text = "";
                if (daysListBox.SelectedIndex == -1)
                {
                    CommonMethods.lastId = 0;
                }
                else
                {
                    CommonMethods.lastId = daysListBox.SelectedIndex;
                }

                daysListBox.DataContext = CommonMethods
                    .getProgramDays($" WHERE day_prog_id={progsListBox.SelectedValue} ");
                if (daysListBox.Items.Count == 0)
                {
                    dayContainerGrid.Visibility = Visibility.Collapsed;
                }
                else
                {
                    dayContainerGrid.Visibility = Visibility.Visible;
                }
                daysListBox.SelectedIndex = CommonMethods.lastId;
                totDay.Text = daysListBox.Items.Count.ToString();
            }), DispatcherPriority.Background);
        }
        private void setupActivity()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                totActivity.Text = "";
                if (activityListBox.SelectedIndex == -1)
                {
                    MyHelper.bookId = 0;
                }
                else
                {
                    MyHelper.bookId = activityListBox.SelectedIndex;
                }
                activityListBox.DataContext = CommonMethods.
                    getActivity($" WHERE activity_day_id={daysListBox.SelectedValue} ");
                if (activityListBox.Items.Count == 0)
                {
                    activityContainerGrid.Visibility = Visibility.Collapsed;
                }
                else
                {
                    activityContainerGrid.Visibility = Visibility.Visible;
                }
                activityListBox.SelectedIndex = MyHelper.bookId;
                totActivity.Text = activityListBox.Items.Count.ToString();
            }), DispatcherPriority.Background);
        }

        private void setupActivityDetails()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {

                dataRowView = activityListBox.SelectedItem as DataRowView;

                try
                {
                    activityImg.Source = new BitmapImage(
                        new Uri(dataRowView["activity_img"].ToString()));
                    activityTextImg.Source = new BitmapImage(
                        new Uri(dataRowView["activity_img"].ToString()));
                }
                catch
                {
                    activityImg.Source = new BitmapImage(
                        new Uri("pack://application:,,,/Travel_Company;component/imgs/service3d.png"));
                    activityTextImg.Source = new BitmapImage(
                        new Uri("pack://application:,,,/Travel_Company;component/imgs/service3d.png"));
                }

                activityNameTB.Text = dataRowView["activity_name"].ToString();
                activityDescTB.Text = dataRowView["activity_description"].ToString();
                activityNotesTB.Text = dataRowView["activity_name"].ToString();
                startTime.Value = Convert.ToDateTime(dataRowView["activity_start_time"]);
                endTime.Value = Convert.ToDateTime(dataRowView["activity_end_time"]);
                costTB.Text = dataRowView["activity_buy_price"].ToString();
                salePriceTB.Text = dataRowView["activity_sale_price"].ToString();

            }), DispatcherPriority.Background);
        }

        private void ProgsListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (progsListBox.SelectedIndex > -1)
            {
                getCostAndSalePrice();
                setupDays();
            }
        }

        private void getCostAndSalePrice()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                totCost.Text = "";
                totSale.Text = "";
                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = DBFilter.filterProgrames(
                    progId: Convert.ToInt32(progsListBox.SelectedValue),
                    isAccount: true
                );
                try
                {
                    totCost.Text = CommonMethods.pubTable.Rows[0]["total_buy"].ToString();
                    totSale.Text = CommonMethods.pubTable.Rows[0]["total_sale"].ToString();
                }
                catch
                {
                }
            }), DispatcherPriority.Background);
        }

        private void DaysListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (daysListBox.SelectedIndex > -1)
                setupActivity();
        }

        private void ActivityListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (activityListBox.SelectedIndex > -1)
            {
                setupActivityDetails();
            }
        }

        private void add_new_day_btn_click(object sender, RoutedEventArgs e)
        {
            popWin = new PopupWindow();
            addDayCtr = new AddDayCtr(popWin, -1, progsListBox.SelectedIndex);
            popWin.popupContainer.Children.Add(addDayCtr);
            popWin.ShowDialog();
            setupDays();
        }
        private void DaysListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as ListBox).SelectedItem as DataRowView;
            popWin = new PopupWindow();
            addDayCtr = new AddDayCtr(popWin, 
                Convert.ToInt32(CommonMethods.dataRowView["day_id"]));
            popWin.popupContainer.Children.Add(addDayCtr);
            popWin.ShowDialog();
            setupDays();
        }

        private void ProgsListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            popWin = new PopupWindow();
            addProgramCtr = new AddProgramCtr(popWin, 
                Convert.ToInt32(progsListBox.SelectedValue));
            popWin.popupContainer.Children.Add(addProgramCtr);
            popWin.ShowDialog();
            MyHelper.progId = progsListBox.SelectedIndex;
            setupProgrames();
            progsListBox.SelectedIndex = MyHelper.progId;
        }

        private void new_prog_btn_click(object sender, RoutedEventArgs e)
        {
            popWin = new PopupWindow();
            addProgramCtr = new AddProgramCtr(popWin);
            popWin.popupContainer.Children.Add(addProgramCtr);
            popWin.ShowDialog();
            setupProgrames();
        }


        private void new_activity_click(object sender, RoutedEventArgs e)
        {
            popWin = new PopupWindow();
            addActivityCtr = new AddActivityCtr(popWin);
            popWin.popupContainer.Children.Add(addActivityCtr);
            popWin.ShowDialog();
            setupActivity();
        }

        private void ActivityListBox_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            popWin = new PopupWindow();
            addActivityCtr = new AddActivityCtr(popWin, 
                Convert.ToInt32(activityListBox.SelectedValue));
            popWin.popupContainer.Children.Add(addActivityCtr);
            popWin.ShowDialog();
            setupActivity();
        }
    }
}
