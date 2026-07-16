using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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
using System.Windows.Threading;
using Travel_Company.Dictionaries;
using Travel_Company.pages.add_controller;
using Travel_Company.pages.booking_page;
using Travel_Company.pages.controller;
using Travel_Company.pages.prog;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for ProgramsCtr.xaml
    /// </summary>
    public partial class ProgramsCtr : UserControl
    {
        private PopupWindow popWin;
        private AddProgramCtr addProgramCtr;
        private ProgCtr bookingCtr;
        private DayActivityCtr dayActivityCtr;
        //private DaysCtr daysCtr;

        public ProgramsCtr(ProgCtr bookingCtr)
        {
            InitializeComponent();
            this.bookingCtr = bookingCtr;

            progCombo.DataContext = CommonMethods.getPrograms();
            refreshPrograms();

        }


        public void refreshPrograms(string qu = "")
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {

            

                if (progCombo.SelectedIndex > -1) MyHelper.progId = Convert.ToInt32(progCombo.SelectedValue);
                else MyHelper.progId = -1;

                if (fromDate.SelectedDate.HasValue)
                {
                    MyHelper.fdate = true;
                    MyHelper.fromDateTime = fromDate.SelectedDate.Value;
                }
                else
                {
                    MyHelper.fdate = false;
                    MyHelper.fromDateTime = new DateTime();
                }

                if (toDate.SelectedDate.HasValue)
                {
                    MyHelper.tdate = true;
                    MyHelper.toDateTime = toDate.SelectedDate.Value;
                }
                else
                {
                    MyHelper.tdate = false;
                    MyHelper.toDateTime = new DateTime();
                }

                CommonMethods.pubTable = new DataTable();
                CommonMethods.pubTable = DBFilter.filterProg(
                    -1, MyHelper.progId, MyHelper.fdate, 
                    MyHelper.tdate,
                    MyHelper.fromDateTime, MyHelper.toDateTime, 
                    ascCheckBox.IsChecked.Value);
                programsListView.DataContext = CommonMethods.pubTable.DefaultView;
                totalTB.Text = CommonMethods.pubTable.Rows.Count.ToString();

                MyHelper.totalSale = 0;
                MyHelper.totalCost = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try{
                        MyHelper.totalCost = Convert.ToDouble(row["total_buy"]);
                    }catch{}
                    try{
                        MyHelper.totalSale = Convert.ToDouble(row["total_sale"]);
                    }catch{}
                }

                totCostTB.Text = MyHelper.totalCost.ToString();
                totSaleTB.Text = MyHelper.totalSale.ToString();
                totProfitTB.Text = (MyHelper.totalSale - MyHelper.totalCost).ToString();

            }), DispatcherPriority.Render);
        }


        private void addProgramBtn_Click(object sender, RoutedEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addProgramCtr = new AddProgramCtr(popWin);
            popWin.popupContainer.Children.Add(addProgramCtr);
            popWin.ShowDialog();
            progCombo.DataContext = CommonMethods.getPrograms();
            refreshPrograms();
            (sender as Border).IsEnabled = true;
        }

        private void editProgramBtn_Click(object sender, RoutedEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addProgramCtr = new AddProgramCtr(popWin, Convert.ToInt32(CommonMethods.dataRowView["prog_id"]));
            popWin.popupContainer.Children.Add(addProgramCtr);
            popWin.ShowDialog();
            progCombo.DataContext = CommonMethods.getPrograms();
            refreshPrograms();
            (sender as Border).IsEnabled = true;
        }

        private void deleteProgramBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CommonMethods.beSure("Delete Program", LocalizedLangs.Instance["are_you_sure"]))
            {
                int id = Convert.ToInt32(((sender as Border).DataContext as DataRowView).Row["prog_id"]);
                CommonMethods.deleteProgram(id);
                refreshPrograms();
            }
        }

     


        private void RefreshTask_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            
            bookingCtr.programsCtr = null;
            bookingCtr.showPage(1);
        }

        private void ProgramsListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            CommonMethods.dataRowView = (sender as Border).DataContext as DataRowView;

            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addProgramCtr = new AddProgramCtr(popWin, Convert.ToInt32(CommonMethods.dataRowView["prog_id"]));
            popWin.popupContainer.Children.Add(addProgramCtr);
            popWin.ShowDialog();
            refreshPrograms();
            (sender as Border).IsEnabled = true;
        }

        private void FromDate_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshPrograms();
        }

        private void ProgCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            refreshPrograms();
        }

        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            refreshPrograms();
        }

        private void show_prog_days_click(object sender, RoutedEventArgs e)
        {
            (sender as Button).IsEnabled = false;
            CommonMethods.dataRowView = (sender as Button).DataContext as DataRowView;
            // daysCtr = new DaysCtr(Convert.ToInt32(CommonMethods.dataRowView["prog_id"]),
            //     action:hideDays);

            dayActivityCtr = new DayActivityCtr(
                dayId:Convert.ToInt32(CommonMethods.dataRowView["prog_id"]), 
                action:hideDays);
            mainGrid.Children.Add(dayActivityCtr);
            (sender as Button).IsEnabled = true;
        }

        private void hideDays()
        {
            try
            {
                mainGrid.Children.RemoveAt(1);
            }catch{}
            refreshPrograms();
        }

        private void BookCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            refreshPrograms();
        }
    }
}
