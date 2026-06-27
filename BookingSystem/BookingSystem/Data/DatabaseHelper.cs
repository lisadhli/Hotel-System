using System;
using System.Data.SqlClient;
using System.Configuration;

namespace PhumlaKamnandiHotel.Data
{
    public static class DatabaseHelper
    {
        //private static string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\BookingDatabase.mdf;Integrated Security=True;Connect Timeout=30;";
        //private static string connectionString =
        //@"Data Source=(LocalDB)\MSSQLLocalDB;
        //AttachDbFilename=C:\Users\Zekhe\Documents\BookingSystem\BookingDatabase.mdf;
        //Integrated Security=True;
        //Connect Timeout=30;";

        private static string connectionString =
@"Data Source=(LocalDB)\MSSQLLocalDB;
  AttachDbFilename=|DataDirectory|\BookingDatabase.mdf;
  Integrated Security=True;
  Connect Timeout=30;";



        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static void SetConnectionString(string connString)
        {
            connectionString = connString;
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
