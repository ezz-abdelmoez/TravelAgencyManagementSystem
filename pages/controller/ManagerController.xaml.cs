using System;
using System.Collections.Generic;

using System.Windows.Controls;
using System.Windows.Input;
using Travel_Company.pages.emp;
using Travel_Company.pages.manager_pages;
using Travel_Company.pages.tasks;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for ManagerController.xaml
    /// </summary>
    public partial class ManagerController : UserControl
    {
        public static ManagerController Instance { get; private set; }

        public FileTasksControll fileTasksControll;
        public TasksCtr tasksCtr;
        public EmployeesController employeesCtr;


        private int index;



        public ManagerController()
        {
            InitializeComponent();

            Instance = this;

            showCtrsListBox.SelectedIndex = 0;
        }



        public void checkContainer()
        {
            try
            {
                mgCtrCotnainer.Children.RemoveAt(0);
            }
            catch { }
        }

        

        private void showCtrPage_SelectionChange(object sender, SelectionChangedEventArgs e)
        {

            Dispatcher.BeginInvoke(new Action(() =>
            {
                index = showCtrsListBox.SelectedIndex; if (index < 0) return;
                showPage(index);
            }));
            
        }

        public void showPage(int index)
        {
            checkContainer();

            switch (index)
            {
                case 0:
                    if(fileTasksControll ==  null)
                        fileTasksControll = new FileTasksControll();
                    mgCtrCotnainer.Children.Add(fileTasksControll);
                    break;
                case 1:
                    if(employeesCtr == null)
                        employeesCtr = new EmployeesController();
                    mgCtrCotnainer.Children.Add(employeesCtr);
                    break;
            }
        }

        private void refresh_border_md(object sender, MouseButtonEventArgs e)
        {
            ManagerPage.managerPage.mgCtr = null;
            ManagerPage.managerPage.showPages(0);
        }
    }
}
