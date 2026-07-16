using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
using Travel_Company.classses;
using Travel_Company.Dictionaries;
using winforms = System.Windows.Forms;

namespace Travel_Company.pages.user
{
    /// <summary>
    /// Interaction logic for DatabaseCtr.xaml
    /// </summary>
    public partial class DatabaseCtr : UserControl
    {
        public DatabaseCtr()
        {
            InitializeComponent();
        }


        private void create_backup_img_md(object sender, MouseButtonEventArgs e)
        {
            
            var folderBrowserDialog = new winforms.FolderBrowserDialog();
            
            if (folderBrowserDialog.ShowDialog() == winforms.DialogResult.Cancel)
                return;
            File.Copy("sharazad.accdb",
                folderBrowserDialog.SelectedPath +"\\"+
                 DateTime.Now.ToString("d-MMM-yyyy hh mm ss")+".kdb");
            MessageBox.Show("Done");
        }

        private void restor_backup_img_md(object sender, MouseButtonEventArgs e)
        {
            var openFileDialog = new winforms.OpenFileDialog();
            openFileDialog.Filter = "backup file db|*.kdb";
            if (openFileDialog.ShowDialog() == winforms.DialogResult.Cancel ||
                MessageBox.Show("Do you want to continue?\n" +
                                "The old database will be removed and replaced with the restore one",
                    "Restor Backup",
                MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                return;
            File.Copy(openFileDialog.FileName, "sharazad.accdb", true);
            MessageBox.Show("Done");
        }

        private void DatabaseCtr_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (Travel_Company.Properties.Settings.Default.IsPayCash == "free")
            {
                freeDrawCheck.IsChecked = false;
            }
            else
            {
                freeDrawCheck.IsChecked = true;
            }

            freeDrawCheck.Checked += FreeDrawCheck_OnChecked;
            freeDrawCheck.Unchecked += FreeDrawCheck_OnChecked;
            fontSizeCombo.SelectionChanged += FontSizeCombo_OnSelectionChanged;
        }

        private void FreeDrawCheck_OnChecked(object sender, RoutedEventArgs e)
        {
            if (freeDrawCheck.IsChecked.Value)
            {
                Travel_Company.Properties.Settings.Default.IsPayCash = "not_free";
                Travel_Company.Properties.Settings.Default.Save();
            }
            else
            {
                Travel_Company.Properties.Settings.Default.IsPayCash = "free";
                Travel_Company.Properties.Settings.Default.Save();
            }
        }

        private void FontSizeCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            if (serNumTB.Text.Length > 0)
            {
                if (serNumTB.Text == SerialNum.getUniqueID())
                {
                    Travel_Company.Properties.Settings.Default.serial_num = SerialNum.getUniqueID();
                    Travel_Company.Properties.Settings.Default.activate = true;
                    Travel_Company.Properties.Settings.Default.Save();

                    MessageBox.Show(LocalizedLangs.Instance["successfully_registered"]);
                }
                else
                {
                    MessageBox.Show(LocalizedLangs.Instance["fail_to_register"]);
                }
            }
        }
    }
}
