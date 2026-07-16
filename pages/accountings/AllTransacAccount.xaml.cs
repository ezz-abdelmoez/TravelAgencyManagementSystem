using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Threading;
using Travel_Company.classses;

namespace Travel_Company.pages.accountings
{
    /// <summary>
    /// Interaction logic for SafeAccountingCtr.xaml
    /// </summary>
    public partial class AllTransacAccount : UserControl
    {
        private SafeCtr safeCtr;
        private double totMgSpends=0, totMgRevenue=0, totOpSpends=0, totOpRevenue=0;
        private DataTable mgTable, opTable;

        private bool fireTwice = false;

        int counter = 0, perPage = 30, currentPage=1;
        int pages =0;

        public AllTransacAccount(SafeCtr safeCtr)
        {
            InitializeComponent();
            this.safeCtr = safeCtr;

            
        }

        private void AllTransacAccount_OnLoaded(object sender, RoutedEventArgs e)
        {
            
            try
            {
                startBalanceTB.Content =
                    DB.getData(
                            "SELECT LAST(b_end_balance)  AS sb FROM SafeBalance")
                        .Rows[0]["sb"].ToString();
            }
            catch
            {

                startBalanceTB.Content = "0";
            }

            fromDate.SelectedDate = DateTime.Now;

            refreshTransaction();
            setProgAndFiles();
            setBookingCombo();
            contactCombo.DataContext = CommonMethods.getContacts();
            usercCombo.DataContext = CommonMethods.getUsers();

            progCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            fileCombo.SelectionChanged += ProgCombo_OnSelectionChanged;
            book_stat_combo.SelectionChanged += ProgCombo_OnSelectionChanged;
            bookCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            contactCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            usercCombo.SelectionChanged += BookCombo_OnSelectionChanged;
            fromDate.SelectedDateChanged += FromDate_OnTextChanged;
            toDate.SelectedDateChanged += FromDate_OnTextChanged;

            // datepicker
            // fromDate.CalendarOpened += new RoutedEventHandler(myDatePicker_CalendarOpened);
            // fromDate.CalendarClosed += new RoutedEventHandler(myDatePicker_CalendarClosed);
            //
            // fromDate.GotFocus += new RoutedEventHandler(txtDtPicker_GotFocus);
            // fromDate.LostFocus += new RoutedEventHandler(txtDtPicker_LostFocus);
            //
            // toDate.CalendarOpened += new RoutedEventHandler(myDatePicker_CalendarOpened);
            // toDate.CalendarClosed += new RoutedEventHandler(myDatePicker_CalendarClosed);
            //
            // toDate.GotFocus += new RoutedEventHandler(txtDtPicker_GotFocus);
            // toDate.LostFocus += new RoutedEventHandler(txtDtPicker_LostFocus);


            perPageTB.Text = perPage.ToString();
            perPageTB.KeyDown += PerPageTB_OnTextChanged;

            currentPgTb.Text = currentPage.ToString();
        }

        private void PerPageTB_OnTextChanged(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                perPage = Convert.ToInt32(perPageTB.Text);
                refreshTransaction();
            }
        }

