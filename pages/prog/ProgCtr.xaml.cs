using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
using Travel_Company.pages.booking_page;
using Travel_Company.pages.manager_pages;

namespace Travel_Company.pages.prog
{
    /// <summary>
    /// Interaction logic for ProgCtr.xaml
    /// </summary>
    public partial class ProgCtr : UserControl
    {
        public ProgramsCtr programsCtr;
        public TrProgCtr trProgCtr;

        private int index = 0;

        public ProgCtr()
        {
            InitializeComponent();
            
            bookingsCtrsListBox.SelectedIndex = 0;
        }

         private void checkContainer()
        {
            try
            {
                mainBookContainer.Children.RemoveAt(0);
            }
            catch { }
        }

        private void bookingsCtrsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            index = bookingsCtrsListBox.SelectedIndex; if (index < 0) return;
            showPage(index);
        }

        public void showPage(int index)
        {
            checkContainer();

            switch (index)
            {
                
                case 0:
                    if(trProgCtr == null)
                        trProgCtr = new TrProgCtr(-1, this);
                    else
                    {
                        trProgCtr.refreshProgs();
                    }
                    mainBookContainer.Children.Add(trProgCtr);
                    break;

                case 1:
                    if(programsCtr == null)
                        programsCtr = new ProgramsCtr(this);
                    else
                    {
                        programsCtr.refreshPrograms();
                    }
                    mainBookContainer.Children.Add(programsCtr);
                    break;
               
                
            }
        }

        
    }
}
