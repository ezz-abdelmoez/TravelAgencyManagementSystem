using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Travel_Company.pages.accountings;
using Travel_Company.pages.controller;

namespace Travel_Company.classses
{
    internal class FinishQueries
    {
        public static PayCtr payCtr;
        public static double paidValue, valueToPay;
        public static PopupWindow popWin;

        private static void payMethod(double val=-1)
        {
            paidValue = val;
        }

        public static void finishAviation(int bookId, bool ready=false)
        {
            CommonMethods.pubTable = CommonMethods
                .getAviations($" WHERE av_booking_id={bookId} " +
                              $"AND av_paid=0 ");
            if(!ready)
            {
                
                MyHelper.totalSale = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }
                    catch
                    {
                    }
                }

                paidValue = -1;
                payCtr = new PayCtr(payMethod, MyHelper.totalSale.ToString());
                popWin = new PopupWindow();
                popWin.popupContainer.Children.Add(payCtr);
                popWin.ShowDialog();
                if (paidValue == -1)
                {
                    return;
                }
            }

            for (int i =0; i < CommonMethods.pubTable.Rows.Count; i++)
            {
                try
                {
                    valueToPay = Convert.ToDouble(CommonMethods.pubTable.Rows[i]["tot_sale"]);
                    if (i == CommonMethods.pubTable.Rows.Count - 1 && paidValue > 0 && !ready)
                    {
                        valueToPay = paidValue;
                    } else if (paidValue >= valueToPay)
                    {
                        paidValue -= valueToPay;
                    }
                    else if(paidValue > 0  && paidValue < valueToPay)
                    {
                        valueToPay = paidValue;
                        paidValue = 0;
                    }
                    else if(paidValue == 0)
                    {
                        valueToPay = 0;
                    }

                    CommonMethods.updatePayAviation(
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["av_id"]), 
                        valueToPay, false);

                    if (valueToPay == 0) continue;
                    CommonMethods.insertTransacation(
                        bookId,
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["av_id"]),
                        1,
                        valueToPay,
                        "",
                        1
                    );