        private void prev_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage < pages)
            {
                currentPage++;
                currentPgTb.Text = currentPage.ToString();
                refreshTransaction();
            }
            (sender as Border).IsEnabled = true;
        }

        private void next_border_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            if(currentPage > 1)
            {
                currentPage--;
                currentPgTb.Text = currentPage.ToString();
                refreshTransaction();
            }
            (sender as Border).IsEnabled = true;
        }


        #region datepicker change

        private void txtDtPicker_GotFocus(object sender, RoutedEventArgs e)
        {
            fromDate.SelectedDateChanged += new EventHandler<SelectionChangedEventArgs>(myDatePicker_SelectedDateChanged);
        }

        private void txtDtPicker_LostFocus(object sender, RoutedEventArgs e)
        {
            fromDate.SelectedDateChanged -= new EventHandler<SelectionChangedEventArgs>(myDatePicker_SelectedDateChanged);
        }

        private void myDatePicker_CalendarOpened(object sender, RoutedEventArgs e)
        {
            fromDate.SelectedDateChanged += new EventHandler<SelectionChangedEventArgs>(myDatePicker_SelectedDateChanged);
        }

        private void myDatePicker_CalendarClosed(object sender, RoutedEventArgs e)
        {
            fromDate.SelectedDateChanged -= new EventHandler<SelectionChangedEventArgs>(myDatePicker_SelectedDateChanged);

            // When calendar is closed after a date selection, unfocus and focus again txtDtPicker. If not done, SelectedDateChanged event will not fire if date is changed manually just after changed was done with calendar
            fromDate.Focus();
        }

        int iNbTimesEventOccurs = 0;

        private void myDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            // Remove event to prevent it to happen twice
            fromDate.SelectedDateChanged -= new EventHandler<SelectionChangedEventArgs>(myDatePicker_SelectedDateChanged);

            setBookingCombo();
            refreshTransaction();
            // Just to control event is not fired several times
            iNbTimesEventOccurs++;
            //fromDate.Text = "Nb times event occurs: " + iNbTimesEventOccurs;
        }

        #endregion

        private void setProgAndFiles()
        {
            // Dispatcher.BeginInvoke(new Action(() =>
            // {
                progCombo.DataContext = CommonMethods.getPrograms();
                fileCombo.DataContext = CommonMethods.getFiles();
            // }), DispatcherPriority.Background);
        }

        private void setBookingCombo()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;
                if (progCombo.SelectedIndex > -1) MyHelper.progId = (int)progCombo.SelectedValue;
                else MyHelper.progId = -1;

                
                bookCombo.DataContext = DBFilter.filterBookings(MyHelper.fileId, 
                     -1, book_stat_combo.SelectedIndex
                    ).DefaultView;
            }), DispatcherPriority.Background);
        }

        public void refreshTransaction()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                CommonMethods.pubTable = new DataTable();
                if (CommonMethods.checkSafe())
                {
                    safeBalanceTB.Text = CommonMethods.getCurrentSafe()
                        .Rows[0]["sbalance"].ToString();
                }
                if (progCombo.SelectedIndex > -1) MyHelper.progId = (int)progCombo.SelectedValue;
                else MyHelper.progId = -1;

                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;

                if (bookCombo.SelectedIndex > -1) MyHelper.bookId = (int)bookCombo.SelectedValue;
                else MyHelper.bookId = -1;

                if (contactCombo.SelectedIndex > -1) MyHelper.contactId = (int)contactCombo.SelectedValue;
                else MyHelper.contactId = -1;

                if (usercCombo.SelectedIndex > -1) MyHelper.userID = (int)usercCombo.SelectedValue;
                else MyHelper.userID = -1;

                if (fromDate.Text.Length > 8)
                {
                    MyHelper.fdate = true;
                    MyHelper.fromDateTime = Convert.ToDateTime(fromDate.Text);
                }
                else
                {
                    MyHelper.fdate = false;
                    MyHelper.fromDateTime = new DateTime();
                }

                if (toDate.Text.Length > 8)
                {
                    MyHelper.tdate = true;
                    MyHelper.toDateTime = Convert.ToDateTime(toDate.Text);
                }
                else
                {
                    MyHelper.tdate = false;
                    MyHelper.toDateTime = new DateTime();
                }

                
                CommonMethods.pubTable = DBFilter.filterAllTransactions(
                    MyHelper.fileId, MyHelper.progId,
                    MyHelper.bookId, book_stat_combo.SelectedIndex,
                    MyHelper.contactId, MyHelper.userID, MyHelper.fdate, 
                    MyHelper.tdate, MyHelper.fromDateTime, MyHelper.toDateTime
                );

                opTable = new DataTable(CommonMethods.pubTable.TableName);
                mgTable = new DataTable(CommonMethods.pubTable.TableName);

                opTable = CommonMethods.pubTable.Clone();
                mgTable = CommonMethods.pubTable.Clone();

                totMgSpends = 0;
                totMgRevenue = 0;
                totOpSpends = 0;
                totOpRevenue = 0;

                //DataRow desRow;

                totMgReven_tb.Text = "0";
                totMgSpend_tb.Text = "0";
                totMg_tb.Text = "0";

                totOpReven_tb.Text = "0";
                totOpSpend_tb.Text = "0";
                totOp_tb.Text = "0";

                totRevenu.Text = "0";
                totSpend.Text = "0";
                tot.Text = "0";

                if (CommonMethods.pubTable.Rows.Count == 0)
                {
                    mgListView.DataContext = mgTable.DefaultView;
                    opListView.DataContext = opTable.DefaultView;
                    return;
                }

                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    if (Convert.ToInt32(row["tran_service_id"]) <= 0 && 
                        Convert.ToInt32(row["tran_booking_id"]) <= 0 && 
                        Convert.ToInt32(row["tran_dir"]) != 0)
                    { 
                        //desRow = mgTable.NewRow();
                        //desRow.ItemArray = row.ItemArray as object[];
                        //mgTable.NewRow();
                        //mgTable.Rows.Add(row.ItemArray);
                        mgTable.ImportRow(row);

                        if(Convert.ToInt32(row["tran_dir"]) == 1)
                        {
                            totMgRevenue += Convert.ToDouble(row["tran_amount"]);
                        }
                        else
                        {
                            totMgSpends += Convert.ToDouble(row["tran_amount"]);
                        }
                            
                    }
                    else if(Convert.ToInt32(row["tran_dir"]) != 0)
                    {
                        //desRow = mgTable.NewRow();
                        //desRow.ItemArray = row.ItemArray.Clone() as object[];
                        //opTable.NewRow();
                        //opTable.Rows.Add(row.ItemArray);

                        opTable.ImportRow(row);

                        if(Convert.ToInt32(row["tran_dir"]) == 1)
                        {
                            totOpRevenue += Convert.ToDouble(row["tran_amount"]);
                        }
                        else
                        {
                            totOpSpends += Convert.ToDouble(row["tran_amount"]);
                        }
                    }
                }


                // for pagination
                int fromIndex, toIndex;
                toIndex = perPage * currentPage;
                fromIndex = toIndex - perPage;

                pages = (CommonMethods.pubTable.Rows.Count / perPage)+1;

                pagesTB.Text = pages.ToString();
                perPageTB.Text = perPage.ToString();
                currentPgTb.Text = currentPage.ToString();

                CommonMethods.usedTable = new DataTable(opTable.TableName);
                CommonMethods.removedTable = new DataTable(opTable.TableName);

                CommonMethods.usedTable = opTable.Clone();
                CommonMethods.removedTable = opTable.Clone();
                CommonMethods.usedTable.Columns.Add("index", typeof(int));
                counter = 0;


                MyHelper.totalCost = 0;
                MyHelper.totalSale = 0;
                MyHelper.paid = 0;
                
                foreach (DataRow row in opTable.Rows)
                {
                    if (fromIndex < toIndex && fromIndex == counter)
                    {
                        CommonMethods.usedTable.ImportRow(row);
                        CommonMethods.usedTable.Rows[(perPage - (toIndex - fromIndex))]["index"] = (counter + 1).ToString();
                        fromIndex++;

                    }else
                    {
                        CommonMethods.removedTable.ImportRow(row);
                    }
                    counter++;

                  

                }



                mgListView.DataContext = mgTable.DefaultView;
                opListView.DataContext = CommonMethods.usedTable.DefaultView;


                totMgReven_tb.Text = totMgRevenue.ToString();
                totMgSpend_tb.Text = totMgSpends.ToString();
                totMg_tb.Text = mgTable.Rows.Count.ToString();

                totOpReven_tb.Text = totOpRevenue.ToString();
                totOpSpend_tb.Text = totOpSpends.ToString();
                totOp_tb.Text = opTable.Rows.Count.ToString();


                totRevenu.Text = (totMgRevenue + totOpRevenue).ToString();
                totSpend.Text = (totMgSpends + totOpSpends).ToString();

                tot.Text = (opTable.Rows.Count + mgTable.Rows.Count).ToString();

                safeBalanceTB.Text = CommonMethods.getCurrentSafe().Rows[0]["sbalance"].ToString();

                fireTwice = false;
            }), DispatcherPriority.Background);
        }


        private void ProgCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            setBookingCombo();
            refreshTransaction();
        }

        private void BookCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            refreshTransaction();
        }


        private void refreshRoomList_Click(object sender, MouseButtonEventArgs e)
        {
            safeCtr.allTransacAccount = null;
            safeCtr.showPage(0);
        }


        private void FromDate_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            if (fireTwice)
            {
                return;
            }

            fireTwice = true;
            setBookingCombo();
            refreshTransaction();
        }

        private void ToDate_OnSelectedDateChanged(object sender, TextChangedEventArgs e)
        {
            setBookingCombo();
            refreshTransaction();
        }


        private void StartBalanceTB_OnClick(object sender, RoutedEventArgs e)
        {
            balanceBorder.Visibility = Visibility.Visible;
            try
            {
                
                newSBalance.Text =
                    DB.getData(
                            "SELECT LAST(b_end_balance)  AS sb FROM SafeBalance")
                        .Rows[0]["sb"].ToString();
            }
            catch
            {

                newSBalance.Text = "0";
            }

        }

        private void NewSBalance_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                setBalance();
            }
        }

        private void setBalance()
        {
            if (newSBalance.Text.Length > 0 && Convert.ToInt32(newSBalance.Text) >= 0)
            {
                safeBalanceTB.Text = CommonMethods.getCurrentSafe().Rows[0]["sbalance"].ToString();
                DB.Insert("INSERT INTO SafeBalance(" +
                          "b_start_balance, b_end_balance, b_date, b_added_by)  " +
                          $"VALUES({safeBalanceTB.Text}, " +
                          $"{newSBalance.Text}, {DateTime.Now.ToOADate()}, {MainWindow.userId})");

                CommonMethods.updateSafe(Convert.ToDouble(newSBalance.Text), "=");

                CommonMethods.insertTransacation(
                    -1, 
                    -1,
                    6,
                    Convert.ToDouble(newSBalance.Text),
                    "",
                    0
                );

                safeBalanceTB.Text = CommonMethods.getCurrentSafe().Rows[0]["sbalance"].ToString();

                startBalanceTB.Content =
                    DB.getData(
                            "SELECT LAST(b_end_balance)  AS sb FROM SafeBalance")
                        .Rows[0]["sb"].ToString();

            }

            balanceBorder.Visibility = Visibility.Collapsed;
        }

        private void NewSBalance_OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            MyInputValidation.checkDouble(sender, e);
        }

        private void FileCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (fileCombo.SelectedIndex > -1)
            {
                setBookingCombo();
                refreshTransaction();
            }
        }

        private void Book_stat_combo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (book_stat_combo.SelectedIndex > -1)
            {
                setBookingCombo();
                refreshTransaction();
            }
        }

        private void ContactCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (contactCombo.SelectedIndex > -1)
            {
                refreshTransaction();
            }
        }

        private void UsercCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (usercCombo.SelectedIndex > -1)
            {
                refreshTransaction();
            }
        }

        


        private void save_new_balance_btn_click(object sender, RoutedEventArgs e)
        {
            setBalance();
        }

        private void cancel_click(object sender, RoutedEventArgs e)
        {
            balanceBorder.Visibility = Visibility.Collapsed;
        }

        private PopupWindow popWin;
        private SafeHistory safeHistory;
        private void show_balance_history_md(object sender, MouseButtonEventArgs e)
        {
            try
            {
                popWin.Close();
            }catch{}
            popWin = new PopupWindow();
            safeHistory = new SafeHistory();
            popWin.popupContainer.Children.Add(safeHistory);
            popWin.Show();
        } 


    }

}
