using PhumlaKamnandiHotel.Business;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PhumlaKamnandiHotel.Data
{
    public class RoomDB
    {
        public static List<Room> GetAllRooms()
        {
            List<Room> rooms = new List<Room>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT RoomID, RoomNumber, RoomType, Status FROM Rooms ORDER BY RoomNumber";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    rooms.Add(new Room
                    {
                        RoomID = (int)reader["RoomID"],
                        RoomNumber = reader["RoomNumber"].ToString(),
                        RoomType = reader["RoomType"].ToString(),
                        Status = reader["Status"].ToString()
                    });
                }
            }

            return rooms;
        }

        public static Room GetRoomById(int roomId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT RoomID, RoomNumber, RoomType, Status FROM Rooms WHERE RoomID = @RoomID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomID", roomId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Room
                    {
                        RoomID = (int)reader["RoomID"],
                        RoomNumber = reader["RoomNumber"].ToString(),
                        RoomType = reader["RoomType"].ToString(),
                        Status = reader["Status"].ToString()
                    };
                }
            }
            return null;
        }

        public static List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            List<Room> rooms = new List<Room>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT R.RoomID, R.RoomNumber, R.RoomType, R.Status 
                                FROM Rooms R
                                WHERE R.RoomID NOT IN (
                                    SELECT RoomID FROM Bookings 
                                    WHERE Status != 'Cancelled' 
                                    AND CheckInDate < @CheckOut 
                                    AND CheckOutDate > @CheckIn
                                )
                                ORDER BY R.RoomNumber";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CheckIn", checkIn);
                cmd.Parameters.AddWithValue("@CheckOut", checkOut);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    rooms.Add(new Room
                    {
                        RoomID = (int)reader["RoomID"],
                        RoomNumber = reader["RoomNumber"].ToString(),
                        RoomType = reader["RoomType"].ToString(),
                        Status = reader["Status"].ToString()
                    });
                }
            }

            return rooms;
        }

        public static decimal GetRateForDate(DateTime date)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT RatePerNight FROM SeasonRates 
                                WHERE @Date BETWEEN StartDate AND EndDate 
                                AND Year = YEAR(@Date)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Date", date);

                conn.Open();
                object result = cmd.ExecuteScalar();

                return result != null ? (decimal)result : 550.00m; // Default to low season
            }
        }
    }
}
