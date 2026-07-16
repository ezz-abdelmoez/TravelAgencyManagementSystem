using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Travel_Company.pages.booking_page;

namespace Travel_Company.classses
{
    internal class DBFilter
    {
        public static DataTable filterTable;
        public static string query = "", order="";

        public static DataTable filterSpending(
            int userId=-1,
			bool fdate=false, bool tdate=false,
            DateTime fromDate = new DateTime(),
            DateTime toDate = new DateTime(), int empId=-1, int isSpend=-1
            )
        {
            
            query = " WHERE ";
            bool check = false;

            if (userId > 0)
            {
                check = true;
                query += $" user_id={userId} ";
            }

            if (empId > 0)
            {
                if (check) { query += " AND "; } 
                query += $" tran_emp_id={empId} "; 
                check = true;
            }
            
            if (fdate && tdate)
            {
                if (check) { query += " AND "; } 
                query += $" tran_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} "; 
                check = true;
            }else if (fdate)
            {
                if (check) { query += " AND "; } 
                query += $" tran_date >= {fromDate.ToOADate()} "; 
                check = true;
            }else if (tdate)
            {
                if (check) { query += " AND "; } 
                query += $" tran_date <= {toDate.ToOADate()} "; 
                check = true;
            }

            if (isSpend == -1)
            {
                if (check) { query += " AND "; } 
                query += $" tran_emp_id<=0 AND tran_dir=-1 "; 
                check = true;
            }
            else if(isSpend == 0)
            {
                if (check) { query += " AND "; } 
                query += $" tran_emp_id>0 AND tran_dir=-1 "; 
                check = true;
            }else if (isSpend == 1)
            {
                if (check) { query += " AND "; } 
                query += $" tran_emp_id<=0 AND tran_dir=1 "; 
                check = true;
            }

            if (check) { query += " AND "; } 
            query += $" tran_service_id<=0 and (tran_service_type is null or tran_service_type='') "; 

            if (query == " WHERE ") query = "";


            filterTable = new DataTable();
            filterTable = CommonMethods.getSpendings(query);
            return filterTable;
        }

        public static DataTable filterTasks(int fileId=-1,  int bookId=-1, 
            int assignToId= -1, string title="", int bookStatus=-1,
            int taskPriority = -1, int taskStatus = -1, bool fdate=false, bool tDate=false,
            DateTime fromDate = new DateTime(), 
            DateTime toDate = new DateTime(),
            int selectedDate=0)
        { 
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" file_id={fileId} ";
            }
     
            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if (assignToId > -1) { if (check) { query += " AND "; } query += $" task_assigned_to={assignToId} "; check = true; }

            if (title != "") { if (check) { query += " AND "; } query += $" task_title LIKE '{title}' "; check = true; }

            if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
            {
                if (check) { query += " AND "; } 
                query += $" booking_status={bookStatus} "; check = true;
            }

            if (taskStatus > -1)
            {
                //string stat = "";
                //switch (taskStatus)
                //{
                //    case 0:
                //        stat = "Not Started";
                //        break;
                //    case 1:
                //        stat = "In Progress";
                //        break;
                //    case 2:
                //        stat = "Completed";
                //        break;
                //    case 3:
                //        stat = "Deferred";
                //        break;
                //    case 4:
                //        stat = "Waiting on someone else";
                //        break;
                //}
                if (check) { query += " AND "; } query += $" task_status={taskStatus} "; check = true;
            }
            if (taskPriority > -1)
            {
                //string prior = "";
                //switch (taskPriority)
                //{
                //    case 0:
                //        prior = "(1) High";
                //        break;
                //    case 1:
                //        prior = "(2) Normal";
                //        break;
                //    case 2:
                //        prior = "(3) Low";
                //        break;
                //}
                if (check) { query += " AND "; } query += $" task_priority={taskPriority} "; check = true;
            }

