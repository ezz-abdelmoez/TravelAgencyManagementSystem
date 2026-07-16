using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Travel_Company.pagination.Models
{
    internal class RoomListModel
    {
        public int id { get; set; }
        public int room_id { get; set; }
        public int room_booking_id { get; set; }
        public string file_name { get; set; }
        public string booking_name { get; set; }
        public int booking_status { get; set; }
        public int room_paid { get; set; }
        public DateTime room_t_date { get; set; }
        public string room_pass_name { get; set; }
        public int room_nights { get; set; }
        public int SGL { get; set; }
        public int DBL { get; set; }
        public int TPL { get; set; }

        public double sgl_buy_price { get; set; }
        public double sgl_sale_price { get; set; }
        public double tot_sgl_buy { get; set; }
        public double tot_sgl_sale { get; set; }
        public string sgl_names { get; set; }

        public double dbl_buy_price { get; set; }
        public double dbl_sale_price { get; set; }
        public double tot_dbl_buy { get; set; }
        public double tot_dbl_sale { get; set; }
        public string dbl_names { get; set; }

        public double tpl_buy_price { get; set; }
        public double tpl_sale_price { get; set; }
        public double tot_tpl_buy { get; set; }
        public double tot_tpl_sale { get; set; }
        public string tpl_names { get; set; }

        public double tot_buy { get; set; }
        public double tot_sale { get; set; }
        public double room_paid_price { get; set; }
        public double room_profit { get; set; }


        public RoomListModel(int id, int roomId, int roomBookingId, string fileName, 
            string bookingName, int bookingStatus, int roomPaid, DateTime roomTDate, 
            string roomPassName, int roomNights, int sgl, int dbl, int tpl, double sglBuyPrice, 
            double sglSalePrice, double totSglBuy, double totSglSale, string sglNames, 
            double dblBuyPrice, double dblSalePrice, double totDblBuy, double totDblSale, 
            string dblNames, double tplBuyPrice, double tplSalePrice, double totTplBuy, 
            double totTplSale, string tplNames, double totBuy, double totSale, 
            double roomPaidPrice, double roomProfit)
        {
            this.id = id;
            room_id = roomId;
            room_booking_id = roomBookingId;
            file_name = fileName;
            booking_name = bookingName;
            booking_status = bookingStatus;
            room_paid = roomPaid;
            room_t_date = roomTDate;
            room_pass_name = roomPassName;
            room_nights = roomNights;
            SGL = sgl;
            DBL = dbl;
            TPL = tpl;
            sgl_buy_price = sglBuyPrice;
            sgl_sale_price = sglSalePrice;
            tot_sgl_buy = totSglBuy;
            tot_sgl_sale = totSglSale;
            sgl_names = sglNames;
            dbl_buy_price = dblBuyPrice;
            dbl_sale_price = dblSalePrice;
            tot_dbl_buy = totDblBuy;
            tot_dbl_sale = totDblSale;
            dbl_names = dblNames;
            tpl_buy_price = tplBuyPrice;
            tpl_sale_price = tplSalePrice;
            tot_tpl_buy = totTplBuy;
            tot_tpl_sale = totTplSale;
            tpl_names = tplNames;
            tot_buy = totBuy;
            tot_sale = totSale;
            room_paid_price = roomPaidPrice;
            room_profit = roomProfit;
        }


    }
}
