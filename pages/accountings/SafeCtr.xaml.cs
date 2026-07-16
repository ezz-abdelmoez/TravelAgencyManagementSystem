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
using Travel_Company.pages.analysis;
using Travel_Company.pages.emp;

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for SafeCtr.xaml
    /// </summary>
    public partial class SafeCtr : UserControl
    {
        public SafeAccountingCtr safeAccountingCtr;
        public SpendingsCtr spendingsCtr;
        public RevenuesCtr revenuesCtr;
        public PricesAccountingCtr priceAccountingCtr;
        public AllTransacAccount allTransacAccount;
        public AnalysisCtr analysisCtr;


        public SafeCtr()
        {
            InitializeComponent();
            safeListBox.SelectedIndex = 0;
        }

        private void checkDepartContainer()
        {
            try
            {
                accountingGrid.Children.RemoveAt(0);
            }
            catch (Exception e) { }
        }

        public void showPage(int index)
        {
            if (accountingGrid == null) return;
            checkDepartContainer();
            switch (index)
            {
                case 0:
                    if(allTransacAccount == null)
                        allTransacAccount = new AllTransacAccount(this);
                    else
                    {
                        allTransacAccount.refreshTransaction();
                    }
                    accountingGrid.Children.Add(allTransacAccount);
                    break;
                case 1:
                    if(safeAccountingCtr == null)
                        safeAccountingCtr = new SafeAccountingCtr(this);
                    else
                    {
                        safeAccountingCtr.refreshTransaction();
                    }
                    accountingGrid.Children.Add(safeAccountingCtr);
                    break;
                case 2:
                    if(revenuesCtr == null)
                        revenuesCtr = new RevenuesCtr(this);
                    else
                    {
                        revenuesCtr.refreshRevenues();
                    }
                    accountingGrid.Children.Add(revenuesCtr);
                    break;
                case 3:
                    if(spendingsCtr == null)
                        spendingsCtr = new SpendingsCtr(this);
                    else
                    {
                        spendingsCtr.refreshSpending();
                    }
                    accountingGrid.Children.Add(spendingsCtr);
                    break;
                case 4:
                    if(priceAccountingCtr == null)
                        priceAccountingCtr = new PricesAccountingCtr();
                    else
                    {
                        priceAccountingCtr.setPrices();
                    }
                    accountingGrid.Children.Add(priceAccountingCtr);
                    break;
                case 5:
                    if(analysisCtr == null)
                        analysisCtr = new AnalysisCtr(this);
                    else
                    {
                        analysisCtr.setUpAll();
                    }
                    accountingGrid.Children.Add(analysisCtr);
                    break;
            }
        }

        private void SafeListBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            showPage(safeListBox.SelectedIndex);
        }
    }
}