            if (fdate && tDate)
            {
                if (check) { query += " AND "; } 
                query += $" task_due_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} "; 
                check = true;
            }
            else if(fdate)
            {
                if (check) { query += " AND "; } 
                query += $" task_due_date >= {fromDate.ToOADate()} "; 
                check = true;
            }
            else if(tDate)
            {
                if (check) { query += " AND "; } 
                query += $" task_due_date <= {toDate.ToOADate()} "; 
                check = true;
            }
            else
            {
                DateTime date = DateTime.Now;
                switch (selectedDate)
                {
                    case 1:
                        if (check)
                        {
                            query += " AND ";
                        }
                        query += $" DAY(task_due_date)={date.Day} ";
                        check = true;
                        break;
                    case 2:
                        if (check)
                        {
                            query += " AND ";
                        }
                        query += $" MONTH(task_due_date) = {date.Month} ";
                        check = true;
                        break;
                    case 3:
                        if (check)
                        {
                            query += " AND ";
                        }
                        query += $" MONTH(task_due_date) = {date.AddMonths(1).Month} ";
                        check = true;
                        break;
                    case 4:
                        if (check)
                        {
                            query += " AND ";
                        }
                        query += $" MONTH(task_due_date) BETWEEN {date.Month} AND {date.AddMonths(6).Month} ";
                        check = true;
                        break;
                    case 5:
                        if (check)
                        {
                            query += " AND ";
                        }
                        query += $" YEAR(task_due_date) = {date.Year} ";
                        check = true;
                        break;
                }
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            filterTable = CommonMethods.getTasks(query);

            return filterTable;
            
        }

        public static DataTable filterFiles(int fileId=-1, bool fdate=false, bool tdate=false,
            DateTime fromDate = new DateTime(), 
            DateTime toDate = new DateTime(), bool asc=true)
        {
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" file_id={fileId} ";
            }

            if (fdate && tdate)
            {
                if (check) { query += " AND "; } 
                query += $" file_update_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} "; 
                check = true;
            }else if (fdate)
            {
                if (check) { query += " AND "; } 
                query += $" file_update_date >= {fromDate.ToOADate()} "; 
                check = true;
            }else if (tdate)
            {
                if (check) { query += " AND "; } 
                query += $" file_update_date <= {toDate.ToOADate()} "; 
                check = true;
            }

            order = "";

            if(asc)
                order += " ORDER BY file_id ASC ";
            else
            {
                order += " ORDER BY file_id DESC ";
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            filterTable = CommonMethods.getFiles(query, order);
            return filterTable;
        }

        public static DataTable filterProg(int bookId=-1, int progId=-1, bool fdate=false, bool tdate=false,
            DateTime fromDate = new DateTime(), 
            DateTime toDate = new DateTime(), bool asc=true)
        {
            query = " WHERE ";
            bool check = false;

            if (bookId > -1)
            {
                check = true;
                query += $" prog_booking_id={bookId} ";
            }

            if (progId > -1)
            {
                check = true;
                query += $" prog_id={progId} ";
            }

            if (fdate && tdate)
            {
                if (check) { query += " AND "; } 
                query += $" prog_created_at BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} "; 
                check = true;
            }else if (fdate)
            {
                if (check) { query += " AND "; } 
                query += $" prog_created_at >= {fromDate.ToOADate()} "; 
                check = true;
            }else if (tdate)
            {
                if (check) { query += " AND "; } 
                query += $" prog_created_at <= {toDate.ToOADate()} "; 
                check = true;
            }

            order = "";

            if(asc)
                order += " ORDER BY prog_id ASC ";
            else
            {
                order += " ORDER BY prog_id DESC ";
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            filterTable = CommonMethods.getPrograms(query, order);
            return filterTable;
        }

        public static DataTable filterBookings(
            int fileId=-1, 
            int bookId=-1, int bookStatus=-1,
			bool fdate=false, bool tdate=false,
            DateTime fromDate = new DateTime(),
            DateTime toDate = new DateTime(), 
            bool isAllAccount=false, bool asc=true
            )
        {
            
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }

            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
            {
                if (check) { query += " AND "; }
                query += $" booking_status={bookStatus} "; check = true;
            }

            if (fdate && tdate)
            {
                if (check) { query += " AND "; } 
                query += $" booking_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} "; 
                check = true;
            }else if (fdate)
            {
                if (check) { query += " AND "; } 
                query += $" booking_date >= {fromDate.ToOADate()} "; 
                check = true;
            }else if (tdate)
            {
                if (check) { query += " AND "; } 
                query += $" booking_date <= {toDate.ToOADate()} "; 
                check = true;
            }

            order = "";
            if (asc)
            {
                order += " ORDER BY booking_id ASC  ";
            }
            else
            {
                order += " ORDER BY booking_id DESC  ";
            }

            if (query == " WHERE ") query = "";


            filterTable = new DataTable();
            if (isAllAccount)
            {
                filterTable = AccountingQueries.getAllAccounts(query);
            }
            else
            {
                filterTable = CommonMethods.getBookings(query, order);
            }
            return filterTable;
        }

