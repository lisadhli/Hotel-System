using PhumlaKamnandiHotel.Business;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PhumlaKamnandiHotel.Data
{
    public class GuestDB
    {
        public static List<Guest> GetAllGuests()
        {
            List<Guest> guests = new List<Guest>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT GuestID, FirstName, LastName, Address, City, PostalCode, Phone, Email, CreatedDate FROM Guests ORDER BY LastName, FirstName";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    guests.Add(new Guest
                    {
                        GuestID = (int)reader["GuestID"],
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Address = reader["Address"].ToString(),
                        City = reader["City"].ToString(),
                        PostalCode = reader["PostalCode"].ToString(),
                        Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "",
                        Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                        CreatedDate = (DateTime)reader["CreatedDate"]
                    });
                }
            }

            return guests;
        }

        public static Guest GetGuestById(int guestId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT GuestID, FirstName, LastName, Address, City, PostalCode, Phone, Email, CreatedDate FROM Guests WHERE GuestID = @GuestID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@GuestID", guestId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Guest
                    {
                        GuestID = (int)reader["GuestID"],
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Address = reader["Address"].ToString(),
                        City = reader["City"].ToString(),
                        PostalCode = reader["PostalCode"].ToString(),
                        Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "",
                        Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                        CreatedDate = (DateTime)reader["CreatedDate"]
                    };
                }
            }
            return null;
        }

        public static List<Guest> SearchGuests(string searchTerm)
        {
            List<Guest> guests = new List<Guest>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT GuestID, FirstName, LastName, Address, City, PostalCode, Phone, Email, CreatedDate 
                                FROM Guests 
                                WHERE FirstName LIKE @Search OR LastName LIKE @Search OR Phone LIKE @Search
                                ORDER BY LastName, FirstName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    guests.Add(new Guest
                    {
                        GuestID = (int)reader["GuestID"],
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Address = reader["Address"].ToString(),
                        City = reader["City"].ToString(),
                        PostalCode = reader["PostalCode"].ToString(),
                        Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "",
                        Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                        CreatedDate = (DateTime)reader["CreatedDate"]
                    });
                }
            }

            return guests;
        }

        public static int AddGuest(Guest guest)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Guests (FirstName, LastName, Address, City, PostalCode, Phone, Email) 
                                VALUES (@FirstName, @LastName, @Address, @City, @PostalCode, @Phone, @Email);
                                SELECT CAST(SCOPE_IDENTITY() as int)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FirstName", guest.FirstName);
                cmd.Parameters.AddWithValue("@LastName", guest.LastName);
                cmd.Parameters.AddWithValue("@Address", guest.Address);
                cmd.Parameters.AddWithValue("@City", guest.City);
                cmd.Parameters.AddWithValue("@PostalCode", guest.PostalCode);
                cmd.Parameters.AddWithValue("@Phone", (object)guest.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)guest.Email ?? DBNull.Value);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static bool UpdateGuest(Guest guest)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Guests SET 
                                FirstName = @FirstName, 
                                LastName = @LastName, 
                                Address = @Address, 
                                City = @City, 
                                PostalCode = @PostalCode, 
                                Phone = @Phone, 
                                Email = @Email 
                                WHERE GuestID = @GuestID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@GuestID", guest.GuestID);
                cmd.Parameters.AddWithValue("@FirstName", guest.FirstName);
                cmd.Parameters.AddWithValue("@LastName", guest.LastName);
                cmd.Parameters.AddWithValue("@Address", guest.Address);
                cmd.Parameters.AddWithValue("@City", guest.City);
                cmd.Parameters.AddWithValue("@PostalCode", guest.PostalCode);
                cmd.Parameters.AddWithValue("@Phone", (object)guest.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)guest.Email ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}