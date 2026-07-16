
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Travel_Company.classses
{
    class MultiCheckPaid : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (parameter != null)
                {

                    switch (System.Convert.ToInt32(parameter))
                    {
                        case 0:
                            if (MainWindow.isMaster == 1 &&
                                System.Convert.ToInt32(values[0]) == 0 &&
                                System.Convert.ToInt32(values[1]) == 0
                               )
                            {
                                return Visibility.Visible;
                            }
                            else
                            {
                                return Visibility.Collapsed;
                            }

                            break;
                        case 1:
                            if (MainWindow.isMaster == 1 &&
                                System.Convert.ToInt32((object)values[0]) == 0
                               )
                            {
                                return Visibility.Visible;
                            }
                            else
                            {
                                return Visibility.Collapsed;
                            }

                            break;
                        case 2:
                            if (MainWindow.isMaster == 1 &&
                                System.Convert.ToInt32((object)values[0]) == 0 &&
                                System.Convert.ToInt32((object)values[1]) !=
                                System.Convert.ToInt32((object)values[2])
                               )
                            {
                                return Visibility.Visible;
                            }
                            else
                            {
                                return Visibility.Collapsed;
                            }

                            break;
                        case 3:
                            if (
                                System.Convert.ToDouble((object)values[0]) >= 
                                System.Convert.ToDouble((object)values[1]) 
                               )
                            {
                                return (Brush)Brushes.Green;
                            }
                            else
                            {
                                return (Brush)Brushes.Red;
                            }

                            break;
                        case 4:
                            if (MainWindow.isMaster == 1 &&
                                System.Convert.ToInt32(values[0]) == 0 &&
                                System.Convert.ToInt32(values[1]) == 1
                               )
                            {
                                return Visibility.Visible;
                            }
                            else
                            {
                                return Visibility.Collapsed;
                            }

                            break;
                    }
                }
            }catch{}

            return null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
