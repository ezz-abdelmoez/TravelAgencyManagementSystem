using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Travel_Company.pages.controller;

namespace Travel_Company.classses
{
    internal class IsPayCash
    {
        public static string isPay="";
        public static PopupWindow popWin;

        private static void payMethod(double val=-1)
        {
            //MessageBox.Show(val.ToString());
            FinishQueries.paidValue = val;
        }

        public static void showPayWin(double salePrice)
        {
            FinishQueries.paidValue = -1;
            FinishQueries.payCtr = new PayCtr(payMethod, salePrice.ToString());
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(FinishQueries.payCtr);
            popWin.ShowDialog();
            if (FinishQueries.paidValue == -1)
            {
                return;
            }
            
        }

        public static void earnMoney()
        {
            if (isPay == "free")
            {
                return;
            }


        }

        public static void loseMoney(bool show,
            int bookId, int serviceId, int serviceType, double amount, double salePrice,
            string table, string paidCol, string idCol, int isPaid, 
            int id, bool flag
            )
        {

            if (show)
            {
                showPayWin(salePrice);
            }

            if (isPay == "free")
            {
                return;
            }

            CommonMethods.updateSafe(
                amount, "-");

            CommonMethods.insertTransacation(
                bookId, 
                serviceId,
                serviceType,
                amount,
                "",
                -1
            );
            
            DB.Update($"UPDATE '{table}' SET '{paidCol}'={isPaid}, " +
                      $"av_paid_price={amount} WHERE '{idCol}'={id}", flag);

        }


    }
}
