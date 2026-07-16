using System;
using System.Collections.Generic;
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
using Travel_Company.pages.controller;
using Travel_Company.pages.manager_pages;

namespace Travel_Company.pages.booking_page
{
    /// <summary>
    /// Interaction logic for BookingCtr.xaml
    /// </summary>
    public partial class BookingCtr : UserControl
    {
        // public ProgramsCtr programsCtr;
        public FilesCtr filesCtr;
        public FileBookingsCtr fileBookingsCtr;
        public ClientsCtr clientsCtr;
        public FileCtr fileCtr;
        


        public static int progId = -1;
        public static int fileId = -1;

        

        private int index = 0;

        public BookingCtr()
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
                // case 0:
                //     if(programsCtr == null)
                //         programsCtr = new ProgramsCtr(this);
                //     else
                //     {
                //         programsCtr.refreshPrograms();
                //     }
                //     mainBookContainer.Children.Add(programsCtr);
                //     break;
                case 0:
                    if(filesCtr == null)
                        filesCtr = new FilesCtr(this);
                    else
                    {
                        filesCtr.setFiles();
                    }
                    mainBookContainer.Children.Add(filesCtr);
                    break;
                case 1:
                    if(fileBookingsCtr == null)
                        fileBookingsCtr = new FileBookingsCtr(this);
                    else
                    {
                        fileBookingsCtr.setBookingsListView();
                    }
                    mainBookContainer.Children.Add(fileBookingsCtr);
                    break;
                case 2:
                    if(fileCtr == null)
                        fileCtr = new FileCtr(this);
                    else fileCtr.refreshTables();
                    mainBookContainer.Children.Add(fileCtr);
                    break;
                case 3:
                    if(clientsCtr == null)
                        clientsCtr = new ClientsCtr(this);
                    else clientsCtr.refreshClients();
                    mainBookContainer.Children.Add(clientsCtr);
                    break;
                
            }
        }

        
    }
}
