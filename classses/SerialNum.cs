using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Travel_Company.classses
{
    internal class SerialNum
    {


        private static string BIOSSerialNumber()
        {
            Console.WriteLine("Win32_BIOS");
            foreach (ManagementObject managementObject in new ManagementObjectSearcher("select * from Win32_BIOS").Get())
            {
                try
                {
                    return managementObject["SerialNumber"].ToString().Trim();
                }
                catch
                {
                }
            }
            return string.Empty;
        }

        private string getVolumeSerial(string drive)
        {
            ManagementObject managementObject = new ManagementObject("win32_logicaldisk.deviceid=\"" + drive + ":\"");
            managementObject.Get();
            string str = managementObject["VolumeSerialNumber"].ToString();
            managementObject.Dispose();
            return str;
        }

        public static string getCPUID()
        {
            string str = "";
            foreach (ManagementObject instance in new ManagementClass("win32_processor").GetInstances())
            {
                if (str == "")
                {
                    str = instance.Properties["processorID"].Value.ToString();
                    break;
                }
            }
            return str;
        }

        public static string getUniqueID()
        {
            string str = BIOSSerialNumber();
            string cpuid = getCPUID();

            string finalSerial = cpuid.Substring(10) + cpuid.Substring(1, 4) + str + cpuid.Substring(6, 4);
            //MessageBox.Show("bios// "+str+" \n cpu// "+cpuid+"\n serial// "+finalSerial);
            return finalSerial;
        }

        // private bool showdemo()
        // {
        //     bool flag = false;
        //     int int32 = Convert.ToInt32(new OleDbCommand("select count(ID) as aa from sales", 
        //         this.conn).ExecuteScalar());
        //     this.demobar.Value = (double) (int32 / 10);
        //     if (int32 > 750)
        //     {
        //         if (int32 > 1000)
        //         {
        //             flag = true;
        //             int num = (int) System.Windows.MessageBox.Show("انتهت الفترة التجريبة  ");
        //             this.Close();
        //         }
        //         else
        //         {
        //             this.demobar.Foreground = (Brush) Brushes.Red;
        //             int num = (int) System.Windows.MessageBox.Show("قاربت الفترة التجريبة");
        //         }
        //     }
        //     return flag;
        // }


    }
}