        public static DataTable filterProgrames(
            int fileId=-1, int progId=-1, 
            int bookId=-1, int bookStatus=-1,
            bool isAccount=false
        )
        {
            
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }
            if (progId > -1) { if (check) { query += " AND "; } query += $" booking_prog_id={progId} "; check = true; }

            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
            {
                if (check) { query += " AND "; }
                query += $" booking_status={bookStatus} "; check = true;
            }

            //if (isAccount)
            //{
            //    if (check) { query += " AND "; }
            //    query += $" booking_program_paid=0 "; check = true;
            //}

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            if (isAccount)
            {
                filterTable = AccountingQueries.getProgramesAccounts(query);
            }
            else
            {
                filterTable = CommonMethods.getBookings(query);
            }

            return filterTable;
        }

        public static DataTable filterContact(
             string name="", string city="", string state="",
            string country="", string phone="" , int emp=-1, string email="",int company=-1,
            string jobTitle="", 
            string fax="", string zip="", string address="",
			string webpage="", string notes=""
        )
        {
            query = " WHERE ";
            bool check = false;

            if (name != "")
            {
                check = true;
                query += $" contact_f_name LIKE '{name}%' OR contact_l_name LIKE '{name}%' " +
                         $" OR (contact_f_name + ' ' + contact_l_name LIKE '{name}%') ";
            }

            if (phone != "")
            {
                if (check) { query += " AND "; } 
                query += $" contact_business_phone LIKE '{phone}%' OR " +
                         $" contact_home_phone LIKE '{phone}%' OR contact_mobile_phone LIKE '{phone}%' "; 
                check = true;
            }

            if (city != "")
            {
                if (check) { query += " AND "; } 
                query += $" contact_city LIKE '{city}%' "; 
                check = true;
            }

            if (state != "")
            {
                if (check) { query += " AND "; } 
                query += $" contact_state LIKE '{state}%' "; 
                check = true;
            }
			
            if (country != "")
            {
                if (check) { query += " AND "; } 
                query += $" contact_country LIKE '{country}%' "; 
                check = true;
            }

            if (emp != -1)
            {
                if (check) { query += " AND "; } 
                query += $" contact_emp = {emp} "; 
                check = true;
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            filterTable = CommonMethods.getContacts(query);
            return filterTable;
        }


        public static DataTable filterProgs(
            int fileId=-1, 
            int bookId=-1, int progId=-1, 
			bool fdate=false, bool tdate=false, DateTime fromDate=new DateTime(), 
            DateTime toDate= new DateTime(), int bookStatus=-1, int isPaid=-1,
            bool asc=true, bool isAccounting=false
            )
        {
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }

            if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" booking_status={bookStatus} ";
                check = true;
            }

