using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Travel_Company.classses
{
    internal class AccountingQueries
    {

        public static DataTable getProgsAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(
                    "  SELECT Bookings.booking_id, Bookings.booking_name, Bookings.booking_status, " +
                    "Bookings.booking_file_id, " +
                    "Sum(TrProgram.tp_qty) AS tot_qty, " +
                    "Count(IIf([TrProgram]![tp_paid]=Yes,1,Null)) AS count_tp_true, " +
                    "Count(TrProgram.tp_paid) AS count_tp, " +
                    "Sum(TrProgram.tp_cost*TrProgram.tp_qty) AS tot_buy, " +
                    "Sum(TrProgram.tp_sale*TrProgram.tp_qty) AS tot_sale, " +
                    "Sum(TrProgram.tp_paid_price) AS tot_paid, " +
                    "Programes.prog_id, Programes.prog_name, " +
                    "[tot_paid]-[tot_buy] AS tot_profit, " +
                    "Files.file_id, Files.file_name FROM Files RIGHT JOIN " +
                    "(Programes RIGHT JOIN (Bookings INNER JOIN TrProgram " +
                    "ON Bookings.booking_id = TrProgram.tp_booking_id) " +
                    "ON Programes.prog_id = TrProgram.tp_prog_id) " +
                    "ON Files.file_id = Bookings.booking_file_id " +
                    qu+
                    "  GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                    "Bookings.booking_status, Bookings.booking_file_id, Programes.prog_id, " +
                    "Programes.prog_name, Files.file_id, Files.file_name  ");
            return CommonMethods.dataTable;
        }

        public static DataTable getAviationAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(
                    "SELECT Bookings.booking_id, Bookings.booking_name, " +
                    "Bookings.booking_status, " +
                    "Files.file_id, " +
                    "Files.file_name, " +
                    "Sum([av_buy_price]*[av_qty]) AS total_buy, " +
                    "Sum([av_sale_price]*[av_qty]) AS total_sale, " +
                    "Sum(av_paid_price) AS total_paid, " +
                    "Sum(Aviation.av_qty) AS total_qty, " +
                    "Count(IIf([Aviation]![av_paid]=Yes,1,Null)) AS count_av_true, " +
                    "Count(Aviation.av_paid) AS count_av " +
                    "FROM Files RIGHT JOIN (Bookings RIGHT JOIN Aviation " +
                    "ON Bookings.booking_id = Aviation.av_booking_id) " +
                    "ON Files.file_id = Bookings.booking_file_id " 
                    +qu+
                    "GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                    "Files.file_id, Files.file_name,  " +
                    " Bookings.booking_status "+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getTransportAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData("SELECT Bookings.booking_id, Bookings.booking_name, " +
                           "Bookings.booking_status, " +
                           " Files.file_id, Files.file_name, " +
                           "Sum([transport_buy_price]*[transport_qty]) AS total_buy, " +
                           "Sum([transport_sale_price]*[transport_qty]) AS total_sale," +
                           "Sum([transport_paid_price]) AS total_paid," +
                           "Sum(Transport.transport_qty) AS total_qty, " +
                           "Count(IIf([Transport]![transport_paid]=Yes,1,Null)) AS count_transport_true, " +
                           "Count(Transport.transport_paid) AS count_transport " +
                           "FROM (Files RIGHT JOIN Bookings " +
                           "ON Files.file_id = Bookings.booking_file_id) " +
                           " RIGHT JOIN Transport " +
                           "ON Bookings.booking_id = Transport.transport_booking_id " 
                           +qu+
                           "GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                           " Files.file_id, Files.file_name, " +
                           " Bookings.booking_status "+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getServicesAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData("SELECT Bookings.booking_id, Bookings.booking_name, " +
                           "Bookings.booking_status," +
                           "Files.file_id, Files.file_name, " +
                           "Sum([service_buy_price]*[service_qty]) AS total_buy, " +
                           "Sum([service_sale_price]*[service_qty]) AS total_sale, " +
                           "Sum([service_paid_price]) AS total_paid, " +
                           "Sum([service_qty]) AS total_qty, " +
                           "Count(IIf([Service]![service_paid]=Yes,1,Null)) AS count_service_true, " +
                           "Count(Service.service_paid) AS count_service " +
                           "FROM Files RIGHT JOIN (Bookings RIGHT JOIN Service " +
                           "ON Bookings.booking_id = Service.service_booking_id) " +
                           "ON Files.file_id = Bookings.booking_file_id " 
                           +qu+
                           "GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                           "Files.file_id, Files.file_name, " +
                           "Bookings.booking_status "+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getHotelCruiseAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(
                    "SELECT Bookings.booking_id, Bookings.booking_name, " +
                           "Bookings.booking_status," +
                           " Files.file_id, Files.file_name, " +
                           "Sum([hotel_night_buy_price]*[hotel_nights]*[hotel_qty]) AS total_buy, " +
                           "Sum([hotel_night_sale_price]*[hotel_nights]*[hotel_qty]) AS total_sale, " +
                           "Sum([hotel_paid_price]) AS total_paid, " +
                           "Sum([hotel_nights]) AS total_nights, " +
                           "Count(IIf([HotelCrusis]![hotel_paid]=Yes,1,Null)) AS count_hotel_true, " +
                           "Count(HotelCrusis.hotel_paid) AS count_hotel " +
                           "FROM Files RIGHT JOIN (Bookings RIGHT JOIN HotelCrusis " +
                           "ON Bookings.booking_id = HotelCrusis.hotel_booking_id) " +
                           "ON Files.file_id = Bookings.booking_file_id " 
                           +qu+
                           " GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                           " Files.file_id, Files.file_name, " +
                           "  Bookings.booking_status "+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getRoomListAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(
                    "SELECT Bookings.booking_id, Bookings.booking_name, " +
                    "Bookings.booking_status," +
                    " Files.file_id, Files.file_name, " +
                    "Sum([SGL]*[sgl_buy_price]*[room_nights]) AS total_buy_sgl, " +
                    "Sum([DBL]*[dbl_buy_price]*[room_nights]) AS total_buy_dbl, " +
                    "Sum([TPL]*[tpl_buy_price]*[room_nights]) AS total_buy_tpl, " +
                    "Sum([SGL]*[sgl_sale_price]*[room_nights]) AS total_sale_sgl, " +
                    "Sum([DBL]*[dbl_sale_price]*[room_nights]) AS total_sale_dbl, " +
                    "Sum([TPL]*[tpl_sale_price]*[room_nights]) AS total_sale_tpl, " +
                    "[total_buy_sgl]+[total_buy_dbl]+[total_buy_tpl] AS total_buy, " +
                    "[total_sale_sgl]+[total_sale_dbl]+[total_sale_tpl] AS total_sale, " +
                    "Sum(RoomList.room_paid_price) AS total_paid, " +
                    "Sum(RoomList.SGL) AS total_sgl, Sum(RoomList.DBL) AS total_dbl, " +
                    "Sum(RoomList.TPL) AS total_tpl, " +
                    "Sum(RoomList.room_nights) AS total_nights, " +
                    "Count(IIf([RoomList]![room_paid]=Yes,1,Null)) AS count_room_true, " +
                    "Count(RoomList.room_paid) AS count_room " +
                    "FROM Files RIGHT JOIN (Bookings RIGHT JOIN RoomList " +
                    "ON Bookings.booking_id = RoomList.room_booking_id) " +
                    "ON Files.file_id = Bookings.booking_file_id " 
                    +qu+
                    "GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                    " Files.file_id, Files.file_name, " +
                    " Bookings.booking_status "+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getProgramesAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(
                    "SELECT Bookings.booking_id, Bookings.booking_name, " +
                    "Bookings.booking_program_paid, " +
                    "Bookings.booking_status,  " +
                    "Files.file_id, Files.file_name, Programes.prog_id, Programes.prog_name, " +
                    "Sum(DayActivity.activity_buy_price) AS total_buy, " +
                    "Sum(DayActivity.activity_sale_price) AS total_sale, " +
                    "Bookings.booking_tot_paxs, [booking_tot_paxs]*[total_buy] AS final_buy, " +
                    "[booking_tot_paxs]*[total_sale] AS final_sale " +
                    "FROM ((Programes RIGHT JOIN (Files RIGHT JOIN Bookings " +
                    "ON Files.file_id = Bookings.booking_file_id) " +
                    "ON Programes.prog_id = Bookings.booking_prog_id) LEFT JOIN ProgDays " +
                    "ON Programes.prog_id = ProgDays.day_prog_id) LEFT JOIN DayActivity " +
                    "ON ProgDays.day_id = DayActivity.activity_day_id " 
                    +qu+
                    "GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                    "Files.file_id, Files.file_name, Programes.prog_id, Programes.prog_name, " +
                    "Bookings.booking_tot_paxs, Bookings.booking_status, Bookings.booking_program_paid "+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getAllAccounts(string qu)
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(
                    "SELECT Bookings.booking_id, Bookings.booking_name, " +
                    "Files.file_id, " +
                    "Files.file_name, " +
                    "Sum([av_qty]*[av_buy_price]) AS total_av_buy, " +
                    "Sum([transport_buy_price]*[transport_qty]) AS total_transport_buy, " +
                    "Sum([service_buy_price]*[service_qty]) AS total_service_buy, " +
                    "Sum([hotel_night_buy_price]*[hotel_nights]*[hotel_qty]) AS total_hotel_buy, " +
                    "Sum([SGL]*[sgl_buy_price]*[room_nights]+[DBL]*[dbl_buy_price]*[room_nights]" +
                    "+[TPL]*[tpl_buy_price]*[room_nights]) AS total_room_buy, " +
                    "SUM([tp_cost]*[tp_qty]) AS total_prog_buy, " +


                    "Sum([av_paid_price]) AS total_av_paid, " +
                    "Sum([transport_paid_price]) AS total_transport_paid, " +
                    "Sum([service_paid_price]) AS total_service_paid, " +
                    "Sum([hotel_paid_price]) AS total_hotel_paid, " +
                    "Sum(room_paid) AS total_room_paid, " +
                    "SUM(tp_paid_price) AS total_prog_paid, " +


                    "Sum([av_sale_price]*[av_qty]) AS total_av_sale, " +
                    "Sum([transport_sale_price]*[transport_qty]) AS total_transport_sale, " +
                    "Sum([service_sale_price]*[service_qty]) AS total_service_sale, " +
                    "Sum([hotel_night_sale_price]*[hotel_nights]*[hotel_qty]) AS total_hotel_sale, " +
                    "Sum([SGL]*[sgl_sale_price]*[room_nights]+[DBL]*[dbl_sale_price]*[room_nights]" +
                    "+[TPL]*[tpl_sale_price]*[room_nights]) AS total_room_sale, " +
                    "SUM([tp_sale]*[tp_qty]) AS total_prog_sale, " +

                    "[total_av_buy]+[total_transport_buy]+[total_service_buy]+[total_hotel_buy]" +
                    "+[total_room_buy]+[total_prog_buy] AS final_buy, " +

                    "[total_av_paid]+[total_transport_paid]+[total_service_paid]+[total_hotel_paid]" +
                    "+[total_room_paid]+[total_prog_paid] AS final_paid, " +

                    "[total_av_sale]+[total_transport_sale]+[total_service_sale]" +
                    "+[total_hotel_sale]+[total_room_sale]+[total_prog_sale] AS final_sale, " +


                    "Bookings.booking_status " +
                    // "FROM (((((((Programes RIGHT JOIN (Files " +
                    // "RIGHT JOIN Bookings ON Files.file_id = Bookings.booking_file_id) " +
                    // "ON Programes.prog_id = Bookings.booking_prog_id) LEFT JOIN Aviation " +
                    // "ON Bookings.booking_id = Aviation.av_booking_id) LEFT JOIN HotelCrusis " +
                    // "ON Bookings.booking_id = HotelCrusis.hotel_booking_id) LEFT JOIN RoomList " +
                    // "ON Bookings.booking_id = RoomList.room_booking_id) LEFT JOIN ProgDays " +
                    // "ON Programes.prog_id = ProgDays.day_prog_id) LEFT JOIN DayActivity " +
                    // "ON ProgDays.day_id = DayActivity.activity_day_id) LEFT JOIN Transport " +
                    // "ON Bookings.booking_id = Transport.transport_booking_id) LEFT JOIN Service " +
                    // "ON Bookings.booking_id = Service.service_booking_id " +
                    " FROM Programes RIGHT JOIN (((((((Files RIGHT JOIN Bookings " +
                    "ON Files.file_id = Bookings.booking_file_id) LEFT JOIN Aviation " +
                    "ON Bookings.booking_id = Aviation.av_booking_id) LEFT JOIN HotelCrusis " +
                    "ON Bookings.booking_id = HotelCrusis.hotel_booking_id) LEFT JOIN RoomList " +
                    "ON Bookings.booking_id = RoomList.room_booking_id) LEFT JOIN Service " +
                    "ON Bookings.booking_id = Service.service_booking_id) LEFT JOIN Transport " +
                    "ON Bookings.booking_id = Transport.transport_booking_id) LEFT JOIN TrProgram " +
                    "ON Bookings.booking_id = TrProgram.tp_booking_id) " +
                    "ON Programes.prog_id = TrProgram.tp_prog_id "+
                    qu+
                    "GROUP BY Bookings.booking_id, Bookings.booking_name, Files.file_id, " +
                    "Files.file_name,  " +
                    "Bookings.booking_status ");
            return CommonMethods.dataTable;
        }

        public static DataTable getTransactionAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(" SELECT Bookings.booking_id, Bookings.booking_name," +
                           "Bookings.booking_status, " +
                           "Users.user_id, " +
                           " Files.file_id, " +
                           "Files.file_name, Sum(Transac.tran_amount) AS tot_amount " +
                           "FROM Files RIGHT JOIN (Bookings " +
                           "RIGHT JOIN ((Users RIGHT JOIN Transac " +
                           "ON Users.user_id = Transac.tran_user_id) LEFT JOIN Safe " +
                           "ON Transac.tran_id = Safe.safe_tran_id) " +
                           "ON Bookings.booking_id = Transac.tran_booking_id) " +
                           "ON Files.file_id = Bookings.booking_file_id " 
                           +qu+
                           "GROUP BY Bookings.booking_id, Bookings.booking_name, " +
                           "Users.user_id, " +
                           "Files.file_id, Files.file_name, Bookings.booking_status  "+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getAllTransactionAccounts(string qu="", string order="")
        {
            CommonMethods.dataTable = new DataTable();
            
            CommonMethods.dataTable = 
                DB.getData(
                    " SELECT Transac.*, Users.user_id, Users.user_name, " +
                    "Bookings.booking_id, Bookings.booking_name, Bookings.booking_file_id, " +
                    "Files.file_id, Files.file_name, Contacts.contact_id, " +
                    "Contacts.contact_f_name " +
                    "FROM (Files RIGHT JOIN " +
                    "(Users RIGHT JOIN (Bookings RIGHT JOIN Transac " +
                    "ON Bookings.booking_id = Transac.tran_booking_id) " +
                    "ON Users.user_id = Transac.tran_user_id) " +
                    "ON Files.file_id = Bookings.booking_file_id) LEFT JOIN Contacts " +
                    "ON Transac.tran_emp_id = Contacts.contact_id  "+qu+order);
            return CommonMethods.dataTable;
        }

        public static DataTable getSubTransactionAccounts(string qu, string order="")
        {
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = 
                DB.getData(" SELECT Transac.*, Users.user_id, Users.user_name, " +
                           "Bookings.booking_id, Bookings.booking_name, Bookings.booking_status " +
                           "FROM Bookings INNER JOIN (Users INNER JOIN Transac " +
                           "ON Users.user_id = Transac.tran_user_id) " +
                           "ON Bookings.booking_id = Transac.tran_booking_id "+qu);
            return CommonMethods.dataTable;
        }


        #region paid percent queries

        public static DataTable getPaidAviation(string qu="")
        {
            if (qu == "")
            {
                qu += " WHERE  av_paid=1 ";
            }
            else
            {
                qu += " AND  av_paid=1 ";
            }
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = DB.getData(
                "SELECT av_booking_id, " +
                "SUM(av_paid_price) AS av_paid " + 
                " FROM Aviation " + qu+
                "GROUP BY av_booking_id " );
            return CommonMethods.dataTable;
        }

        public static DataTable getPaidTransport(string qu="")
        {
            if (qu == "")
            {
                qu += " WHERE  transport_paid=1 ";
            }
            else
            {
                qu += " AND  transport_paid=1 ";
            }
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = DB.getData(
                "SELECT transport_booking_id, " +  
                " SUM(transport_paid_price) AS transport_paid " + 
                " FROM Transport " + qu+
                " GROUP BY transport_booking_id" );
            return CommonMethods.dataTable;
        }

        public static DataTable getPaidService(string qu="")
        {
            if (qu == "")
            {
                qu += " WHERE  service_paid=1 ";
            }
            else
            {
                qu += " AND  service_paid=1 ";
            }
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = DB.getData(
                "SELECT service_booking_id, " +
                " SUM(service_paid_price) AS service_paid " + 
                " FROM Service " + qu+
                " GROUP BY service_booking_id " );
            return CommonMethods.dataTable;
        }

        public static DataTable getPaidHotel(string qu="")
        {
            if (qu == "")
            {
                qu += " WHERE  hotel_paid=1 ";
            }
            else
            {
                qu += " AND  hotel_paid=1 ";
            }
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = DB.getData(
                "SELECT hotel_booking_id, " +
                " SUM(hotel_paid_price) AS hotel_paid " +
                " FROM HotelCrusis " + qu+
                " GROUP BY hotel_booking_id " );
            return CommonMethods.dataTable;
        }

        public static DataTable getPaidRoom(string qu="")
        {
            if (qu == "")
            {
                qu += " WHERE  room_paid=1 ";
            }
            else
            {
                qu += " AND  room_paid=1 ";
            }
            CommonMethods.dataTable = new DataTable();
            CommonMethods.dataTable = DB.getData(
                "SELECT room_booking_id, " +
                //      "Sum(sgl_sale_price*SGL*room_nights) as sgl_sale, " +
                //      "Sum(dbl_sale_price*DBL*room_nights) as dbl_sale, " +
                //      "Sum(tpl_sale_price*TPL*room_nights) as tpl_sale, " +
                // " sgl_sale+dbl_sale+tpl_sale as tot_paid " +
                " SUM(room_paid_price) as room_paid " +
                     "FROM RoomList " + qu+
                " GROUP BY room_booking_id " );
            return CommonMethods.dataTable;
        }

        #endregion

    }
}
