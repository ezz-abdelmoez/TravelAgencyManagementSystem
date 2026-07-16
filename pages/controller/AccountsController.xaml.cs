using System;
using System.Collections.Generic;
using System.Linq;

using System.Windows.Controls;
using Travel_Company.pages.accountings;
using Travel_Company.pages.booking_page;
using Travel_Company.pages.emp;
using Travel_Company.pages.manager_pages;

namespace Travel_Company.pages.controller
{
    /// <summary>
    /// Interaction logic for AccountsController.xaml
    /// </summary>
    public partial class AccountsController : UserControl
    {
        public AvAcountingsCtr avAcountingsCtr;
        public TransportAccountingCtr transportAccountingCtr;
        public ServiceAccountingCtr serviceAccountingCtr;
        public HotelAccountCtr hotelAccountCtr;
        public RoomlistAccountCtr roomlistAccountCtr;
        public ProgramAccountingCtr programAccountingCtr;
        public BookingAccounting bookingAccounting;
        public AllAccountsCtr allAccountsCtr;
        

        public AccountsController()
        {
            InitializeComponent();

            accountingListBox.SelectedIndex = 0;
        }

        private void checkDepartContainer()
        {
            try
            {
                accountingGrid.Children.RemoveAt(0);
            }
            catch (Exception e) { }
        }


        private void AccountingListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            showPages(accountingListBox.SelectedIndex);
        }

        public void showPages(int index)
        {
            if (accountingGrid == null) return;
            checkDepartContainer();
            switch (index)
            {
                case 0:
                    if(avAcountingsCtr == null)
                        avAcountingsCtr = new AvAcountingsCtr(accountCtr:this);
                    else
                    {
                        avAcountingsCtr.refreshAviation();
                    }
                    accountingGrid.Children.Add(avAcountingsCtr);
                    break;
                case 1:
                    if(transportAccountingCtr == null)
                        transportAccountingCtr = new TransportAccountingCtr(accountCtr:this);
                    else
                    {
                            transportAccountingCtr.refreshTransport();
                    }
                    accountingGrid.Children.Add(transportAccountingCtr);
                    break;
                case 2:
                    if(serviceAccountingCtr == null)
                        serviceAccountingCtr = new ServiceAccountingCtr(accountCtr:this);
                    else
                    {
                        serviceAccountingCtr.refreshServices();
                    }
                    accountingGrid.Children.Add(serviceAccountingCtr);
                    break;
                case 3:
                    if(hotelAccountCtr == null)
                        hotelAccountCtr = new HotelAccountCtr(accountCtr:this);
                    else
                    {
                        hotelAccountCtr.refreshHotels();
                    }
                    accountingGrid.Children.Add(hotelAccountCtr);
                    break;
                case 4:
                    if(roomlistAccountCtr == null)
                        roomlistAccountCtr = new RoomlistAccountCtr(accountCtr:this);
                    else
                    {
                        roomlistAccountCtr.refreshRooms();
                    }
                    accountingGrid.Children.Add(roomlistAccountCtr);
                    break;
                case 5:
                    if(programAccountingCtr == null)
                        programAccountingCtr = new ProgramAccountingCtr(accountCtr:this);
                    else
                    {
                        programAccountingCtr.refreshPrograms();
                    }
                    accountingGrid.Children.Add(programAccountingCtr);
                    break;
                case 6:
                    if(bookingAccounting == null)
                        bookingAccounting = new BookingAccounting(accountCtr:this);
                    else
                    {
                        bookingAccounting.setUpBooking();
                    }
                    accountingGrid.Children.Add(bookingAccounting);
                    break;
                case 7:
                    if(allAccountsCtr == null)
                        allAccountsCtr = new AllAccountsCtr(accountCtr:this);
                    else
                    {
                        allAccountsCtr.refreshAllAccounting();
                    }
                    accountingGrid.Children.Add(allAccountsCtr);
                    break;

            }
        }
    }
}