            // if(!isAccounting)
            // {
            //     if (bookId > -1)
            //     {
            //         if (check)
            //         {
            //             query += " AND ";
            //         }
            //
            //         query += $" booking_id={bookId} ";
            //         check = true;
            //     }
            //
            //     if (progId > -1)
            //     {
            //         if (check)
            //         {
            //             query += " AND ";
            //         }
            //
            //         query += $" prog_id={progId} ";
            //         check = true;
            //     }
            //
            //     if (fdate && tdate)
            //     {
            //         if (check)
            //         {
            //             query += " AND ";
            //         }
            //
            //         query += $" tp_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
            //         check = true;
            //     }
            //     else if (fdate)
            //     {
            //         if (check)
            //         {
            //             query += " AND ";
            //         }
            //
            //         query += $" tp_date >= {fromDate.ToOADate()} ";
            //         check = true;
            //     }
            //     else if (tdate)
            //     {
            //         if (check)
            //         {
            //             query += " AND ";
            //         }
            //
            //         query += $" tp_date <= {toDate.ToOADate()} ";
            //         check = true;
            //     }
            // }

            if (bookId > -1)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" booking_id={bookId} ";
                check = true;
            }

            if (progId > -1)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" prog_id={progId} ";
                check = true;
            }

            if (fdate && tdate)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" tp_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                check = true;
            }
            else if (fdate)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" tp_date >= {fromDate.ToOADate()} ";
                check = true;
            }
            else if (tdate)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" tp_date <= {toDate.ToOADate()} ";
                check = true;
            }

            order = "";
            if(!isAccounting)
            {
                
                if (asc)
                    order += " ORDER BY tp_id ASC";
                else
                {
                    order += " ORDER BY tp_id DESC";
                }
            }
            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            query += order;
            if(!isAccounting)
            {
                filterTable = CommonMethods.getProgs(query);
            }
            else
            {
                filterTable = AccountingQueries.getProgsAccounts(query);
            }

            return filterTable;
        }


        public static DataTable filterAviation(
            int fileId=-1, 
            int bookId=-1, string fromLocation="", string toLocation="", 
			bool fdate=false, bool tdate=false, DateTime fromDate=new DateTime(), 
            DateTime toDate= new DateTime(), int bookStatus=0, int isPaid=0,
            bool asc=true,
            bool isAccounting=false, bool isAll=false
            )
        {
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }


            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if(!isAll)
            {
                if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_status={bookStatus} ";
                    check = true;
                }

                if (isPaid == 0 || isPaid == 1)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" av_paid={isPaid} ";
                    check = true;
                }
            }

            if (isAccounting)
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }
            else
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" av_t_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" av_t_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" av_t_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }

            if (fromLocation != "")
            {
                if (check) { query += " AND "; } 
                query += $" av_from_location LIKE '{fromLocation}%' "; 
                check = true;
            }
            if (toLocation != "")
            {
                if (check) { query += " AND "; } 
                query += $" av_to_location LIKE '{toLocation}%' "; 
                check = true;
            }

            order = "";
            if (asc)
                order += " ORDER BY av_id ASC";
            else
            {
                order += " ORDER BY av_id DESC";
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            if(!isAccounting)
            {
                query += order;
                filterTable = CommonMethods.getAviations(query);
            }
            else
            {
                filterTable = AccountingQueries.getAviationAccounts(query);
            }
            return filterTable;
        }

        public static DataTable filterTransport(
            int fileId=-1,
            int bookId=-1, string fromLocation="", string toLocation="", 
			bool fdate=false, bool tdate=false, DateTime fromDate=new DateTime(), 
            DateTime toDate= new DateTime(), string busNum="", int bookStatus=0,
            int isPaid=0, bool asc=true,
            bool isAccounting=false, bool isAll=false
            )
        {
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }
        
            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }
            
            if(!isAll)
            {
                if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_status={bookStatus} ";
                    check = true;
                }

                if (isPaid == 0 || isPaid == 1)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" transport_paid={isPaid} ";
                    check = true;
                }
            }

            if (isAccounting)
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }
            else
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" transport_t_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" transport_t_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" transport_t_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }

            if (fromLocation != "")
            {
                if (check) { query += " AND "; } 
                query += $" transport_from_location LIKE'{fromLocation}%' "; 
                check = true;
            }
            if (toLocation != "")
            {
                if (check) { query += " AND "; } 
                query += $" transport_to_location LIKE '{toLocation}%' "; 
                check = true;
            }

            if (busNum != "")
            {
                if (check) { query += " AND "; } 
                query += $" transport_bus_num LIKE '{busNum}%' "; 
                check = true;
            }

            order = "";
            if (asc)
                order += " ORDER BY transport_id ASC";
            else
            {
                order += " ORDER BY transport_id DESC";
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            if (isAccounting)
            {
                filterTable = AccountingQueries.getTransportAccounts(query);
            }else
            {
                query += order;
                filterTable = CommonMethods.getTransports(query);
            }
            return filterTable;
        }

        public static DataTable filterService(
            int fileId=-1,
            int bookId=-1, string fromLocation="", string toLocation="", 
			bool fdate=false, bool tdate=false, DateTime fromDate=new DateTime(), 
            DateTime toDate= new DateTime(), int bookStatus=0,
            int isPaid=0, bool asc=true,
            bool isAccountting=false, bool isAll=false
            )
        {
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }
        
            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if (!isAll)
            {
                if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_status={bookStatus} ";
                    check = true;
                }

                if (isPaid == 0 || isPaid == 1)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" service_paid={isPaid} ";
                    check = true;
                }
            }

            if (isAccountting)
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }
            else
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" service_s_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" service_s_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" service_s_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }

            if (fromLocation != "")
            {
                if (check) { query += " AND "; } 
                query += $" service_from_location LIKE'{fromLocation}%' "; 
                check = true;
            }
            if (toLocation != "")
            {
                if (check) { query += " AND "; } 
                query += $" service_to_location LIKE '{toLocation}%' "; 
                check = true;   
            }

            order = "";
            if (asc)
                order += " ORDER BY service_id ASC ";
            else
            {
                order += " ORDER BY service_id DESC ";
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            if (isAccountting)
                filterTable = AccountingQueries.getServicesAccounts(query);
            else
            {
                query += order;
                filterTable = CommonMethods.getServices(query);
            }
            return filterTable;
        }


        public static DataTable filterHotels(
            int fileId=-1,
            int bookId=-1, 
			bool fdate=false, bool tdate=false, DateTime fromDate=new DateTime(), 
            DateTime toDate= new DateTime(), int bookStatus=0, 
            int isPaid=0, bool asc=true,
            bool isAccounting=false, bool isAll=false
        )
        {
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }
  
            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if (!isAll)
            {
                if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_status={bookStatus} ";
                    check = true;
                }

                if (isPaid == 0 || isPaid == 1)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" hotel_paid={isPaid} ";
                    check = true;
                }
            }

            if (isAccounting)
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }
            else
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" hotel_f_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" hotel_f_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" hotel_f_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }

            order = "";
            if (asc)
                order += " ORDER BY hotel_id ASC ";
            else
            {
                order += " ORDER BY hotel_id DESC ";
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            if (isAccounting)
            {
                filterTable = AccountingQueries.getHotelCruiseAccounts(query);
            }
            else
            {
                query += order;
                filterTable = CommonMethods.getHotelCruise(query);
            }

            return filterTable;
        }

        public static DataTable filterRoomList(
            int fileId=-1,
            int bookId=-1, 
            bool fdate=false, bool tdate=false, DateTime fromDate=new DateTime(), 
            DateTime toDate= new DateTime(), int bookStatus=0, string paxName= "",
            int isPaid=0, bool asc = true,
            bool isAccount=false, bool isAll=false
        )
        {
            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" file_id={fileId} ";
            }


            if (bookId > -1) { if (check) { query += " AND "; } 
                query += $" booking_id={bookId} "; check = true;
            }

            if (!isAll)
            {
                if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_status={bookStatus} ";
                    check = true;
                }

                if (isPaid == 0 || isPaid == 1)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" room_paid={isPaid} ";
                    check = true;
                }
            }

            if (isAccount)
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" booking_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }
            else
            {
                if (fdate && tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" room_t_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                    check = true;
                }
                else if (fdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" room_t_date >= {fromDate.ToOADate()} ";
                    check = true;
                }
                else if (tdate)
                {
                    if (check)
                    {
                        query += " AND ";
                    }

                    query += $" room_t_date <= {toDate.ToOADate()} ";
                    check = true;
                }
            }

            if (paxName != "")
            {
                if (check) { query += " AND "; } 
                query += $" room_pass_name like '{paxName}' "; 
                check = true;
            }
            
            order = "";
            if (asc)
                order += " ORDER BY room_id ASC ";
            else
            {
                order += " ORDER BY room_id DESC ";
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            if (isAccount)
            {
                filterTable = AccountingQueries.getRoomListAccounts(query);
            }
            else
            {
                filterTable = CommonMethods.getRoomlist(query, order);
            }

            return filterTable;
        }


        public static DataTable filterClients(
            int fileId=-1, int progId=-1, 
            int bookId=-1, int bookStatus=-1,
             string name="", string city="", string state="",
            string country="", string phone="" , int addedby=-1, string email="",int company=-1,
            string jobTitle="", 
            string fax="", string zip="", string address="",
			string webpage="", string notes="", int gender=-1
        )
        {
            query = " WHERE ";
            bool check = false;


            if (fileId > -1)
            {
                check = true;
                query += $" booking_file_id={fileId} ";
            }
            if (progId > -1) { if (check) { query += " AND "; } 
                query += $" booking_prog_id={progId} "; check = true;
            }

            if (bookId > -1) { 
                if (check) { query += " AND "; } 
                query += $" booking_id={bookId} "; check = true;
            }

            if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
            {
                if (check) { query += " AND "; }
                query += $" booking_status={bookStatus} "; check = true;
            }

            if (name != "")
            {
                if (check) { query += " AND "; }
                check = true;
                query += $" client_f_name LIKE '{name}%' OR client_l_name LIKE '{name}%' " +
                         $" OR (client_f_name + ' ' + client_l_name LIKE '{name}%') ";
            }

            if (phone != "")
            {
                if (check) { query += " AND "; } 
                query += $" client_home_phone LIKE '{phone}%' OR client_mobile_phone LIKE '{phone}%' "; 
                check = true;
            }

            if (city != "")
            {
                if (check) { query += " AND "; } 
                query += $" client_city LIKE '{city}%' "; 
                check = true;
            }

            if (state != "")
            {
                if (check) { query += " AND "; } 
                query += $" client_state LIKE '{state}%' "; 
                check = true;
            }
			
            if (country != "")
            {
                if (check) { query += " AND "; } 
                query += $" client_country LIKE '{country}%' "; 
                check = true;
            }

            if (addedby != -1)
            {
                if (check) { query += " AND "; } 
                query += $" client_added_by = {addedby} "; 
                check = true;
            }

            if (gender == 0)
            {
                if (check) { query += " AND "; } 
                query += $" client_gender='male' "; 
                check = true;
            }else if (gender == 1)
            {
                if (check) { query += " AND "; } 
                query += $" client_gender='female' "; 
                check = true;
            }

            if (query == " WHERE ") query = "";

            filterTable = new DataTable();
            filterTable = CommonMethods.getClients(query);
            return filterTable;
        }


        public static DataTable filterTransactions(
            int fileId = -1, int progId = -1,
            int bookId = -1, int bookStatus=0
        )
        {

            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" file_id={fileId} ";
            }
            if (progId > -1) { if (check) { query += " AND "; } query += $" prog_id={progId} "; check = true; }

            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
            {
                if (check) { query += " AND "; }
                query += $" booking_status={bookStatus} "; check = true;
            }


        
            if (query == " WHERE ") query = "";


            filterTable = new DataTable();
            filterTable = AccountingQueries.getTransactionAccounts(query);
            return filterTable;
        }

        public static DataTable filterAllTransactions(
            int fileId = -1, int progId = -1,
            int bookId = -1, int bookStatus=-1, int contactId=-1, int userID=-1, 
            bool fdate=false, bool tdate=false, DateTime fromDate=new DateTime(), 
            DateTime toDate= new DateTime()
        )
        {

            query = " WHERE ";
            bool check = false;

            if (fileId > -1)
            {
                check = true;
                query += $" file_id={fileId} ";
            }
            if (progId > -1) { if (check) { query += " AND "; } query += $" prog_id={progId} "; check = true; }

            if (bookId > -1) { if (check) { query += " AND "; } query += $" booking_id={bookId} "; check = true; }

            if (bookStatus == 0 || bookStatus == 1 || bookStatus == 2)
            {
                if (check) { query += " AND "; }
                query += $" booking_status={bookStatus} "; check = true;
            }
            if (contactId > 0)
            {
                if (check) { query += " AND "; }
                query += $" contact_id={contactId} "; check = true;
            }

            if (userID > 0)
            {
                if (check) { query += " AND "; }
                query += $" user_id={userID} "; check = true;
            }

            if (fdate && tdate)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" tran_date BETWEEN {fromDate.ToOADate()} AND {toDate.ToOADate()} ";
                check = true;
            }
            else if (fdate)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" tran_date >= {fromDate.ToOADate()} ";
                check = true;
            }
            else if (tdate)
            {
                if (check)
                {
                    query += " AND ";
                }

                query += $" tran_date <= {toDate.ToOADate()} ";
                check = true;
            }

        
            if (query == " WHERE ") query = "";


            filterTable = new DataTable();
            filterTable = AccountingQueries.getAllTransactionAccounts(query);
            return filterTable;
        }

        public static string[] Countries = new string[]
        {
	    "Afghanistan",
	    "Albania",
	    "Algeria",
	    "American Samoa",
	    "Andorra",
	    "Angola",
	    "Anguilla",
	    "Antarctica",
	    "Antigua and Barbuda",
	    "Argentina",
	    "Armenia",
	    "Aruba",
	    "Australia",
	    "Austria",
	    "Azerbaijan",
	    "Bahamas",
	    "Bahrain",
	    "Bangladesh",
	    "Barbados",
	    "Belarus",
	    "Belgium",
	    "Belize",
	    "Benin",
	    "Bermuda",
	    "Bhutan",
	    "Bolivia",
	    "Bosnia and Herzegovina",
	    "Botswana",
	    "Bouvet Island",
	    "Brazil",
	    "British Indian Ocean Territory",
	    "Brunei Darussalam",
	    "Bulgaria",
	    "Burkina Faso",
	    "Burundi",
	    "Cambodia",
	    "Cameroon",
	    "Canada",
	    "Cape Verde",
	    "Cayman Islands",
	    "Central African Republic",
	    "Chad",
	    "Chile",
	    "China",
	    "Christmas Island",
	    "Cocos (Keeling) Islands",
	    "Colombia",
	    "Comoros",
	    "Congo",
	    "Congo, the Democratic Republic of the",
	    "Cook Islands",
	    "Costa Rica",
	    "Cote D'Ivoire",
	    "Croatia",
	    "Cuba",
	    "Cyprus",
	    "Czech Republic",
	    "Denmark",
	    "Djibouti",
	    "Dominica",
	    "Dominican Republic",
	    "Ecuador",
	    "Egypt",
	    "El Salvador",
	    "Equatorial Guinea",
	    "Eritrea",
	    "Estonia",
	    "Ethiopia",
	    "Falkland Islands (Malvinas)",
	    "Faroe Islands",
	    "Fiji",
	    "Finland",
	    "France",
	    "French Guiana",
	    "French Polynesia",
	    "French Southern Territories",
	    "Gabon",
	    "Gambia",
	    "Georgia",
	    "Germany",
	    "Ghana",
	    "Gibraltar",
	    "Greece",
	    "Greenland",
	    "Grenada",
	    "Guadeloupe",
	    "Guam",
	    "Guatemala",
	    "Guinea",
	    "Guinea-Bissau",
	    "Guyana",
	    "Haiti",
	    "Heard Island and Mcdonald Islands",
	    "Holy See (Vatican City State)",
	    "Honduras",
	    "Hong Kong",
	    "Hungary",
	    "Iceland",
	    "India",
	    "Indonesia",
	    "Iran, Islamic Republic of",
	    "Iraq",
	    "Ireland",
	    "Italy",
	    "Jamaica",
	    "Japan",
	    "Jordan",
	    "Kazakhstan",
	    "Kenya",
	    "Kiribati",
	    "Korea, Democratic People's Republic of",
	    "Korea, Republic of",
	    "Kuwait",
	    "Kyrgyzstan",
	    "Lao People's Democratic Republic",
	    "Latvia",
	    "Lebanon",
	    "Lesotho",
	    "Liberia",
	    "Libyan Arab Jamahiriya",
	    "Liechtenstein",
	    "Lithuania",
	    "Luxembourg",
	    "Macao",
	    "Macedonia, the Former Yugoslav Republic of",
	    "Madagascar",
	    "Malawi",
	    "Malaysia",
	    "Maldives",
	    "Mali",
	    "Malta",
	    "Marshall Islands",
	    "Martinique",
	    "Mauritania",
	    "Mauritius",
	    "Mayotte",
	    "Mexico",
	    "Micronesia, Federated States of",
	    "Moldova, Republic of",
	    "Monaco",
	    "Mongolia",
	    "Montserrat",
	    "Morocco",
	    "Mozambique",
	    "Myanmar",
	    "Namibia",
	    "Nauru",
	    "Nepal",
	    "Netherlands",
	    "Netherlands Antilles",
	    "New Caledonia",
	    "New Zealand",
	    "Nicaragua",
	    "Niger",
	    "Nigeria",
	    "Niue",
	    "Norfolk Island",
	    "Northern Mariana Islands",
	    "Norway",
	    "Oman",
	    "Pakistan",
	    "Palau",
	    "Palestinian Territory, Occupied",
	    "Panama",
	    "Papua New Guinea",
	    "Paraguay",
	    "Peru",
	    "Philippines",
	    "Pitcairn",
	    "Poland",
	    "Portugal",
	    "Puerto Rico",
	    "Qatar",
	    "Reunion",
	    "Romania",
	    "Russian Federation",
	    "Rwanda",
	    "Saint Helena",
	    "Saint Kitts and Nevis",
	    "Saint Lucia",
	    "Saint Pierre and Miquelon",
	    "Saint Vincent and the Grenadines",
	    "Samoa",
	    "San Marino",
	    "Sao Tome and Principe",
	    "Saudi Arabia",
	    "Senegal",
	    "Serbia and Montenegro",
	    "Seychelles",
	    "Sierra Leone",
	    "Singapore",
	    "Slovakia",
	    "Slovenia",
	    "Solomon Islands",
	    "Somalia",
	    "South Africa",
	    "South Georgia and the South Sandwich Islands",
	    "Spain",
	    "Sri Lanka",
	    "Sudan",
	    "Suriname",
	    "Svalbard and Jan Mayen",
	    "Swaziland",
	    "Sweden",
	    "Switzerland",
	    "Syrian Arab Republic",
	    "Taiwan, Province of China",
	    "Tajikistan",
	    "Tanzania, United Republic of",
	    "Thailand",
	    "Timor-Leste",
	    "Togo",
	    "Tokelau",
	    "Tonga",
	    "Trinidad and Tobago",
	    "Tunisia",
	    "Turkey",
	    "Turkmenistan",
	    "Turks and Caicos Islands",
	    "Tuvalu",
	    "Uganda",
	    "Ukraine",
	    "United Arab Emirates",
	    "United Kingdom",
	    "United States",
	    "United States Minor Outlying Islands",
	    "Uruguay",
	    "Uzbekistan",
	    "Vanuatu",
	    "Venezuela",
	    "Viet Nam",
	    "Virgin Islands, British",
	    "Virgin Islands, US",
	    "Wallis and Futuna",
	    "Western Sahara",
	    "Yemen",
	    "Zambia",
	    "Zimbabwe",
        };

    }
}
