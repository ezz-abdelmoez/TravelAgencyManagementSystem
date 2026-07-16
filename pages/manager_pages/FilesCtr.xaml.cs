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
using System.Windows.Threading;
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using Travel_Company.pages.add_controller;
using Travel_Company.pages.booking_page;
using TabControl = System.Windows.Controls.TabControl;

namespace Travel_Company.pages.manager_pages
{
    /// <summary>
    /// Interaction logic for FilesCtr.xaml
    /// </summary>
    public partial class FilesCtr : UserControl
    {
        private AddFileCtr addFileCtr;
        private PopupWindow popWin;
        private BookingCtr bookingCtr;


        public FilesCtr(BookingCtr bookingCtr)
        {
            InitializeComponent();
            this.bookingCtr = bookingCtr;

            fileCombo.DataContext = CommonMethods.getFiles();
            ascCheckBox.IsChecked = true;
        }

        public void setFiles()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (fileCombo.SelectedIndex > -1) MyHelper.fileId = (int)fileCombo.SelectedValue;
                else MyHelper.fileId = -1;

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
                CommonMethods.pubTable = DBFilter.filterFiles(MyHelper.fileId, MyHelper.fdate,
                    MyHelper.tdate, MyHelper.fromDateTime, MyHelper.toDateTime, ascCheckBox.IsChecked.Value);
                filesListView.DataContext = CommonMethods.pubTable.DefaultView;
                totav.Text = CommonMethods.pubTable.Rows.Count.ToString();

            }), DispatcherPriority.Background);
        }

        private void FileCombo_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            setFiles();
        }

        private void ToggleButton_OnChecked(object sender, RoutedEventArgs e)
        {
            setFiles();
        }

        private void FromDate_OnTextChanged(object sender, SelectionChangedEventArgs e)
        {
            setFiles();
        }

        private void edit_files_md(object sender, MouseButtonEventArgs e)
        {
            popWin = new PopupWindow();
            CommonMethods.dataRowView = ((sender as Border).DataContext as DataRowView);
            addFileCtr = new AddFileCtr(popWin, Convert.ToInt32(CommonMethods.dataRowView["file_id"]));
            popWin.popupContainer.Children.Add(addFileCtr);
            popWin.ShowDialog();
            setFiles();
        }

        private void delete_files_md(object sender, MouseButtonEventArgs e)
        {
            if (CommonMethods.beSure("Delete Agency", LocalizedLangs.Instance["are_you_sure"]))
            {
                CommonMethods.dataRowView = ((sender as Border).DataContext as DataRowView);
                CommonMethods.deleteFile(Convert.ToInt32(CommonMethods.dataRowView.Row["file_id"]));
                setFiles();
            }
        }

        private void refresh_md(object sender, MouseButtonEventArgs e)
        {
            bookingCtr.filesCtr = null;
            bookingCtr.showPage(0);
        }

        private void add_new_file_md(object sender, MouseButtonEventArgs e)
        {
            (sender as Border).IsEnabled = false;
            popWin = new PopupWindow();
            addFileCtr = new AddFileCtr(popWin);
            popWin.popupContainer.Children.Add(addFileCtr);
            popWin.ShowDialog();
            setFiles();
            (sender as Border).IsEnabled = true;
        }

        private void FilesListView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            popWin = new PopupWindow();
            CommonMethods.dataRowView = ((sender as ListView).SelectedItem as DataRowView);
            addFileCtr = new AddFileCtr(popWin, Convert.ToInt32(CommonMethods.dataRowView["file_id"]));
            popWin.popupContainer.Children.Add(addFileCtr);
            popWin.ShowDialog();
            setFiles();
        }

       
    }
}
