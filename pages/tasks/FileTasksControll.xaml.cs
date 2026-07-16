using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.SessionState;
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
using Travel_Company.pages.controller;

namespace Travel_Company.pages.tasks
{
    /// <summary>
    /// Interaction logic for FileTasksControll.xaml
    /// </summary>
    public partial class FileTasksControll : UserControl
    {

        private AvTasks avTasks;
        private TransportTasks transportTasks;
        private ServiceTasks serviceTasks;
        private HotelTasks hotelTasks;
        private RoomTasks roomTasks;

        public static FileTasksControll Instance { get; private set; }

        public FileTasksControll()
        {
            InitializeComponent();
            Instance = this;

            bookingCombo.DataContext = CommonMethods.getBookings(" WHERE booking_status=0 ");

           
            taskListBox.SelectedIndex = 0;
        }


        private void refreshFileTasks()
        {
            ManagerController.Instance.fileTasksControll = null;
            ManagerController.Instance.showPage(0);
        }


        private void TaskListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            showPage(taskListBox.SelectedIndex);
        }

        private void resetPages()
        {
            avTasks = null;
            transportTasks = null;
            serviceTasks = null;
            hotelTasks = null;
            roomTasks = null;
        }

        private void showPage(int index)
        {
            try
            {
                tasksGrid.Children.RemoveAt(0);
            }catch{}

            switch (index)
            {
                case 0:
                    if (avTasks == null)
                        avTasks = new AvTasks();
                    tasksGrid.Children.Add(avTasks);
                    break;
                case 1:
                    if (transportTasks == null)
                        transportTasks = new TransportTasks();
                    tasksGrid.Children.Add(transportTasks);
                    break;
                case 2:
                    if (serviceTasks == null)
                        serviceTasks = new ServiceTasks();
                    tasksGrid.Children.Add(serviceTasks);
                    break;
                case 3:
                    if (hotelTasks == null)
                        hotelTasks = new HotelTasks();
                    tasksGrid.Children.Add(hotelTasks);
                    break;
                case 4:
                    if (roomTasks == null)
                        roomTasks = new RoomTasks();
                    tasksGrid.Children.Add(roomTasks);
                    break;
            }
        }


        private void BookingCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            resetPages();
            showPage(0);
        }
    }
}
