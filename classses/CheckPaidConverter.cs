using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Travel_Company.Dictionaries;

namespace Travel_Company.classses
{
    internal class CheckPaidConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //MessageBox.Show(value.ToString());
            try
            {
                if (parameter != null)
                {
                    switch (System.Convert.ToInt32(parameter))
                    {
                        case 1:
                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return (Brush)Brushes.Red;
                                case 1:
                                    return (Brush)Brushes.Green;
                            }
                            return (object)Brushes.DarkOrange;
                            break;
                        case 2:
                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return (object)LocalizedLangs.Instance["not_paid"];
                                case 1:
                                    return (object)LocalizedLangs.Instance["paid"];
                            }

                            return (object)"Partially Paid";
                        case 3:
                            if (MainWindow.isMaster == 1 && (int)value == 0)
                            {
                                return Visibility.Visible;
                            }
                            else
                            {
                                return Visibility.Collapsed;
                            }

                            break;

                        case 4:
                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return (Brush)Brushes.OrangeRed;
                                case 1:
                                    return (Brush)Brushes.Blue;
                            }

                            return (object)Brushes.DarkOrange;
                            break;
                        case 5:

                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return (object)LocalizedLangs.Instance["open"];
                                case 1:
                                    return (object)LocalizedLangs.Instance["close"];
                            }

                            return (object)LocalizedLangs.Instance["hold"];
                        case 6:
                            switch (System.Convert.ToInt32(value))
                            {
                                case -2:
                                    return (object)LocalizedLangs.Instance["revenues"];
                                case 0:
                                    return (object)LocalizedLangs.Instance["salary"];
                                case 1:
                                    return (object)LocalizedLangs.Instance["load"];
                            }
                            return (object)LocalizedLangs.Instance["spendings"];
                            break;
                        case 7:
                            if (File.Exists(System.Convert.ToString(value)))
                            {
                                return (object)value;
                            }
                            else
                            {
                                return "/imgs/client.png";
                            }
                            break;
                        case 8:
                            if (File.Exists(System.Convert.ToString(value)))
                            {
                                return (object)value;
                            }
                            else
                            {
                                return "/imgs/file.png";
                            }
                            break;
                        case 9:
                            switch (System.Convert.ToInt32(value))
                            {
                                case -2:
                                    return (Brush)Brushes.Green;
                                case 0:
                                    return (Brush)Brushes.Green;
                                case 1:
                                    return (Brush)Brushes.Red;
                            }
                            return (object)Brushes.DarkOrange;
                            break;
                        case 10:
                            switch (System.Convert.ToInt32(value))
                            {
                                case -1:
                                    return (Brush)Brushes.Red;
                                case 0:
                                    return (Brush)Brushes.Black;
                                case 1:
                                    return (Brush)Brushes.Green;
                            }
                            break;
                        case 11:
                            switch (System.Convert.ToString(value))
                            {
                                case "prog":
                                    return LocalizedLangs.Instance["program"];
                                case "av":
                                    return LocalizedLangs.Instance["aviation"];
                                case "service":
                                    return LocalizedLangs.Instance["service"];
                                case "hotel":
                                    return LocalizedLangs.Instance["hotel_cruise"];
                                case "room":
                                    return LocalizedLangs.Instance["roomlist"];
                                case "transport":
                                    return LocalizedLangs.Instance["transport"];
                                case "settlement":
                                    return LocalizedLangs.Instance["settelement"];
                            }
                            break;
                        case 12:
                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return LocalizedLangs.Instance["not_started"];
                                case 1:
                                    return LocalizedLangs.Instance["in_progress"];
                                case 2:
                                    return LocalizedLangs.Instance["completed"];
                                case 3:
                                    return LocalizedLangs.Instance["deferred"];
                                case 4:
                                    return LocalizedLangs.Instance["waiting_on_someone_else"];
                            }
                            break;
                        case 13:
                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return (Brush)Brushes.Red;
                                case 1:
                                    return (Brush)Brushes.Blue;
                                case 2:
                                    return (Brush)Brushes.Green;
                                case 3:
                                    return (Brush)Brushes.DarkRed;
                                    break;
                                case 4:
                                    return (Brush)Brushes.DarkOrange;
                            }
                            break;
                        case 14:
                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return LocalizedLangs.Instance["high"];
                                case 1:
                                    return LocalizedLangs.Instance["normal"];
                                case 2:
                                    return LocalizedLangs.Instance["low"];
                            }
                            break;
                        case 15:
                            switch (System.Convert.ToInt32(value))
                            {
                                case 0:
                                    return (Brush)Brushes.DarkRed;
                                case 1:
                                    return (Brush)Brushes.Red;
                                case 2:
                                    return (Brush)Brushes.OrangeRed;
                            }
                            break;
                        case 16:
                            if (System.Convert.ToInt32(value) >= 0)
                            {
                                return (Brush)Brushes.Green;
                            }
                            else
                            {
                                return (Brush)Brushes.Red;
                            }
                            break;
                        case 17:
                            if (System.Convert.ToInt32(value) == 0)
                            {
                                return 0;
                            }
                            else
                            {
                                return value;
                            }
                            break;
                    }
                }
            }catch{}

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
