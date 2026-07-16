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
using Travel_Company.pages.manager_pages;

namespace Travel_Company.pages.emp
{
    /// <summary>
    /// Interaction logic for EmployeesController.xaml
    /// </summary>
    public partial class EmployeesController : UserControl
    {
        private PopupWindow popWin;
        private DataView dataView;

        public ContactsCtr contactsCtr;
        public EmpSalaryAndLoanCtr salaryAndLoanCtr;

        public EmployeesController()
        {
            InitializeComponent();

            settingListBox.SelectedIndex = 0;
        }

        public void checkGrid()
        {
            try
            {
                empGrid.Children.RemoveAt(0);
            }catch{}
        }

        public void showPage(int index)
        {
            checkGrid();
            switch (index)
            {
                case 0:
                    if(contactsCtr == null) 
                        contactsCtr = new ContactsCtr(this);
                    else
                    {
                        contactsCtr.refreshContacts();
                    }

                    empGrid.Children.Add(contactsCtr);
                    break;
                case 1:
                    if(salaryAndLoanCtr == null) 
                        salaryAndLoanCtr = new EmpSalaryAndLoanCtr(this);
                    else
                    {
                        salaryAndLoanCtr.getSalaryLoad();
                    }

                    empGrid.Children.Add(salaryAndLoanCtr);
                    break;
            }
        }


        private void SettingListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            showPage(settingListBox.SelectedIndex);
        }
    }
}
