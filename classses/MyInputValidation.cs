using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace Travel_Company.classses
{
    internal class MyInputValidation
    {

        public static double val;
        public static Regex regex = new Regex("[^0-9]+");

        public static void checkDouble(object sender, TextCompositionEventArgs e)
        {
            try
            {
                e.Handled = !double.TryParse(
                    (sender as TextBox).Text.Insert((sender as TextBox).SelectionStart, e.Text),
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture,
                    out val);
            }catch{}
        }
        public static void checkNum(object sender, TextCompositionEventArgs e)
        {
            try
            {
                e.Handled = regex.IsMatch(e.Text);
            }catch{}
        }

    }
}
