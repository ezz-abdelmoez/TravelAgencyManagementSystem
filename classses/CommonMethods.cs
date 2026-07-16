using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Windows.Media.Imaging;
using System.Xaml;
using Travel_Company.Dictionaries;
using Application = System.Windows.Forms.Application;
using MessageBox = System.Windows.MessageBox;

namespace Travel_Company.classses
{
    class CommonMethods
    {
        public static DataTable pubTable;
        public static DataTable usedTable;
        public static DataTable removedTable;
        public static DataRow pubRow;
        public static DataView pubDataView;
        public static string docsPath= Path.GetDirectoryName(Application.ExecutablePath)+"\\files\\docs";
        public static string imgsPath=Path.GetDirectoryName(Application.ExecutablePath)+"\\files\\imgs";
        public static string langCode;
        public static DataRowView dataRowView;

        public static int lastId = -1;

        public static string themeColor, myQu="";
        public static List<string> namesList = new List<string>();

        public static DataTable dataTable;

        public static bool beSure(string title, string description)
        {
            if (MessageBox.Show(description, title, MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region Transactions Queries

        public static DataTable getTransaction(string qu="")
        {
            dataTable = new DataTable();
            dataTable = DB.getData(
                "SELECT Transac.*, Users.user_id, Users.user_name, Bookings.booking_id, " +
                "Bookings.booking_name " +
                "FROM Bookings RIGHT JOIN (Users RIGHT JOIN Transac " +
                "ON Users.user_id = Transac.tran_user_id) " +
                "ON Bookings.booking_id = Transac.tran_booking_id " + qu);
            return dataTable;
        }

        public static void insertTransacation(int bookId, int serviceId,
            int serviceType, double amount, string notes, int dir)
        {
            string stype = "";
            switch (serviceType)
            {
                case 0:
                    stype = "prog";
                    break;
                case 1:
                    stype = "av";
                    break;
                case 2:
                    stype = "transport";
                    break;
                case 3:
                    stype = "service";
                    break;
                case 4:
                    stype = "hotel";
                    break;
                case 5:
                    stype = "room";
                    break;
                case 6:
                    stype = "settlement";
                    break;
            }

            DB.Insert("INSERT INTO Transac(tran_user_id, tran_booking_id, " +
                      "tran_service_id, " +
                      "tran_service_type, tran_amount, tran_notes, tran_dir, " +
                      "tran_date) " +
                      $"VALUES({MainWindow.userId}, {bookId}, {serviceId}, " +
                      $"'{stype}', {amount}, '{notes}', {dir}, " +
                      $"{DateTime.Now.ToOADate()})", false
                      );
        }

        public static void deleteTransaction(string type, int service_id, int dir=-1)
        {
            myQu = "DELETE * FROM Transac WHERE";
            switch (type)
            {
                case "settlement":
                    myQu += " ";
                    return;
                case "prog":
                    myQu += $" tran_service_type='prog' AND tran_booking_id={service_id} ";
                    break; 
                case "av":
                    myQu += $" tran_service_type='av' AND tran_service_id={service_id} ";
                    break;
                case "transport":
                    myQu += $" tran_service_type='transport' AND tran_service_id={service_id} ";
                    break;
                case "service":
                    myQu += $" tran_service_type='service' AND tran_service_id={service_id} ";
                    break;
                case "room":
                    myQu += $" tran_service_type='room' AND tran_service_id={service_id} ";
                    break;
                case "hotel":
                    myQu += $" tran_service_type='hotel' AND tran_service_id={service_id} ";
                    break;

                case "comming":
                    myQu += $" tran_id={service_id} ";
                    break;
                case "running":
                    myQu += $" tran_id={service_id} ";
                    break;
                case "emp":
                    myQu += $" tran_id={service_id} ";
                    break;
            }

            myQu += $" AND tran_dir={dir} ";

            DB.Delete(myQu, false);
        }

        // public static void updateTransaction(string type, int service_id, 
        //     bool isPaid)
        // {
        //     myQu = "UPDATE Transac ";
        //     switch (type)
        //     {
        //         case "settlement":
        //             myQu += " ";
        //             return;
        //         case "prog":
        //             myQu += $" tran_service_type='prog' AND tran_booking_id={service_id} ";
        //             break; 
        //         case "av":
        //             myQu += $" tran_service_type='av' AND tran_service_id={service_id} ";
        //             break;
        //         case "transport":
        //             myQu += $" tran_service_type='transport' AND tran_service_id={service_id} ";
        //             break;
        //         case "service":
        //             myQu += $" tran_service_type='service' AND tran_service_id={service_id} ";
        //             break;
        //         case "room":
        //             myQu += $" tran_service_type='room' AND tran_service_id={service_id} ";
        //             break;
        //         case "hotel":
        //             myQu += $" tran_service_type='hotel' AND tran_service_id={service_id} ";
        //             break;
        //
        //         case "comming":
        //             myQu += $" tran_id={service_id} ";
        //             break;
        //         case "running":
        //             myQu += $" tran_id={service_id} ";
        //             break;
        //         case "emp":
        //             myQu += $" tran_id={service_id} ";
        //             break;
        //     }
        //
        // }
        #endregion

        #region Safe Queries

        public static bool checkSafe()
        {
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT * FROM Safe");
            if (dataTable.Rows.Count == 0)
            {
                insertInSafe(0, 0, 0);
                return true;
            }
            return true;
        }

        public static void insertInSafe(
            double newBalance, int tranId, int tranDir)
        {
            DB.Insert(
                "INSERT INTO Safe(safe_balance, safe_date, safe_tran_id, " +
                      "safe_tran_dir) " +
                      $"VALUES({newBalance}, {DateTime.Now.ToOADate()}, " +
                      $"{tranId}, {tranDir})", false
                      );
        }

        public static int updateSafe(double cash, string dir)
        {
            if (Travel_Company.Properties.Settings.Default.IsPayCash == "free")
            {
                return 1;
            }
            checkSafe();
            
            lastId = Convert.ToInt32(DB.getData("SELECT MAX(safe_id) as safeID FROM Safe")
                .Rows[0]["safeID"]);
            if (dir == "=")
            { 
                return DB.Update($"UPDATE Safe SET safe_balance= {cash}  " +
                        $"WHERE safe_id={lastId}", false);
            }

            if (cash > Convert.ToDouble(CommonMethods.getCurrentSafe()
                    .Rows[0]["sbalance"]) && dir == "-")
            {
                MessageBox.Show(
                    LocalizedLangs.Instance["safe_balance_less"]+" (" + 
                    Convert.ToDouble(CommonMethods.getCurrentSafe()
                        .Rows[0]["sbalance"])
                                    + ")");
                return 0;
            }
            

            return DB.Update($"UPDATE Safe SET safe_balance=safe_balance {dir} {cash}  " +
                      $"WHERE safe_id={lastId}", false);
        }

        public static DataTable getCurrentSafe(string qu="")
        {
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT LAST(safe_balance) as sbalance FROM Safe " + qu);
            return dataTable;
        }

        #endregion

        #region Prices Queries
        public static bool checkPrices()
        {
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT * FROM DefaultPrices");
            if (dataTable.Rows.Count > 0)
                return true;
            return false;
        }

        public static void InsertDefaultPrices()
        {
            DB.Insert("INSERT INTO " +
                      "DefaultPrices(" +
                      "price_av, price_av_percent, " +
                      "price_transport, price_transport_percent, " +
                      "price_service, price_service_percent, " +
                      "price_hotel, price_hotel_percent," +
                      "price_sgl, price_sgl_percent, " +
                      "price_dbl, price_dbl_percent, " +
                      "price_tpl, price_tpl_percent) " +
                      "VALUES(" +
                      "0, 15, " +
                      "0, 15, " +
                      "0, 15, " +
                      "0, 15, " +
                      "0, 15, " +
                      "0, 15, " +
                      "0, 15" +
                      ")");
        }
        public static DataTable getDefaultPrices()
        {
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT TOP 1 * FROM DefaultPrices");
            return dataTable;
        }

        public static void updateDefaultPrices(
            int id,
            double avPrice, double avPercent, 
            double transPrice, double transPercent,
            double servicePrice, double servicePercent, 
            double hotelPrice, double hotelPercent,
            double sglPrice, double sglPercent,
            double dblPrice, double dblPercent,
            double tplPrice, double tplPercent
            )
        {
            DB.Update("UPDATE DefaultPrices SET " +
                      $"price_av={avPrice}, " +
                      $"price_av_percent={avPercent}, " +
                      $"price_transport={transPrice}, " +
                      $"price_transport_percent={transPercent}, " +
                      $"price_service={servicePrice}, " +
                      $"price_service_percent={servicePercent}, " +
                      $"price_hotel={hotelPrice}, " +
                      $"price_hotel_percent={hotelPercent}, " +
                      $"price_sgl={sglPrice}, " +
                      $"price_sgl_percent={sglPercent}, " +
                      $"price_dbl={dblPrice}, " +
                      $"price_dbl_percent={dblPercent}, " +
                      $"price_tpl={tplPrice}, " +
                      $"price_tpl_percent={tplPercent} " +
                      $"WHERE price_id={id}"
                      );
        }
        #endregion
        

        #region Spending Queries
        public static DataTable getSpendings(string qu="")
        {
            dataTable = new DataTable();
            dataTable = DB.getData(
                "SELECT Users.user_id, Users.user_name, Transac.* " +
                "FROM Users RIGHT JOIN Transac " +
                "ON Users.user_id = Transac.tran_user_id  "+qu);
            return dataTable;
        }

        public static void InsertSpendings(double cash, string desc, 
            string notes, DateTime spendDate, int empId=-1, int type=-1, 
            int dir=-1, string ddir="-")
        {
            //if (updateSafe(cash, ddir) > 0)
            //{
            //    DB.Insert("INSERT INTO Spendings(spend_cash, spend_description, " +
            //              "spend_notes, spend_user_id, spend_date, spend_emp_id, spend_type, " +
            //              "spend_dir) " +
            //              $"VALUES({cash}, '{desc}', '{notes}', " +
            //              $"{MainWindow.userId}, {spendDate.ToOADate()}, {empId}, {type}, " +
            //              $"{dir})", false);
            //}

            if (updateSafe(cash, ddir) > 0)
            {
                DB.Insert("INSERT INTO Transac(tran_amount, tran_desc, " +
                          "tran_notes, tran_user_id, tran_date, tran_emp_id, tran_type, " +
                          "tran_dir) " +
                          $"VALUES({cash}, '{desc}', '{notes}', " +
                          $"{MainWindow.userId}, {spendDate.ToOADate()}, {empId}, {type}, " +
                          $"{dir})", false);
            }
            
        }

        public static void deleteSpending(int id, double cash, string dir="+")
        {
            DB.Delete($"DELETE * FROM Transac WHERE tran_id={id}", false);
            updateSafe(cash, dir);
        }
        #endregion
        

        #region Attachment handler

        public static DataTable getAttach(int id, string type)
        {
            dataTable = new DataTable();
            dataTable = DB.getData(
                $" SELECT * FROM Attach WHERE attach_part_id={id} " +
                $"AND attach_type='{type}' ");
            return dataTable;
        }

        public static void deleteAttach(int id, string type)
        {

            dataTable = getAttach(id, type);
            foreach (DataRow row in dataTable.Rows)
            {
                try
                {
                    File.Delete(row["attach_file"].ToString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                DB.Delete(
                    $" DELETE * FROM Attach WHERE attach_id={row["attach_id"]} ",
                    false);
            }
            
            //if (dataTable.Rows.Count > 0)
            //    DB.Delete(
            //        $" DELETE * FROM Attach WHERE attach_part_id={id} " +
            //        $"AND attach_type='{type}' ",
            //        false);
        }

        public static void insertAttach(int id, string type, string path, List<string> names, 
            string recordName, string tableName)
        {
            //if(id <= Convert.ToInt32(
            //       DB.getData($"SELECT MAX({recordName}) FROM {tableName} ")
            //           .Rows[0][0]))
            //{
            //    deleteAttach(id, type);
            //}
            
            string final_name="";
            try
            {
                if (!Directory.Exists(docsPath))
                    Directory.CreateDirectory(docsPath);
                foreach (string name in names)
                {
                    final_name = docsPath + "\\" + DateTime.Now.ToOADate()+"_"+name;
                    if(!File.Exists(final_name))
                    {
                        File.Copy(path + "\\" + name,
                            final_name,
                            true);
                    }
                    DB.Insert("INSERT INTO Attach(attach_part_id, " +
                              "attach_type, attach_file, attach_file_name) " +
                              $"VALUES({id}, '{type}', '{final_name}', '{name}')", false);
                    
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void deleteOneAttach(int attchId)
        {
            DB.Delete($"DELETE * FROM Attach WHERE attach_id={attchId}", false);
        }
        #endregion

        #region Booking Queries
        public static DataTable getBookings(string order = "", string gr="", string query="")
        {
            
            if (order == "")
            {
                order = " WHERE booking_deleted=0 ";
            }
            else
            {
                order += " AND booking_deleted=0 ";
            }

            //order += " ORDER BY date() DESC ";

            if (query == "") query = 
                " SELECT Bookings.*, Files.*, Users.* " +
            " FROM Users RIGHT JOIN (Files RIGHT JOIN Bookings " +
            "ON Files.file_id = Bookings.booking_file_id) " +
            "ON Users.user_id=Bookings.booking_added_by " + order+gr;

            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void insertBooking(string name, int file_id,  int status, 
            string notes, DateTime fromDate, DateTime toDate, string agent_name, 
            int totPass)
        {
            DB.Insert("INSERT INTO Bookings(booking_name, booking_file_id,  " +
                      "booking_status, booking_date, booking_notes, booking_from_date, booking_to_date, " +
                      "booking_added_by, booking_agent_name, booking_tot_paxs ) " +
                      $"VALUES('{name}', {file_id}, {status}, {DateTime.Now.ToOADate()}, " +
                      $"'{notes}', {fromDate.ToOADate()}, {toDate.ToOADate()}, {MainWindow.userId}, " +
                      $"'{agent_name}', {totPass})");
        }

        public static void updateBooking(int id, string name, int file_id, int status,
            string notes, DateTime fromDate, DateTime toDate, string agentName, 
            int totpass)
        {
            DB.Update($"UPDATE Bookings SET booking_name='{name}', booking_file_id={file_id}, " +
                      $" booking_status={status}, booking_notes='{notes}', " +
                      $"booking_from_date={fromDate.ToOADate()}, booking_to_date={toDate.ToOADate()}, " +
                      $"booking_agent_name='{agentName}', " +
                      $"booking_tot_paxs={totpass} " +
                      $"WHERE booking_id={id}");
        }

        public static void deleteBooking(int id)
        {
            DB.Update($"UPDATE Bookings SET booking_deleted=1, booking_status=3 WHERE booking_id={id} ");
        }
        #endregion

        public static DataTable getDays(string qu = "")
        {
            dataTable = new DataTable();
            dataTable = DB.getData(
                "SELECT ProgDays.day_id, ProgDays.day_name, ProgDays.day_description, " +
                "ProgDays.day_prog_id, ProgDays.day_notes, ProgDays.day_number, " +
                "ProgDays.day_added_by, Sum(DayActivity.activity_buy_price) AS tot_cost, " +
                "Sum(DayActivity.activity_sale_price) AS tot_sale " +
                "FROM ProgDays LEFT JOIN DayActivity ON ProgDays.day_id = DayActivity.activity_day_id " +qu+
                "GROUP BY ProgDays.day_id, ProgDays.day_name, ProgDays.day_description, ProgDays.day_prog_id, " +
                "ProgDays.day_notes, ProgDays.day_number, ProgDays.day_added_by ");
            return dataTable;
        }
        public static DataTable getProgramDays(string order = "")
        {
            dataTable = new DataTable();
            dataTable = DB.getData(
                "SELECT ProgDays.day_id, ProgDays.day_name, ProgDays.day_description, " +
                "ProgDays.day_prog_id, ProgDays.day_notes, ProgDays.day_number, " +
                "ProgDays.day_added_by, " +
                "Sum(DayActivity.activity_buy_price) AS SumOfactivity_buy_price, " +
                "Sum(DayActivity.activity_sale_price) AS SumOfactivity_sale_price, " +
                "Programes.prog_id, Programes.prog_name " +
                "FROM Programes RIGHT JOIN (ProgDays LEFT JOIN DayActivity " +
                "ON ProgDays.day_id = DayActivity.activity_day_id) " +
                "ON Programes.prog_id = ProgDays.day_prog_id " 
                +order+
                "GROUP BY ProgDays.day_id, ProgDays.day_name, ProgDays.day_description, " +
                "ProgDays.day_prog_id, ProgDays.day_notes, ProgDays.day_number, " +
                "ProgDays.day_added_by, Programes.prog_id, Programes.prog_name "
                                   +
                "ORDER BY day_number ASC");
            return dataTable;
        }

        #region Activity Queries
        public static void insertActivity(
            string name, string desc, DateTime startTime, 
            DateTime endTime, int createdBy, string notes, 
            int dayId, double cost, double salePrice, string imgDir, string imgName
        )
        {
            string qu = "INSERT INTO DayActivity(activity_name, activity_description, " +
                        "activity_start_time, " +
                        "activity_end_time, activity_created_by, activity_notes, activity_day_id, " +
                        "activity_buy_price, activity_sale_price, activity_img) ";
           


            qu += $" VALUES('{name}', '{desc}', {startTime.ToOADate()}, {endTime.ToOADate()}, " +
                  $"{createdBy}, '{notes}', {dayId}, {cost}, {salePrice}, '{imgsPath+"\\"+imgName}' )";
            DB.Insert(qu);

            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + imgName))
                {
                    File.Copy(imgDir + "\\" + imgName,
                        imgsPath + "\\" + imgName,
                        true);
                }
            }catch{}
        }
        public static void updateActivity(
            string name, string desc, DateTime startTime, 
            DateTime endTime, int createdBy, string notes, 
            int dayId, double cost, double salePrice, string imgDir, string imgName, int id
        )
        {
            string qu = $"UPDATE DayActivity SET activity_name='{name}', " +
                        $"activity_description='{desc}', " +
                        $"activity_start_time={startTime.ToOADate()}, " +
                        $"activity_end_time={endTime.ToOADate()}, " +
                        $"activity_created_by={createdBy}, " +
                        $"activity_notes='{notes}', " +
                        $"activity_day_id={dayId}," +
                        $"activity_img='{imgsPath+"\\"+imgName}', " +
                        $"activity_buy_price={cost}, " +
                        $"activity_sale_price={salePrice} ";

            qu += $" WHERE activity_id={id} ";
            DB.Update(qu);

            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + imgName))
                {
                    File.Copy(imgDir + "\\" + imgName,
                        imgsPath + "\\" + imgName,
                        true);
                }
            }catch{}
        }

        public static void deleteActivity(int id)
        {
            DB.Delete($"DELETE * FROM DayActivity WHERE activity_id={id}");
        }
        public static DataTable getActivity(string order = "")
        {
            dataTable = new DataTable();
            dataTable = DB.getData(" SELECT DayActivity.*, Users.user_id, Users.user_name " +
                                   "FROM  " +
                                   " Users RIGHT JOIN DayActivity " +
                                   "ON Users.user_id = DayActivity.activity_created_by " 
                                   + order+
                                   "ORDER BY activity_start_time ASC");
            return dataTable;
        }
        #endregion

        #region Client Queries
        public static DataTable getClients(string order = "", string gr="", string query = "")
        {
            if (query == "")
            {
                query = " SELECT Clients.*, Bookings.*, Files.*, Users.* " +
                        "FROM  Files RIGHT JOIN (Bookings RIGHT JOIN " +
                        "(Users RIGHT JOIN Clients ON Users.user_id=Clients.client_added_by) " +
                        "ON Bookings.booking_id = Clients.client_booking_id) " +
                        "ON Files.file_id = Bookings.booking_file_id " + order;
            }
            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void insertClient(string fname, string lname, string homePhon, 
            string mobile, string pass, int bookId, int addedby, string city, string country, 
            string zip, string fax, string notes, string email, string gen, string state, 
            string imgDir, string imgName)
        {
            DB.Insert( 
                "INSERT INTO  Clients(client_f_name, client_l_name, client_home_phone, client_mobile_phone, " +
                "client_pass_num, client_booking_id,  client_city, client_country, " +
                "client_zip_code, client_fax_num, client_notes, client_email, client_gender, client_state, " +
                "client_added_by, client_img)  " +
                $"VALUES('{fname}', '{lname}', '{homePhon}', " +
                $"'{mobile}', '{pass}', {bookId}, " +
                $" '{city}', '{country}', " +
                $"'{zip}', '{fax}', '{notes}', " +
                $"'{email}', '{gen}', '{state}', {MainWindow.userId}, " +
                $"'{imgsPath + "\\" + imgName}')"
                );

            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + imgName))
                {
                    File.Copy(imgDir + "\\" + imgName,
                        imgsPath + "\\" + imgName,
                        true);
                }
            }catch{}
        }

        public static void updateClient(int id, string fname, string lname, string homePhon, 
            string mobile, string pass, int bookId, int addedby, string city, string country, 
            string zip, string fax, string notes, string email, string gen, string state,
            string imgDir, string imgName)
        {
            DB.Update( 
                "UPDATE " +
                $"Clients SET client_f_name='{fname}', client_l_name='{lname}', " +
                $"client_home_phone='{homePhon}', client_mobile_phone='{mobile}', " +
                $"client_pass_num='{pass}', client_booking_id={bookId}, " +
                $"client_added_by={addedby}, client_city='{city}', client_country='{country}', " +
                $"client_zip_code='{zip}', client_fax_num='{fax}', client_notes='{notes}', " +
                $"client_email='{email}', client_gender='{gen}', client_state='{state}', " +
                $"client_img='{imgsPath + "\\" + imgName}' " +
                $"WHERE client_id={id}" 
            );

            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + imgName))
                {
                    File.Copy(imgDir + "\\" + imgName,
                        imgsPath + "\\" + imgName,
                        true);
                }
            }catch{}
        }

        public static void deleteClient(int id)
        {
            DB.Delete($"DELETE * FROM Clients WHERE client_id={id}");
        }

        #endregion

        #region Progs
        public static DataTable getProgs(string order = "", string gr = "", string query = "")
        {
            if (query == "")
            {
                query =" SELECT TrProgram.*, Bookings.booking_id, Bookings.booking_name, " +
                       "Bookings.booking_status, Programes.prog_id, Programes.prog_name, " +
                       "Users.user_id, Users.user_name, [tp_qty]*[tp_cost] AS tot_buy, " +
                       "[tp_qty]*[tp_sale] AS tot_sale " +
                       "FROM Users RIGHT JOIN (Programes RIGHT JOIN " +
                       "(Bookings RIGHT JOIN TrProgram " +
                       "ON Bookings.booking_id = TrProgram.tp_booking_id) " +
                       "ON Programes.prog_id = TrProgram.tp_prog_id) " +
                       "ON Users.user_id = TrProgram.tp_added_by  "+order;
            }
            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void insertProgs(int progId, int bookId, 
            int qty, double cost, double sale, string notes)
        {
            DB.Insert("INSERT INTO TrProgram(" +
                      "tp_added_by, tp_date, tp_prog_id, " +
                      " tp_booking_id, tp_qty, tp_cost, " +
                      "tp_sale, tp_notes) VALUES(" +
                      $"{MainWindow.userId}, " +
                      $"{DateTime.Now.ToOADate()}, " +
                      $"{progId}, " +
                      $"{bookId}, " +
                      $"{qty}, " +
                      $"{cost}, " +
                      $"{sale}, " +
                      $" '{notes}') " );
        }

        public static void updateProgs(int id, int progId, int bookId, 
            int qty, double cost, double sale, string notes)
        {
            DB.Update("UPDATE TrProgram SET " +
                      $"tp_prog_id={progId}, " +
                      $"tp_booking_id={bookId}, " +
                      $"tp_qty={qty}, " +
                      $"tp_cost={cost}, " +
                      $"tp_sale={sale}, " +
                      $"tp_notes='{notes}' " +
                      $"WHERE tp_id={id} ");
        }

        public static void deleteProgs(int id)
        {
            DB.Delete($"DELETE * FROM TrProgram WHERE tp_id={id}");
        }

        public static void updatePayProgs(int id, double paidVal, bool flag=true, int val=1)
        {
            DB.Update($"UPDATE TrProgram SET tp_paid={val}, " +
                      $"tp_paid_price={paidVal} WHERE tp_id={id}", flag);
        }

        #endregion

        #region Aviation Queries
        public static DataTable getAviations(string order = "", string gr="", string query="")
        {
            if (query == "")
            {
                query = " SELECT Aviation.*, Bookings.*, Files.*, Users.*, " +
                        "[av_buy_price]*[av_qty] AS tot_buy, " +
                        "[av_sale_price]*[av_qty] AS tot_sale, " +
                        " [av_paid_price]-[tot_buy] AS av_profit " +
                        "FROM Users INNER JOIN ( " +
                        "Files RIGHT JOIN (Bookings RIGHT JOIN Aviation " +
                        "ON Bookings.booking_id = Aviation.av_booking_id) " +
                        "ON Files.file_id = Bookings.booking_file_id) " +
                        "ON Users.user_id = Aviation.av_added_by "+ gr + order;
            }
            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void insertAviation(DateTime travelDate, DateTime arrivalDate, 
            string fromLocation, string toLocation, DateTime departure, DateTime arrival, 
            string fltNum,
            double cost, double salePrice, int qty, int bookId)
        {
            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_av"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_av"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_av_percent"])/100);
                }
            }

            DB.Insert("INSERT INTO Aviation(av_t_date, av_a_date, av_from_location, " +
                      "av_to_location, av_departure, av_arrival, av_flt_num, " +
                      "av_buy_price, av_sale_price, " +
                      "av_booking_id, " +
                      "av_added_by, av_qty) " +
                      $"VALUES({travelDate.ToOADate()}, {arrivalDate.ToOADate()}, " +
                      $"'{fromLocation}', '{toLocation}', {departure.ToOADate()}, " +
                      $"{arrival.ToOADate()}, '{fltNum}', {cost}, {salePrice}, " +
                      $"{bookId}, {MainWindow.userId}, " +
                      $"{qty})");
        }

        public static void updateAviation(int id, DateTime travelDate, DateTime arrivalDate, 
            string fromLocation, string toLocation, DateTime departure, DateTime arrival, string fltNum,
            double cost, double salePrice, int qty, int bookId)
        {
            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_av"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_av"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_av_percent"])/100);
                }
            }
            myQu = "";
            if (salePrice > 0)
            {
                myQu = $", av_sale_price={salePrice} ";
            }
            

            DB.Update($"UPDATE Aviation SET av_t_date={travelDate.ToOADate()}, " +
                      $"av_a_date={arrivalDate.ToOADate()}, av_from_location='{fromLocation}', " +
                      $"av_to_location='{toLocation}', av_departure={departure.ToOADate()}, " +
                      $"av_arrival={arrival.ToOADate()}, av_flt_num='{fltNum}', " +
                      $"av_buy_price={cost} "+myQu+$", av_booking_id={bookId}, av_qty={qty} " +
                      $"WHERE av_id={id}");
        }

        public static void updatePayAviation(int id, double paidVal, bool flag=true, int val=1)
        {
            DB.Update($"UPDATE Aviation SET av_paid={val}, " +
                      $"av_paid_price={paidVal} WHERE av_id={id}", flag);
        }
        public static void deleteAviation(int id)
        {
            DB.Delete($"DELETE * FROM Aviation WHERE av_id={id}");
        }
        #endregion

        #region RoomList Queries
        public static DataTable getRoomlist(string query = "", string order="")
        {
            dataTable = new DataTable();
                dataTable = DB.getData(
                " SELECT RoomList.room_id, RoomList.room_host_name, RoomList.room_t_date, " +
                "RoomList.room_pass_name, RoomList.room_booking_id, RoomList.SGL, RoomList.DBL, " +
                "RoomList.TPL, RoomList.sgl_buy_price, RoomList.dbl_buy_price, " +
                "RoomList.tpl_buy_price, " +
                "RoomList.room_nights, RoomList.sgl_sale_price, RoomList.dbl_sale_price, " +
                "RoomList.tpl_sale_price, RoomList.room_paid_price, RoomList.room_added_by, " +
                "RoomList.room_paid, " +
                "RoomList.sgl_names, RoomList.dbl_names, RoomList.tpl_names, " +
                "Bookings.booking_id, " +
                "Bookings.booking_name, Bookings.booking_status, Files.file_id, Files.file_name, " +
                " Users.user_id, Users.user_name, " +
                "[SGL]*[room_nights]*[sgl_buy_price] AS tot_sgl_buy, " +
                "[SGL]*[room_nights]*[sgl_sale_price] AS tot_sgl_sale, " +
                "[DBL]*[room_nights]*[dbl_buy_price] AS tot_dbl_buy, " +
                "[DBL]*[room_nights]*[dbl_sale_price] AS tot_dbl_sale, " +
                "[TPL]*[room_nights]*[tpl_buy_price] AS tot_tpl_buy, " +
                "[TPL]*[room_nights]*[tpl_sale_price] AS tot_tpl_sale, " +
                "[tot_sgl_buy]+[tot_dbl_buy]+[tot_tpl_buy] AS tot_buy, " +
                "[tot_sgl_sale]+[tot_dbl_sale]+[tot_tpl_sale] AS tot_sale, " +
                "[room_paid_price]-[tot_buy] AS room_profit " +


                "FROM Users INNER JOIN (Files RIGHT JOIN (Bookings " +
                "INNER JOIN RoomList ON Bookings.booking_id = RoomList.room_booking_id) " +
                "ON Files.file_id = Bookings.booking_file_id) " +
                " ON Users.user_id = RoomList.room_added_by " 
                +query+
                " GROUP BY RoomList.room_id, RoomList.room_host_name, RoomList.room_t_date, " +
                "RoomList.room_pass_name, RoomList.room_booking_id, RoomList.SGL, RoomList.DBL, " +
                "RoomList.TPL, RoomList.sgl_buy_price, RoomList.dbl_buy_price, RoomList.tpl_buy_price, " +
                "RoomList.room_nights, RoomList.sgl_sale_price, RoomList.dbl_sale_price, " +
                "RoomList.tpl_sale_price, RoomList.room_added_by, RoomList.room_paid, " +
                "RoomList.sgl_names, RoomList.dbl_names, RoomList.tpl_names," +
                "Bookings.booking_id, Bookings.booking_name, Bookings.booking_status, Files.file_id, Files.file_name, " +
                " [DBL]*[room_nights]*[dbl_sale_price], " +
                "[TPL]*[room_nights]*[tpl_buy_price], Users.user_id, Users.user_name, " +
                "RoomList.room_paid_price " +order
            );
            return dataTable;
        }

        public static void updatePayRoom(int id, double paidVal, bool flag=true, int val=1)
        {
            DB.Update($"UPDATE RoomList SET " +
                      $"room_paid={val}, room_paid_price={paidVal} WHERE room_id={id}", flag);
        }

        public static void insertRoomList(int bookId, string name, 
            int single, double singlePrice, double sglSalePrice,
            int doble, double doblePrice, double dblSalePrice,
            int triple, double triplePrice, double tplSalePrice,
            int nights, string sglNames, string dblNames, string tplNames)
        {
            pubTable = new DataTable();
            pubTable = DB.getData("SELECT * FROM DefaultPrices");
            if (sglSalePrice == 0)
            {
                if (Convert.ToDouble(pubTable.Rows[0]["price_sgl"]) > 0)
                {
                    sglSalePrice = singlePrice + Convert.ToDouble(pubTable.Rows[0]["price_sgl"]);
                }
                else
                {
                    sglSalePrice = singlePrice + (singlePrice * Convert.ToDouble(
                        pubTable.Rows[0]["price_sgl_percent"]) / 100);
                }
            }

            if (dblSalePrice == 0)
            {
                if (Convert.ToDouble(pubTable.Rows[0]["price_dbl"]) > 0)
                {
                    dblSalePrice = doblePrice + Convert.ToDouble(pubTable.Rows[0]["price_dbl"]);
                }
                else
                {
                    dblSalePrice = doblePrice + (doblePrice * Convert.ToDouble(
                        pubTable.Rows[0]["price_dbl_percent"]) / 100);
                }
            }

            if (tplSalePrice == 0)
            {
                if (Convert.ToDouble(pubTable.Rows[0]["price_tpl"]) > 0)
                {
                    tplSalePrice = triplePrice + Convert.ToDouble(pubTable.Rows[0]["price_tpl"]);
                }
                else
                {
                    tplSalePrice = triplePrice + (triplePrice * Convert.ToDouble(
                        pubTable.Rows[0]["price_tpl_percent"]) / 100);
                }
            }

            DB.Insert("INSERT INTO RoomList(room_booking_id, room_t_date, room_pass_name, " +
                      "SGL, sgl_buy_price, sgl_sale_price, " +
                      "DBL, dbl_buy_price, dbl_sale_price, " +
                      "TPL, tpl_buy_price, tpl_sale_price, " +
                      "room_nights, room_added_by, sgl_names, dbl_names, tpl_names) " +
                      $"VALUES({bookId}, {DateTime.Now.ToOADate()}, '{name}', " +
                      $"{single}, {singlePrice}, {sglSalePrice}, " +
                      $"{doble}, {doblePrice}, {dblSalePrice}, " +
                      $"{triple}, {triplePrice}, {tplSalePrice}, " +
                      $"{nights}, {MainWindow.userId}, '{sglNames}', '{dblNames}', '{tplNames}')");
        }

        public static void updateRoomList(int id, int bookId, string name,
            int single, double singlePrice, double sglSalePrice,
            int doble, double doblePrice, double dblSalePrice,
            int triple, double triplePrice, double tplSalePrice,
            int nights, string sglNames, string dblNames, string tplNames)
        {
            pubTable = new DataTable();
            pubTable = DB.getData("SELECT * FROM DefaultPrices");
            if (sglSalePrice == 0)
            {
                
                if (Convert.ToDouble(pubTable.Rows[0]["price_sgl"]) > 0)
                {
                    sglSalePrice = singlePrice + Convert.ToDouble(pubTable.Rows[0]["price_sgl"]);
                }
                else
                {
                    sglSalePrice = singlePrice + (singlePrice * Convert.ToDouble(
                        pubTable.Rows[0]["price_sgl_percent"]) / 100);
                }
            }

            if (dblSalePrice == 0)
            {
                if (Convert.ToDouble(pubTable.Rows[0]["price_dbl"]) > 0)
                {
                    dblSalePrice = doblePrice + Convert.ToDouble(pubTable.Rows[0]["price_dbl"]);
                }
                else
                {
                    dblSalePrice = doblePrice + (doblePrice * Convert.ToDouble(
                        pubTable.Rows[0]["price_dbl_percent"]) / 100);
                }
            }

            if (tplSalePrice == 0)
            {
                if (Convert.ToDouble(pubTable.Rows[0]["price_tpl"]) > 0)
                {
                    tplSalePrice = triplePrice + Convert.ToDouble(pubTable.Rows[0]["price_tpl"]);
                }
                else
                {
                    tplSalePrice = triplePrice + (triplePrice * Convert.ToDouble(
                        pubTable.Rows[0]["price_tpl_percent"]) / 100);
                }
            }
            myQu = "";
            if (sglSalePrice > 0)
            {
                myQu += $", sgl_sale_price={sglSalePrice} ";
            }

            if (dblSalePrice > 0)
            {
                myQu += $", dbl_sale_price={dblSalePrice} ";
            }

            if (tplSalePrice > 0)
            {
                myQu += $", tpl_sale_price={tplSalePrice} ";
            }

            DB.Update("UPDATE RoomList SET " +
                      $"room_booking_id={bookId}, room_t_date={DateTime.Now.ToOADate()}, " +
                      $"room_pass_name='{name}', " +
                      $"SGL={single}, sgl_buy_price={singlePrice}, " +
                      $"DBL={doble}, dbl_buy_price={doblePrice}, " +
                      $"TPL={triple}, tpl_buy_price={triplePrice}, room_nights={nights}, " +
                      $"sgl_names='{sglNames}', dbl_names='{dblNames}', tpl_names='{tplNames}' " 
                      +myQu+
                      $" WHERE room_id={id}");
        } 

        public static void deleteRoomList(int id)
        {
            DB.Delete($"DELETE * FROM RoomList WHERE room_id={id}");
        }
        #endregion

        #region Services Queries
        public static DataTable getServices(string order = "", string gr="", string query="")
        {
            if (query == "")
            {
                query = " SELECT Service.*, Bookings.*, Files.*, Users.*, " +
                        "[service_qty]*[service_buy_price] AS tot_buy, " +
                        "[service_qty]*[service_sale_price] AS tot_sale," +
                        "[service_paid_price]-[tot_buy] AS service_profit " +
                        "FROM Users INNER JOIN (Files RIGHT JOIN (Bookings " +
                        "INNER JOIN Service ON Bookings.booking_id = Service.service_booking_id) " +
                        "ON Files.file_id = Bookings.booking_file_id) " +
                        " ON Users.user_id = Service.service_added_by  " +
                        order;
            }
            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void updatePayService(int id, double paidVal, bool flag=true, int val=1)
        {
            DB.Update($"UPDATE Service SET " +
                      $"service_paid={val}, " +
                      $"service_paid_price={paidVal} WHERE service_id={id}", flag);
        }

        public static void insertService(int bookId, DateTime tdate, DateTime sdate, 
            string fromLocation, string toLocation, DateTime departure, DateTime arrival, 
            string stype, double cost, double salePrice, int qty)
        {
            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_service"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_service"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_service_percent"]) / 100);
                }
            }

            DB.Insert("INSERT INTO Service(service_booking_id, service_t_date, " +
                      "service_s_date, service_from_location, service_to_location, " +
                      "service_departure, service_arrival, service_type, " +
                      "service_buy_price, service_sale_price, service_added_by, service_qty) " +
                      $"VALUES({bookId}, {tdate.ToOADate()}, {sdate.ToOADate()}, " +
                      $"'{fromLocation}', '{toLocation}', {departure.ToOADate()}, {arrival.ToOADate()}, " +
                      $"'{stype}', {cost}, {salePrice}, {MainWindow.userId}, {qty})");
        }

        public static void updateService(int id, int bookId, DateTime tdate, DateTime sdate, 
            string fromLocation, string toLocation, DateTime departure, DateTime arrival, 
            string stype, double cost, double salePrice, int qty)
        {
            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_service"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_service"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_service_percent"]) / 100);
                }
            }
            myQu = "";
            if (salePrice > 0)
            {
                myQu = $", service_sale_price={salePrice} ";
            }

            DB.Update("UPDATE Service SET " +
                      $"service_booking_id={bookId}, service_t_date={tdate.ToOADate()}, " +
                      $"service_s_date={sdate.ToOADate()}, service_from_location='{fromLocation}', " +
                      $"service_to_location='{toLocation}', " +
                      $"service_departure={departure.ToOADate()}, " +
                      $"service_arrival={arrival.ToOADate()}, " +
                      $"service_type='{stype}', service_qty={qty}, " +
                      $"service_buy_price={cost} " +myQu+
                      $" WHERE service_id={id}");
        }

        public static void deleteService(int id)
        {
            DB.Delete($"DELETE * FROM Service WHERE service_id={id}");
        }
        #endregion

        #region Hotel Cruise Queries
        public static DataTable getHotelCruise(string order = "", string gr="", string query="")
        {

            if (query == "")
            {
                query = "SELECT HotelCrusis.*, Bookings.*, Files.*, Users.*, " +
                        "[hotel_night_buy_price]*[hotel_nights]*[hotel_qty] AS tot_buy, " +
                        "[hotel_night_sale_price]*[hotel_nights]*[hotel_qty] AS tot_sale, " +
                        "[hotel_paid_price]-[tot_buy] AS hotel_profit " +
                        "FROM Users INNER JOIN  (Files RIGHT JOIN (Bookings " +
                        "INNER JOIN HotelCrusis ON Bookings.booking_id = HotelCrusis.hotel_booking_id) " +
                        "ON Files.file_id = Bookings.booking_file_id) " +
                        " ON Users.user_id = HotelCrusis.hotel_added_by "+order+gr;
            }
            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void updatePayHotel(int id, double paidVal, bool flag = true, double val=1)
        {
            DB.Update($"UPDATE HotelCrusis SET " +
                      $"hotel_paid={val}, " +
                      $"hotel_paid_price={paidVal} WHERE hotel_id={id}", flag);
        }

        public static void insertHotelCruise(int bookId, int nights, string hostname, 
            DateTime fdate, DateTime todate, string basis, string status, 
            double cost, double salePrice, int hotelQty)
        {

            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_hotel"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_hotel"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_hotel_percent"]) / 100);
                }
            }

            DB.Insert("INSERT INTO HotelCrusis(hotel_booking_id, hotel_t_date, " +
                      "hotel_nights, hotel_host_name, " +
                      "hotel_f_date, hotel_to_date, hotel_basis, hotel_status, " +
                      "hotel_night_buy_price, hotel_night_sale_price," +
                      "hotel_added_by, hotel_qty) " +
                      $"VALUES({bookId}, {DateTime.Now.ToOADate()}, {nights}, " +
                      $"'{hostname}', " +
                      $"{fdate.ToOADate()}, {todate.ToOADate()}, '{basis}', " +
                      $"'{status}', {cost}, {salePrice}, {MainWindow.userId}, {hotelQty})");
        }

        public static void updateHotelCruise(int id, int bookId, int nights, string hostname, 
            DateTime fdate, DateTime todate, string basis, string status, 
            double cost, double salePrice, int hotelQty)
        {
            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_hotel"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_hotel"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_hotel_percent"]) / 100);
                }
            }
            myQu = "";
            if (salePrice > 0)
            {
                myQu = $", hotel_night_sale_price={salePrice} ";
            }

            DB.Update("UPDATE HotelCrusis SET " +
                      $"hotel_booking_id={bookId}, hotel_t_date={DateTime.Now.ToOADate()}, " +
                      $"hotel_nights={nights}, hotel_host_name='{hostname}', " +
                      $"hotel_f_date={fdate.ToOADate()}, " +
                      $"hotel_to_date={todate.ToOADate()}, " +
                      $"hotel_basis='{basis}', " +
                      $"hotel_status='{status}', " +
                      $"hotel_night_buy_price={cost}, hotel_qty={hotelQty} " 
                      +myQu+
                      $" WHERE hotel_id={id}");
        }

        public static void deleteHotelCruise(int id)
        {
            DB.Delete($"DELETE * FROM HotelCrusis WHERE hotel_id={id}");
        }
        #endregion

        #region Transport Queries
        public static DataTable getTransports(string order= "", string gr="", string query="")
        {
            if (query == "")
            {
                query = " SELECT Transport.*, Bookings.*, Files.*, Users.*, " +
                        "[transport_buy_price]*[transport_qty] AS tot_buy, " +
                        "[transport_sale_price]*[transport_qty] AS tot_sale," +
                        " [transport_paid_price]-[tot_buy] AS transport_profit " +
                        "FROM  Users INNER JOIN (Files RIGHT JOIN " +
                        "(Bookings INNER JOIN Transport " +
                        "ON Bookings.booking_id = Transport.transport_booking_id) " +
                        "ON Files.file_id = Bookings.booking_file_id) " +
                        " ON Users.user_id = Transport.transport_added_by "+order;
            }
           
            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void updatePayTransport(int id,double paidVal, bool flag = true, int val=1)
        {
            DB.Update($"UPDATE Transport SET " +
                      $"transport_paid={val}, " +
                      $"transport_paid_price={paidVal} WHERE transport_id={id}", flag);
        }

        public static void insertTransport(int bookId, DateTime tdate, DateTime rdate, 
            string fromLocation, 
            string toLocation, DateTime time, string busNum, string status, 
            double cost, double salePrice, int qty)
        {
            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_transport"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_transport"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_transport_percent"]) / 100);
                }
            }

            DB.Insert("INSERT INTO Transport(transport_booking_id, transport_t_date, " +
                      "transport_r_date, transport_from_location, transport_to_location, " +
                      "transport_time, transport_bus_num, " +
                      "transport_status, transport_buy_price, transport_sale_price, " +
                      "transport_added_by, transport_qty) " +
                      $" VALUES({bookId}, {tdate.ToOADate()}, {rdate.ToOADate()}, " +
                      $"'{fromLocation}', " +
                      $"'{toLocation}', {time.ToOADate()}, '{busNum}', '{status}', " +
                      $"{cost}, {salePrice}, {MainWindow.userId}, {qty})");
        }
        public static void updateTransport(int id, int bookId, DateTime tdate, DateTime rdate, string fromLocation, 
            string toLocation, DateTime time, 
            string busNum, string status, 
            double cost, double salePrice, int qty)
        {
            if (salePrice == 0)
            {
                pubTable = new DataTable();
                pubTable = DB.getData("SELECT * " +
                                      "FROM DefaultPrices");
                if (Convert.ToDouble(pubTable.Rows[0]["price_transport"]) > 0)
                {
                    salePrice = cost + Convert.ToDouble(pubTable.Rows[0]["price_transport"]);
                }
                else
                {
                    salePrice = cost + (cost * Convert.ToDouble(
                        pubTable.Rows[0]["price_transport_percent"]) / 100);
                }
            }
            myQu = "";
            if (salePrice > 0)
            {
                myQu = $", transport_sale_price={salePrice} ";
            }

            DB.Update("UPDATE Transport SET " +
                      $"transport_booking_id={bookId}, transport_t_date={tdate.ToOADate()}, " +
                      $"transport_r_date={rdate.ToOADate()}, transport_from_location='{fromLocation}', " +
                      $"transport_to_location='{toLocation}', " +
                      $"transport_time={time.ToOADate()}, transport_bus_num='{busNum}', " +
                      $"transport_status='{status}', transport_qty={qty}," +
                      $" transport_buy_price={cost} " 
                      +myQu+
                      $" WHERE transport_id={id} ");
        }

        public static void deleteTransport(int id)
        {
            DB.Delete($"DELETE * FROM Transport WHERE transport_id={id}");
        }
        #endregion
        
        #region program queries

        public static void updatePayProgBooking(int id,double paidVal, bool flag = true)
        {
            DB.Update($"UPDATE TrProgram SET tp_paid=1, " +
                      $"tp_paid_price={paidVal} WHERE tp_id={id}");
        }
        public static DataTable getPrograms(string qu = "", string order= "")
        {
            if (qu == "") qu = " WHERE prog_deleted=0 ";
            else qu += " AND prog_deleted=0 ";
            dataTable = new DataTable();
            dataTable = DB.getData(
                " SELECT Programes.prog_id, Programes.prog_name, " +
                "Sum(DayActivity.activity_buy_price) AS total_buy, " +
                "Sum(DayActivity.activity_sale_price) AS total_sale, " +
                "Programes.prog_name, Programes.prog_type, Programes.prog_notes, " +
                "Programes.prog_added_by, Programes.prog_deleted, Programes.prog_created_at " +
                "FROM Programes LEFT JOIN DayActivity " +
                "ON Programes.prog_id = DayActivity.activity_day_id " 
                +qu+
                "GROUP BY Programes.prog_id, Programes.prog_name, Programes.prog_name, " +
                "Programes.prog_type, Programes.prog_notes, Programes.prog_added_by, " +
                "Programes.prog_deleted, Programes.prog_created_at  " +order);
            return dataTable;
        }

        public static void insertProgrem(string name, string type,  string notes)
        {
            DB.Insert("INSERT INTO Programes(prog_name, prog_type,  " +
                      "prog_notes, prog_added_by, prog_created_at) " +
                      $"VALUES('{name}', '{type}', '{notes}', {MainWindow.userId}, " +
                      $"{DateTime.Now.ToOADate()})");
        }

        public static void updateProgrames(int id, string name, string type,  string notes)
        {
            DB.Update($"UPDATE Programes SET prog_name='{name}', prog_type='{type}', " +
                      $"prog_notes='{notes}' WHERE prog_id={id}");
        }

        public static void deleteProgram(int id)
        {
            DB.Update($"UPDATE Programes SET prog_deleted=1 WHERE prog_id={id}");
        }

        #endregion

        public static DataTable getCompany()
        {
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT Company.*, Contacts.* " +
                "FROM Company LEFT JOIN Contacts " +
                "ON Company.co_id = Contacts.contact_company");
            return dataTable;
        }


        #region Agency Queries
        public static DataTable getAggency(string qu="")
        {
            if (qu == "")
                qu = " WHERE agency_deleted=0 ";
            else
            {
                qu += " AND agency_deleted=0 ";
            }
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT * FROM Aggency  "+qu);
            return dataTable;
        }

        public static void insertAggency(string name, string address, string mail, string phone, string mobile)
        {
            DB.Insert("INSERT INTO Aggency(agency_name, agency_address, agency_mail, agency_phone," +
                      "agency_mobile, agency_added_by) " +
                      $"VALUES('{name}', '{address}', '{mail}', '{phone}', '{mobile}', " +
                      $"{MainWindow.userId})");
        }
        public static void updateAggency(int id, string name, string address, string mail, string phone, string mobile)
        {
            DB.Update("UPDATE Aggency SET " +
                      $"agency_name='{name}', agency_address='{address}', " +
                      $"agency_mail='{mail}', agency_phone='{phone}'," +
                      "agency_mobile='{mobile}' " +
                      $" WHERE agency_id={id}");
        }

        public static void deleteAggency(int id)
        {
            DB.Update($"UPDATE Aggency SET agency_deleted=1 WHERE agency_id={id}");
        }
        #endregion
        

        public static DataTable getEmps(string qu="")
        {
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT Employee.*, Contacts.*, Company.*, " +
                "Aggency.*, EmpVac.* FROM Aggency RIGHT JOIN (Company RIGHT JOIN " +
                "((Employee LEFT JOIN EmpVac ON Employee.emp_id = EmpVac.vac_emp_id) " +
                "LEFT JOIN Contacts ON Employee.emp_id = Contacts.contact_emp) " +
                "ON Company.co_id = Contacts.contact_company) " +
                "ON Aggency.agency_id = Contacts.contact_agency " +qu);
            return dataTable;
        }

        #region Users Queries

        public static DataTable getPermissions(string qu)
        {
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT * FROM FPermation "+qu);
            return dataTable;
        }
        public static DataTable getUsers(string qu="", bool all = false)
        {
            if (all)
            {

            }else if (qu == "")
            {
                qu = " WHERE user_deleted=0 ";
            }else
            {
                qu += " AND user_deleted=0 ";
            }

            

            qu += " ORDER BY Users.user_name ";
            dataTable = new DataTable();
            dataTable = DB.getData("SELECT Users.*, FPermation.* FROM Users " +
                                   "LEFT JOIN FPermation " +
                                   "ON Users.user_id = FPermation.per_user_id "+qu);
            return dataTable;
        }

        public static void insertUser(string name, string password, string type, 
            bool mg, bool booking, bool av, bool trans, bool service, bool hotel, bool roomlist)
        {
            DB.Insert("INSERT INTO Users(user_name, user_password, user_type) " +
                      $"VALUES('{name}', '{password}', '{type}') ", false);

            int id = Convert.ToInt32(CommonMethods.getUsers($" WHERE user_name='{name}' ")
                .Rows[0]["user_id"]);

            DB.Insert("INSERT INTO FPermation(per_user_id, t_master, per_f_bookings, per_f_aviation, " +
                      "per_f_transport, per_f_service, per_f_hotel_cruise, per_f_roomlist) " +
                      $"VALUES({id}, {mg}, {booking}, {av}, {trans}, {service}, {hotel}, {roomlist})");
        }
        public static void updateUsers(int id, string name, string password, string type, 
            bool mg, bool booking, bool av, bool trans, bool service, bool hotel, bool roomlist)
        {
            DB.Update($"UPDATE Users SET user_name='{name}', " +
                      $"user_password='{password}', " +
                      $"user_type='{type}' WHERE user_id={id}", false);

            DB.Insert("UPDATE FPermation SET " +
                      $"t_master={mg}, " +
                      $"per_f_bookings={booking}, per_f_aviation={av}, " +
                      $"per_f_transport={trans}, per_f_service={service}, " +
                      $"per_f_hotel_cruise={hotel}, per_f_roomlist={roomlist} " +
                      $"WHERE per_user_id={id}");
        }

        public static void deleteUser(int id)
        {
            DB.Update($" UPDATE Users SET user_deleted=1 WHERE user_id={id} ");
        }
        #endregion
        
        #region tasksQueries
        public static DataTable getTasks(string query = "", string gr="")
        {
            dataTable = new DataTable();
            gr += " ORDER BY task_id DESC ";
            dataTable = DB.getData(" SELECT Tasks.*, Contacts.*, Bookings.*, Files.* " +
                                   "FROM Files RIGHT JOIN (Bookings INNER JOIN " +
                                   "(Contacts RIGHT JOIN Tasks ON Contacts.contact_id = Tasks.task_assigned_to) " +
                                   "ON Bookings.booking_id = Tasks.task_booking_id) " +
                                   "ON Files.file_id = Bookings.booking_file_id " +
                query + gr
                );
            
            return dataTable;
        }
        public static void insertTask(string title, int priority, int status, int complete, 
            int assignTo,string desc, DateTime sdate, DateTime dueDate, DateTime completeDate, 
            int bookId, int addedBy, 
            bool av, bool trans, bool service, bool hotel, bool roomlist, bool prog)
        {
           

            DB.Insert("INSERT INTO Tasks(task_title, task_priority, task_status, " +
                      "task_complete, task_assigned_to, task_description, task_start_date, " +
                      "task_due_date, task_complete_date, task_booking_id, task_av, task_trans, " +
                      "task_service, task_hotel, task_roomlist, task_prog, task_added_by) " +
                      $"VALUES('{title}', {priority}, {status}, {complete}, {assignTo}, '{desc}', " +
                      $"{sdate.ToOADate()}, {dueDate.ToOADate()}, {completeDate.ToOADate()}, " +
                      $"{bookId}, {av}, {trans}, {service}, {hotel}, {roomlist}, " +
                      $"{prog}, " +
                      $"{MainWindow.userId})");
        }
        public static void updateTasks(int id, string title, int priority, int status, int complete, 
            int assignTo,string desc, DateTime sdate, DateTime dueDate, DateTime completeDate, int bookId, int addedBy, 
            bool av, bool trans, bool service, bool hotel, bool roomlist, bool prog)
        {
            

            DB.Update("UPDATE Tasks SET " +
                      $"task_title='{title}', task_priority={priority}, task_status={status}, " +
                      $"task_complete={complete}, task_assigned_to={assignTo}, " +
                      $"task_description='{desc}', task_start_date={sdate.ToOADate()}, " +
                      $"task_due_date={dueDate.ToOADate()}, task_complete_date={completeDate.ToOADate()}, " +
                      $"task_booking_id={bookId}, task_added_by={addedBy}, " +
                      $"task_av={av}, task_trans={trans}, " +
                      $"task_service={service}, task_hotel={hotel}, task_roomlist={roomlist}, " +
                      $"task_prog={prog} WHERE task_id={id} ");
        }
        public static void deleteTask(int id)
        {
            DB.Delete($"DELETE * FROM Tasks WHERE task_id={id}");
        }
        #endregion
        
        #region modern_tasks_queries

        // aviation tasks
        public static void insertAvTask(int bookId, DateTime t_date, string fromLocation, 
            string toLocation, int qty)
        {
            DB.Insert($"INSERT INTO Aviation(av_booking_id, av_t_date, av_from_location, " +
                      $"av_to_location,  av_is_task, " +
                      $"av_task_status, av_added_by, av_qty, av_task_status)" +
                      $" VALUES({bookId}, {t_date.ToOADate()}, '{fromLocation}', '{toLocation}', " +
                      $"1, 0, {MainWindow.userId}, {qty}, 'created')");
        }

        public static void updateAvTask(int id, int bookId, DateTime t_date, string fromLocation, 
            string toLocation, int qty)
        {
            DB.Insert($"UPDATE Aviation SET av_booking_id={bookId}, " +
                      $"av_t_date={t_date.ToOADate()}, av_from_location='{fromLocation}', " +
                      $"av_to_location='{toLocation}', " +
                      $"av_added_by={MainWindow.userId}, av_qty={qty} WHERE av_id={id}");
        }
        
        public static void deleteAvTask(int avId, string taskStatus)
        {
            if (taskStatus == "created")
            {
                deleteAviation(avId);
            }
            else
            {
                DB.Update($"UPDATE Aviation SET av_task_status='created' " +
                          $"WHERE av_id={avId}");
            }
        }
        
        // service tasks
        public static void insertServiceTask(DateTime t_date, string fromLocation, 
            string toLocation)
        {
            DB.Insert($"INSERT INTO Service(service_t_date, service_from_location, service_to_location)" +
                      $" VALUES({t_date}, '{fromLocation}', '{toLocation}')");
        }

        // transport tasks 
        public static void insertTransportTask(int bookId, DateTime t_date, string fromLocation, 
            string toLocation, int qty)
        {
            DB.Insert($"INSERT INTO Transport(transport_book_id, transport_t_date, " +
                      $"transport_from_location, transport_to_location, transport_qty, transport_task_status)" +
                      $" VALUES({bookId}, {t_date.ToOADate()}, '{fromLocation}', '{toLocation}', {qty}," +
                      $"'created')");
        }
        public static void deleteTransportTask(int avId, string taskStatus)
        {
            if (taskStatus == "created")
            {
                deleteAviation(avId);
            }
            else
            {
                DB.Update($"UPDATE Transport SET transport_task_status='created' WHERE transport_id={avId}");
            }
        }

        public static void updateTransportTask(int id, int bookId, DateTime t_date, string fromLocation, 
            string toLocation, int qty)
        {
            DB.Insert($"UPDATE Aviation SET av_booking_id={bookId}, " +
                      $"transport_t_date={t_date.ToOADate()}, transport_from_location='{fromLocation}', " +
                      $"transport_to_location='{toLocation}', " +
                      $"transport_added_by={MainWindow.userId}, " +
                      $"transport_qty={qty} WHERE transport_id={id}");
        }

        public static void insertHotelTask(DateTime t_date, string fromLocation, 
            string toLocation)
        {
            DB.Insert($"INSERT INTO Transport(service_t_date, service_from_location, service_to_location)" +
                      $" VALUES({t_date}, '{fromLocation}', '{toLocation}')");
        }

        #endregion

        #region contacts
        public static DataTable getContacts(string qu="", string gr="", string query="")
        {
            if (qu == "")
                qu = " WHERE contact_deleted=0 ";
            else
                qu += " AND contact_deleted=0 ";
            if(gr == "")
                gr += " ORDER BY contact_f_name ";

            if (query == "")
                query = "SELECT * FROM Contacts " + qu + gr;
            dataTable = new DataTable();
            dataTable = DB.getData(query);
            return dataTable;
        }

        public static void insertContacts(string fname, string lname, string coName, string email, 
            string jobTitle, string bussPhone, string homePhone, string mobile, string fax, 
            string address, string city, string state, string zip, string country, string webpage, 
            string notes, string imgDir, string imgName)
        {
            DB.Insert("INSERT INTO Contacts(contact_f_name, contact_l_name, contact_company, " +
                      "contact_email, contact_job_title, contact_business_phone, contact_home_phone, " +
                      "contact_mobile_phone, contact_fax_num, contact_address, contact_city, " +
                      "contact_state, contact_zip_code, contact_country, contact_webpage, " +
                      "contact_notes, contact_img) " +
                      $"VALUES('{fname}', '{lname}', '{coName}', '{email}', '{jobTitle}', '{bussPhone}', " +
                      $"'{homePhone}', '{mobile}', '{fax}', '{address}', '{city}', " +
                      $"'{state}', '{zip}', '{country}', '{webpage}', '{notes}', " +
                      $"'{imgsPath+"\\"+imgName}')");


            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + imgName))
                {
                    File.Copy(imgDir + "\\" + imgName,
                        imgsPath + "\\" + imgName,
                        true);
                }
            }catch{}
        }

        public static void updateContacts(int id, string fname, string lname, string coName, string email, 
            string jobTitle, string bussPhone, string homePhone, string mobile, string fax, 
            string address, string city, string state, string zip, string country, string webpage, 
            string notes, string imgDir, string imgName)
        {
            DB.Update("UPDATE ContactS SET " +
                      $"contact_f_name='{fname}', contact_l_name='{lname}', " +
                      $"contact_company='{coName}', " +
                      $"contact_email='{email}', contact_job_title='{jobTitle}', " +
                      $"contact_business_phone='{bussPhone}', contact_home_phone='{homePhone}'," +
                      $" contact_mobile_phone='{mobile}', contact_fax_num='{fax}'," +
                      $" contact_address='{address}', contact_city='{city}'," +
                      $" contact_state='{state}', contact_zip_code='{zip}', " +
                      $"contact_country='{country}', contact_webpage='{webpage}', " +
                      $"contact_notes='{notes}', contact_img='{imgsPath+"\\"+imgName}' " +
                      $" WHERE contact_id={id}");

            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + imgName))
                {
                    File.Copy(imgDir + "\\" + imgName,
                        imgsPath + "\\" + imgName,
                        true);
                }
            }catch{}
        }

        public static void deleteContact(int id)
        {
            DB.Update($"UPDATE Contacts SET contact_deleted=1 WHERE contact_id={id}");
        }
        #endregion

        #region Files Queries
        public static DataTable getFiles(string qu = "", string gr="")
        {
            if (qu == "")
            {
                qu = " WHERE file_deleted=0 ";
            }
            else
            {
                qu += " AND file_deleted=0 ";
            }

            qu += gr;

            //qu += " ORDER BY file_name ASC ";
            dataTable = new DataTable();
            dataTable = DB.getData(" SELECT * FROM Files "+qu);
            return dataTable;
        }

        public static void insertFile(string file_name, string file_type, string agent_name, string notes,
            string co_name, string co_address, string mail, string mobile, string phone, string website, 
            string fileLogo, string logoPath)
        {
            string qu = "INSERT INTO Files(file_name, file_type, file_agent_name, file_co_name, " +
                        "file_co_address, file_co_mail, file_co_mobile, file_co_phone, file_co_website, " +
                        $"file_update_date, file_notes, file_logo, file_added_by ";

            qu += $" ) VALUES('{file_name}', '{file_type}', '{agent_name}', '{co_name}', '{co_address}', " +
                  $"'{mail}', '{mobile}', '{phone}', '{website}', {DateTime.Now.ToOADate()}, '{notes}'";
            
            qu += $", '{imgsPath+"\\"+fileLogo}', {MainWindow.userId}) ";

            DB.Insert(qu);
            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + fileLogo))
                {
                    File.Copy(logoPath + "\\" + fileLogo,
                        imgsPath + "\\" + fileLogo,
                        true);
                }
            }catch{}
        }

        public static void updateFile(int id,string file_name,string notes, string file_type, string agent_name, 
            string co_name, string co_address, string mail, string mobile, string phone, string website,
            string fileLogo, string logoPath
            )
        {
            string qu = "UPDATE Files SET " +
                      $"file_name='{file_name}',file_notes='{notes}', file_type='{file_type}', file_agent_name='{agent_name}', " +
                      $"file_co_name='{co_name}',  " +
                      $"file_co_address='{co_address}', file_co_mail='{mail}', file_co_mobile='{mobile}'," +
                      $" file_co_phone='{phone}', file_co_website='{website}', " +
                      $" file_logo='{imgsPath+"\\"+fileLogo}' ";
         
            qu += $" WHERE file_id={id}";
            DB.Update(qu);

            try
            {
                if (!Directory.Exists(imgsPath))
                    Directory.CreateDirectory(imgsPath);
                if (!File.Exists(imgsPath + "\\" + fileLogo))
                {
                    File.Copy(logoPath + "\\" + fileLogo,
                        imgsPath + "\\" + fileLogo,
                        true);
                }
            }catch{}
        }

        public static void deleteFile(int id)
        {
            DB.Update($"UPDATE Files SET file_deleted=1 WHERE file_id={id}");
        }
        #endregion
        
    }

}

