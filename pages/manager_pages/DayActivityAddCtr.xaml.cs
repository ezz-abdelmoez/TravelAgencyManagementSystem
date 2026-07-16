using System;
using System.Windows;
using System.Windows.Controls;
using Travel_Company.classses;

namespace Travel_Company.pages.manager_pages
{
    public partial class DayActivityAddCtr : UserControl
    {
        private PopupWindow popWin;
        public bool update = false;
        private ListView listView;
        public int id = -1;
        public int dayId = -1;
        public string qu = "";
        
        public DayActivityAddCtr(PopupWindow popWin, ref ListView listView)
        {
            InitializeComponent();
            this.popWin = popWin;
            this.listView = listView;
            

            dayCombo.DataContext = CommonMethods.getProgramDays();
            if (dayId > -1)
            {
                dayCombo.SelectedValue = dayId;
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
                if (!update)
                    addActivity();
                else
                    updateActivity();
            }));
        }

        private void addActivity()
        {
            if (activityNameTB.Text.Length == 0 || activDescriptionTB.Text.Length == 0 
                || notes.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            if (dayCombo.Visibility != Visibility.Collapsed)
                dayId = (int)dayCombo.SelectedValue;

            DB.Insert(
                " INSERT INTO DayActivity(activity_name, activity_description, activity_start_time, " +
                "activity_end_time, activity_created_by, activity_notes, activity_day_id) " +
                $"VALUES ('{activityNameTB.Text}', '{activDescriptionTB.Text}', {startTime.SelectedDate.Value.ToOADate()}," +
                $"{endTime.SelectedDate.Value.ToOADate()}, {MainWindow.userId}, '{notes.Text}', {dayId})"
                );

            Dispatcher.BeginInvoke(new Action(() =>
            {
                listView.DataContext = CommonMethods.getActivity(qu);
            }));
        }

        private void updateActivity()
        {
            if (activityNameTB.Text.Length == 0 || activDescriptionTB.Text.Length == 0 
                                                || notes.Text.Length == 0)
            {
                MessageBox.Show("Please fill all Field");
                return;
            }

            if (dayCombo.Visibility != Visibility.Collapsed)
                dayId = (int)dayCombo.SelectedValue;

            DB.Update(
                $" UPDATE DayActivity SET activity_name='{activityNameTB.Text}', " +
                $"activity_description='{activDescriptionTB.Text}', " +
                $"activity_start_time={startTime.SelectedDate.Value.ToOADate()}, " +
                $"activity_end_time={endTime.SelectedDate.Value.ToOADate()}, " +
                $"activity_created_by={MainWindow.userId}, " +
                $"activity_notes='{notes.Text}', activity_day_id={dayId}" +
                $" WHERE activity_id={id} " 
                );
            Dispatcher.BeginInvoke(new Action(() =>
            {
                listView.DataContext = CommonMethods.getActivity(qu);
            }));
        }
    }
}