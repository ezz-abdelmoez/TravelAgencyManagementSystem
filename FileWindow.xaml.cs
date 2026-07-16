using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Travel_Company.classses;
using MessageBox = System.Windows.MessageBox;

namespace Travel_Company
{
    /// <summary>
    /// Interaction logic for FileWindow.xaml
    /// </summary>
    public partial class FileWindow : Window
    {
        private string name, path, ext;
        public FileWindow()
        {
            InitializeComponent();
        }

        private void pick_file_btn_click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.ShowDialog();

            name = dlg.SafeFileName;
            path = dlg.FileName;
            fileTB.Content = dlg.FileName;
        }


        private void save_btn_click(object sender, RoutedEventArgs e)
        {
            saveFile(fileTB.Content.ToString());
            MessageBox.Show("done");
        }

        private void saveFile(string filePath)
        {
            using (Stream stream = File.OpenRead(filePath))
            {
                byte[] buffer = new byte[stream.Length];
                stream.Read(buffer, 0, buffer.Length);


                ext = new FileInfo(filePath).Extension;

                string query = " INSERT INTO test(img) " +
                               $"VALUES(file('{filePath}')) ";

                OleDbCommand cmd = new OleDbCommand(query, DB.con);
                //cmd.Parameters.AddWithValue("@FileName", name);
                //cmd.Parameters.AddWithValue("@FileData", buffer);
                //cmd.Parameters.AddWithValue("@FileType", ext);

                DB.con.Open();
                cmd.ExecuteNonQuery();
                DB.con.Close();
            }
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=E:\\desktop_apps\\Travel_Company\\sharazad.accdb;User ID=admin");
        }
    }
}