                    CommonMethods.updateSafe(valueToPay, "+");

                }catch{}
            }
            if(!ready)
                MessageBox.Show("done");
        }

        public static void finishHotel(int bookId, bool ready=false)
        {
            CommonMethods.pubTable = CommonMethods
                .getHotelCruise(
                    $" WHERE hotel_booking_id={bookId} " +
                    $"AND hotel_paid=0 ");
            if(!ready)
            {
                MyHelper.totalSale = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }
                    catch
                    {
                    }
                }

                paidValue = -1;
                payCtr = new PayCtr(payMethod, MyHelper.totalSale.ToString());
                popWin = new PopupWindow();
                popWin.popupContainer.Children.Add(payCtr);
                popWin.ShowDialog();
                if (paidValue == -1)
                {
                    return;
                }
            }


            for (int i =0; i < CommonMethods.pubTable.Rows.Count; i++)
            {
                try
                {
                    valueToPay = Convert.ToDouble(CommonMethods.pubTable.Rows[i]["tot_sale"]);
                    if (i == CommonMethods.pubTable.Rows.Count - 1 && paidValue > 0 && !ready)
                    {
                        valueToPay = paidValue;
                    } else if (paidValue >= valueToPay)
                    {
                        paidValue -= valueToPay;
                    }
                    else if(paidValue > 0  && paidValue < valueToPay)
                    {
                        valueToPay = paidValue;
                        paidValue = 0;
                    }
                    else if(paidValue == 0)
                    {
                        valueToPay = 0;
                    }


                    CommonMethods.updatePayHotel(
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["hotel_id"]),
                        valueToPay,
                        false);

                    if (valueToPay == 0) continue;
                    CommonMethods.insertTransacation(
                        bookId,
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["hotel_id"]),
                        4,
                        valueToPay,
                        "", //"دفع كل رحلات الطياران",
                        1
                    );
                    CommonMethods.updateSafe(valueToPay, "+");

                }catch{}
            }
            if(!ready)
                MessageBox.Show("done");
        }

        public static void finishProgram(int bookId, bool ready=false)
        {
            CommonMethods.pubTable = new DataTable();
            CommonMethods.pubTable = DBFilter.filterProgs(bookId:bookId);
            if(!ready)
            {
                
                paidValue = -1;
                payCtr = new PayCtr(payMethod,
                    CommonMethods.pubTable.Rows[0]["tot_sale"].ToString());
                popWin = new PopupWindow();
                popWin.popupContainer.Children.Add(payCtr);
                popWin.ShowDialog();
                if (paidValue == -1)
                {
                    return;
                }
            }


            for (int i =0; i < CommonMethods.pubTable.Rows.Count; i++)
            {
                try
                {
                    valueToPay = Convert.ToDouble(CommonMethods.pubTable.Rows[i]["tot_sale"]);
                    if (i == CommonMethods.pubTable.Rows.Count - 1 && paidValue > 0 && !ready)
                    {
                        valueToPay = paidValue;
                    } else if (paidValue >= valueToPay)
                    {
                        paidValue -= valueToPay;
                    }
                    else if(paidValue > 0  && paidValue < valueToPay)
                    {
                        valueToPay = paidValue;
                        paidValue = 0;
                    }
                    else if(paidValue == 0)
                    {
                        valueToPay = 0;
                    }


                    CommonMethods.updatePayProgs(
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["tp_id"]),
                        valueToPay,
                        false);

                    if (valueToPay == 0) continue;
                    CommonMethods.insertTransacation(
                        bookId,
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["tp_id"]),
                        0,
                        valueToPay,
                        "", //"دفع كل رحلات الطياران",
                        1
                    );
                    CommonMethods.updateSafe(valueToPay, "+");

                }catch{}
            }

            
           //
           // CommonMethods.updatePayProgBooking(
           //      Convert.ToInt32(CommonMethods.pubTable.Rows[0]["tp_id"]), 
           //      valueToPay,false); 
           if(!ready)
               MessageBox.Show("done");
        }

        public static void finishRoom(int bookId, bool ready=false)
        {
            CommonMethods.pubTable = CommonMethods
                .getRoomlist($" WHERE room_booking_id={bookId} " +
                             $"AND room_paid=0");
            if(!ready)
            {
                MyHelper.totalSale = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }
                    catch
                    {
                    }
                }

                paidValue = -1;
                payCtr = new PayCtr(payMethod, MyHelper.totalSale.ToString());
                popWin = new PopupWindow();
                popWin.popupContainer.Children.Add(payCtr);
                popWin.ShowDialog();
                if (paidValue == -1)
                {
                    return;
                }
            }

            for (int i =0; i < CommonMethods.pubTable.Rows.Count; i++)
            {
                try
                {
                    valueToPay = Convert.ToDouble(CommonMethods.pubTable.Rows[i]["tot_sale"]);
                    if (i == CommonMethods.pubTable.Rows.Count - 1 && paidValue > 0 && !ready)
                    {
                        valueToPay = paidValue;
                    } else if (paidValue >= valueToPay)
                    {
                        paidValue -= valueToPay;
                    }
                    else if(paidValue > 0  && paidValue < valueToPay)
                    {
                        valueToPay = paidValue;
                        paidValue = 0;
                    }
                    else if(paidValue == 0)
                    {
                        valueToPay = 0;
                    }
                    

                    CommonMethods.updatePayRoom(
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["room_id"]), 
                        valueToPay, false);

                    if (valueToPay == 0) continue;
                    CommonMethods.insertTransacation(
                        bookId,
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["room_id"]),
                        5,
                        valueToPay,
                        "", //"دفع تكاليف الغرف",
                        1
                    );
                    CommonMethods.updateSafe(valueToPay, "+");
                }catch{}
            }

            if(!ready)
                MessageBox.Show("done");
        }

        public static void finishService(int bookId, bool ready=false)
        {
            CommonMethods.pubTable = CommonMethods
                .getServices(
                    $" WHERE service_booking_id={bookId} " +
                    $"AND service_paid=0");

            if(!ready)
            {
                MyHelper.totalSale = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }
                    catch
                    {
                    }
                }

                paidValue = -1;
                payCtr = new PayCtr(payMethod, MyHelper.totalSale.ToString());
                popWin = new PopupWindow();
                popWin.popupContainer.Children.Add(payCtr);
                popWin.ShowDialog();
                if (paidValue == -1)
                {
                    return;
                }
            }

            for (int i =0; i < CommonMethods.pubTable.Rows.Count; i++)
            {
                try
                {
                    valueToPay = Convert.ToDouble(CommonMethods.pubTable.Rows[i]["tot_sale"]);
                    if (i == CommonMethods.pubTable.Rows.Count - 1 && paidValue > 0 && !ready)
                    {
                        valueToPay = paidValue;
                    } else if (paidValue >= valueToPay)
                    {
                        paidValue -= valueToPay;
                    }
                    else if(paidValue > 0  && paidValue < valueToPay)
                    {
                        valueToPay = paidValue;
                        paidValue = 0;
                    }
                    else if(paidValue == 0)
                    {
                        valueToPay = 0;
                    }

                    CommonMethods.updatePayService(
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["service_id"]),
                        valueToPay, false);

                    if(valueToPay == 0) continue;
                    CommonMethods.insertTransacation(
                        bookId,
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["service_id"]),
                        3,
                        valueToPay,
                        "", //"دفع تكاليف الخدمات",
                        1
                    );
                    CommonMethods.updateSafe(valueToPay, "+");

                }catch{}
            }

            if(!ready)
                MessageBox.Show("done");
        }

        public static void finishTransport(int bookId, bool ready=false)
        {
            CommonMethods.pubTable = CommonMethods
                .getTransports(
                    $" WHERE transport_booking_id={bookId} " +
                    $"AND transport_paid=0");

            if(!ready)
            {
                MyHelper.totalSale = 0;
                foreach (DataRow row in CommonMethods.pubTable.Rows)
                {
                    try
                    {
                        MyHelper.totalSale += Convert.ToDouble(row["tot_sale"]);
                    }
                    catch
                    {
                    }
                }

                paidValue = -1;
                payCtr = new PayCtr(payMethod, MyHelper.totalSale.ToString());
                popWin = new PopupWindow();
                popWin.popupContainer.Children.Add(payCtr);
                popWin.ShowDialog();
                if (paidValue == -1)
                {
                    return;
                }

                
            }
            
            for (int i =0; i < CommonMethods.pubTable.Rows.Count; i++)
            {
                try
                {
                    valueToPay = Convert.ToDouble(CommonMethods.pubTable.Rows[i]["tot_sale"]);
                    if (i == CommonMethods.pubTable.Rows.Count - 1 && paidValue > 0 && !ready)
                    {
                        valueToPay = paidValue;
                    } else if (paidValue >= valueToPay)
                    {
                        paidValue -= valueToPay;
                    }
                    else if(paidValue > 0  && paidValue < valueToPay)
                    {
                        valueToPay = paidValue;
                        paidValue = 0;
                    }
                    else if(paidValue == 0)
                    {
                        valueToPay = 0;
                    }

                    CommonMethods.updatePayTransport(
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["transport_id"]), 
                        valueToPay, false);

                    if (valueToPay == 0) continue;
                    CommonMethods.insertTransacation(
                        bookId,
                        Convert.ToInt32(CommonMethods.pubTable.Rows[i]["transport_id"]),
                        2,
                        valueToPay,
                        "", //"دفع تكاليف التنقلات",
                        1
                    );
                    CommonMethods.updateSafe(valueToPay, "+");

                }catch{}
            }

            if(!ready)
                MessageBox.Show("done");
        }

        public static void finishBooking(int bookId, double value)
        {
            paidValue = -1;
            payCtr = new PayCtr(payMethod, value.ToString());
            popWin = new PopupWindow();
            popWin.popupContainer.Children.Add(payCtr);
            popWin.ShowDialog();
            if (paidValue == -1)
            {
                return;
            }
            
            finishProgram(bookId, true);
            finishAviation(bookId, true);
            finishTransport(bookId, true);
            finishService(bookId, true);
            finishHotel(bookId, true);
            finishRoom(bookId, true);


            DB.Update($"UPDATE Bookings SET booking_status=1 " +
                      $"WHERE booking_id={bookId}");

            MessageBox.Show("done");
        }

    }
}
