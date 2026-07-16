using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Travel_Company.Dictionaries;

namespace Travel_Company.classses
{
    internal class MyHelper
    {

        public static int fileId=-1, progId=-1, bookId=-1, assign=-1, 
            bookStat=-1, taskStat=-1, taskPrior=-1, contactId=-1, userID=-1;
        public static DateTime fromDateTime, toDateTime;
        public static bool fdate = false, tdate = false;
        public static string title="", name="", mobile="", city="", country="", state="";
        public static double totalCost = 0, totalSale=0, paid=0, 
            remain=0, profit=0, 
            sglCost=0, sglSalePrice=0,dblCost=0, dblSalePrice=0, 
            tplCost=0, tplSalePrice=0;

        public static int counter = 0;

        public static OpenFileDialog openFileDialog;

        public static BitmapImage bytesToImg(byte[] data)
        {
            MemoryStream strm = new MemoryStream();
            strm.Write(data, 0, data.Length);

            strm.Position = 0;

            System.Drawing.Image img = System.Drawing.Image.FromStream(strm);
            BitmapImage bi = new BitmapImage();

            bi.BeginInit();
            MemoryStream ms = new MemoryStream(); 

            img.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);

            ms.Seek(0, SeekOrigin.Begin);  
            bi.StreamSource = ms; 

            bi.EndInit();

            strm.Close();

            return  bi;

            
        }

        public static byte[] imageToBytes(Image image, ImageFormat format)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                image.Save(memoryStream, format);
                return memoryStream.ToArray();
            }
        }

        public static OpenFileDialog pickImage(bool multi=false)
        {
            string myImg = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Jpg, Jpeg Images|*.jpg;*.jpeg| PNG Image|*.png|BMP Image|*.bmp|"
                                    + "All files (*.*)|*.*";

            openFileDialog.FileName = "";
            openFileDialog.Title = "Choose a Picture.. ";
            openFileDialog.AddExtension = true;
            openFileDialog.FilterIndex = 1;
            openFileDialog.Multiselect = multi;
            openFileDialog.ValidateNames = true;
            //openFileDialog.CheckFileExists = true;
            openFileDialog.ValidateNames = true;
            openFileDialog.InitialDirectory = myImg;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                //MessageBox.Show("ok");
                return openFileDialog;
            }
            else
            {
               //MessageBox.Show("failed");
                return null;
            }

        }

        public static void checkUpdate(int bookId, string type, int id, double newCost, 
            int service_type)
        {
            try
            {
                MyHelper.totalCost = Convert.ToDouble(DB.getData(
                    "SELECT tran_amount AS cost_t " +
                    $"FROM Transac WHERE tran_service_type='{type}' AND " +
                    $"tran_service_id={id} AND tran_dir=-1 ").Rows[0]["cost_t"]);

                if (Convert.ToDouble(CommonMethods.getCurrentSafe()
                        .Rows[0]["sbalance"]) + MyHelper.totalCost < newCost)
                {
                    MessageBox.Show(
                        LocalizedLangs.Instance["safe_balance_less"] + " (" +
                        Convert.ToDouble(CommonMethods.getCurrentSafe()
                            .Rows[0]["sbalance"])
                        + ")");
                    return;
                }

                CommonMethods.deleteTransaction(type, id, -1);
                CommonMethods.updateSafe(MyHelper.totalCost, "+");

                if (CommonMethods.updateSafe(newCost, "-") == 0)
                {
                    return;
                }

                CommonMethods.insertTransacation(
                    bookId,
                    id,
                    service_type,
                    newCost,
                    "",
                    -1
                );
            }catch{}
        }
    }
}
