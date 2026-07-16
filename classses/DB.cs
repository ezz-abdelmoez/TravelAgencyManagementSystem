    using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Windows;
using Travel_Company.Dictionaries;

namespace Travel_Company.classses
{
    class DB
    {
        // Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\\sharazad.accdb;User ID=admin

        public static OleDbDataAdapter oleDb = new OleDbDataAdapter();
        public static DataTable dataTable;
        public static OleDbConnection con =
            new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\\sharazad.accdb;User ID=admin");
        public static OleDbCommand cmd;

        public static int id=0;

        

        public static DataTable getData(string query)
        {
            try
            {
                dataTable = new DataTable();
                con.Open();
                oleDb = new OleDbDataAdapter(new OleDbCommand(query, con)
                {
                    Connection = con
                });
                oleDb.Fill(dataTable);
                con.Close();
            }
            catch (Exception err)
            {
                con.Close();
                MessageBox.Show("select err: " + err.Message.ToString());
            }


            return dataTable;
        }

        public static int Insert(string query, bool view = true)
        {
            id = 0;
            try
            {
                
                con.Open();
                oleDb.InsertCommand = new OleDbCommand(query, con);
                id = oleDb.InsertCommand.ExecuteNonQuery();

                con.Close();
                if(view)
                    MessageBox.Show(LocalizedLangs.Instance["done"]);
                return id;
            }
            catch (Exception err)
            {
                con.Close();
                MessageBox.Show("db insert err: " + err.Message);
            }
            return -1;

        }

        public static int Update(string query, bool view = true)
        {
            id = 0;
            try
            {
                
                con.Open();

                cmd = new OleDbCommand(query, con);
                id = cmd.ExecuteNonQuery();
                //new OleDbCommand(query, con).ExecuteScalar();

                con.Close();
                if(view)
                    MessageBox.Show(LocalizedLangs.Instance["done"]);
                return id;

            }
            catch (Exception err)
            {
                con.Close();
                MessageBox.Show("db err: " + err.Message.ToString());
            }
            return id;
        }

        public static void Delete(string query, bool view = true)
        {
            try
            {
                con.Open();
                oleDb.DeleteCommand = con.CreateCommand();
                oleDb.DeleteCommand.CommandText = query;
                oleDb.DeleteCommand.ExecuteNonQuery();

                con.Close();    
                if(view)
                    MessageBox.Show(LocalizedLangs.Instance["done"]);
            }
            catch (Exception err)
            {
                con.Close();
                MessageBox.Show("db delete err: " + err.Message.ToString());
            }

        }

    }
}

