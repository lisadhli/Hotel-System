using PhumlaKamnandiHotel.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace PhumlaKamnandiHotel.Data
{
    public class BookingDB
    {
        public static List<Booking> GetAllBookings()
        {
            List<Booking> bookings = new List<Booking>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT B.BookingID, B.ReferenceNumber, B.GuestID, B.RoomID, 
                                B.CheckInDate, B.CheckOutDate, B.NumberOfGuests, B.TotalAmount, 
                                B.DepositAmount, B.DepositPaid, B.Status, B.CreatedDate,
                                G.FirstName, G.LastName, G.Phone, G.Email,
                                R.RoomNumber, R.RoomType
                                FROM Bookings B
                                INNER JOIN Guests G ON B.GuestID = G.GuestID
                                INNER JOIN Rooms R ON B.RoomID = R.RoomID
                                ORDER BY B.CheckInDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bookings.Add(ReadBookingFromReader(reader));
                }
            }

            return bookings;
        }

        public static Booking GetBookingById(int bookingId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT B.BookingID, B.ReferenceNumber, B.GuestID, B.RoomID, 
                                B.CheckInDate, B.CheckOutDate, B.NumberOfGuests, B.TotalAmount, 
                                B.DepositAmount, B.DepositPaid, B.Status, B.CreatedDate,
                                G.FirstName, G.LastName, G.Phone, G.Email, G.Address, G.City, G.PostalCode,
                                R.RoomNumber, R.RoomType
                                FROM Bookings B
                                INNER JOIN Guests G ON B.GuestID = G.GuestID
                                INNER JOIN Rooms R ON B.RoomID = R.RoomID
                                WHERE B.BookingID = @BookingID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", bookingId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return ReadBookingFromReader(reader);
                }
            }
            return null;
        }

        public static Booking GetBookingByReference(string referenceNumber)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT B.BookingID, B.ReferenceNumber, B.GuestID, B.RoomID, 
                                B.CheckInDate, B.CheckOutDate, B.NumberOfGuests, B.TotalAmount, 
                                B.DepositAmount, B.DepositPaid, B.Status, B.CreatedDate,
                                G.FirstName, G.LastName, G.Phone, G.Email, G.Address, G.City, G.PostalCode,
                                R.RoomNumber, R.RoomType
                                FROM Bookings B
                                INNER JOIN Guests G ON B.GuestID = G.GuestID
                                INNER JOIN Rooms R ON B.RoomID = R.RoomID
                                WHERE B.ReferenceNumber = @RefNumber";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RefNumber", referenceNumber);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return ReadBookingFromReader(reader);
                }
            }
            return null;
        }

        public static int AddBooking(Booking booking)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Bookings (ReferenceNumber, GuestID, RoomID, CheckInDate, 
                                CheckOutDate, NumberOfGuests, TotalAmount, DepositAmount, DepositPaid, Status) 
                                VALUES (@RefNumber, @GuestID, @RoomID, @CheckIn, @CheckOut, 
                                @NumGuests, @Total, @Deposit, @DepositPaid, @Status);
                                SELECT CAST(SCOPE_IDENTITY() as int)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RefNumber", booking.ReferenceNumber);
                cmd.Parameters.AddWithValue("@GuestID", booking.GuestID);
                cmd.Parameters.AddWithValue("@RoomID", booking.RoomID);
                cmd.Parameters.AddWithValue("@CheckIn", booking.CheckInDate);
                cmd.Parameters.AddWithValue("@CheckOut", booking.CheckOutDate);
                cmd.Parameters.AddWithValue("@NumGuests", booking.NumberOfGuests);
                cmd.Parameters.AddWithValue("@Total", booking.TotalAmount);
                cmd.Parameters.AddWithValue("@Deposit", booking.DepositAmount);
                cmd.Parameters.AddWithValue("@DepositPaid", booking.DepositPaid);
                cmd.Parameters.AddWithValue("@Status", booking.Status);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static bool UpdateBooking(Booking booking)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Bookings SET 
                                GuestID = @GuestID, 
                                RoomID = @RoomID, 
                                CheckInDate = @CheckIn, 
                                CheckOutDate = @CheckOut, 
                                NumberOfGuests = @NumGuests, 
                                TotalAmount = @Total, 
                                DepositAmount = @Deposit, 
                                DepositPaid = @DepositPaid, 
                                Status = @Status 
                                WHERE BookingID = @BookingID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", booking.BookingID);
                cmd.Parameters.AddWithValue("@GuestID", booking.GuestID);
                cmd.Parameters.AddWithValue("@RoomID", booking.RoomID);
                cmd.Parameters.AddWithValue("@CheckIn", booking.CheckInDate);
                cmd.Parameters.AddWithValue("@CheckOut", booking.CheckOutDate);
                cmd.Parameters.AddWithValue("@NumGuests", booking.NumberOfGuests);
                cmd.Parameters.AddWithValue("@Total", booking.TotalAmount);
                cmd.Parameters.AddWithValue("@Deposit", booking.DepositAmount);
                cmd.Parameters.AddWithValue("@DepositPaid", booking.DepositPaid);
                cmd.Parameters.AddWithValue("@Status", booking.Status);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool CancelBooking(int bookingId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Bookings SET Status = 'Cancelled' WHERE BookingID = @BookingID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", bookingId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static int GetOccupancyForDate(DateTime date)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT COUNT(*) FROM Bookings 
                                WHERE Status != 'Cancelled' 
                                AND CheckInDate <= @Date 
                                AND CheckOutDate > @Date";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Date", date);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private static Booking ReadBookingFromReader(SqlDataReader reader)
        {
            Booking booking = new Booking
            {
                BookingID = (int)reader["BookingID"],
                ReferenceNumber = reader["ReferenceNumber"].ToString(),
                GuestID = (int)reader["GuestID"],
                RoomID = (int)reader["RoomID"],
                CheckInDate = (DateTime)reader["CheckInDate"],
                CheckOutDate = (DateTime)reader["CheckOutDate"],
                NumberOfGuests = (int)reader["NumberOfGuests"],
                TotalAmount = (decimal)reader["TotalAmount"],
                DepositAmount = (decimal)reader["DepositAmount"],
                DepositPaid = (bool)reader["DepositPaid"],
                Status = reader["Status"].ToString(),
                CreatedDate = (DateTime)reader["CreatedDate"]
            };

            booking.Guest = new Guest
            {
                GuestID = (int)reader["GuestID"],
                FirstName = reader["FirstName"].ToString(),
                LastName = reader["LastName"].ToString(),
                Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "",
                Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : ""
            };

            var schemaTable = reader.GetSchemaTable();
            bool hasAddress = schemaTable.Rows.Cast<DataRow>().Any(row => row["ColumnName"].ToString() == "Address");

            if (hasAddress)
            {
                booking.Guest.Address = reader["Address"].ToString();
                booking.Guest.City = reader["City"].ToString();
                booking.Guest.PostalCode = reader["PostalCode"].ToString();
            }

            booking.Room = new Room
            {
                RoomID = (int)reader["RoomID"],
                RoomNumber = reader["RoomNumber"].ToString(),
                RoomType = reader["RoomType"].ToString()
            };

            return booking;
        }
        public static int AddGuestAndBooking(
            string firstName, string lastName, string address, string city,
            string postalCode, string phone, string email,
            int roomID, DateTime checkInDate, DateTime checkOutDate,
            int numberOfGuests, decimal totalAmount, decimal depositAmount,
            out string errorMessage)
        {
            errorMessage = null;
            int bookingID = 0;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string insertGuestQuery = @"INSERT INTO Guests 
                        (FirstName, LastName, Address, City, PostalCode, Phone, Email)
                        VALUES (@FirstName, @LastName, @Address, @City, @PostalCode, @Phone, @Email);
                        SELECT CAST(SCOPE_IDENTITY() as int)";

                            SqlCommand guestCmd = new SqlCommand(insertGuestQuery, conn, transaction);
                            guestCmd.Parameters.AddWithValue("@FirstName", firstName);
                            guestCmd.Parameters.AddWithValue("@LastName", lastName);
                            guestCmd.Parameters.AddWithValue("@Address", address);
                            guestCmd.Parameters.AddWithValue("@City", city);
                            guestCmd.Parameters.AddWithValue("@PostalCode", postalCode);
                            guestCmd.Parameters.AddWithValue("@Phone", phone ?? (object)DBNull.Value);
                            guestCmd.Parameters.AddWithValue("@Email", email ?? (object)DBNull.Value);

                            int guestID = (int)guestCmd.ExecuteScalar();

                            string referenceNumber = GenerateReferenceNumber(conn, transaction, checkInDate);

                            string insertBookingQuery = @"INSERT INTO Bookings 
                        (ReferenceNumber, GuestID, RoomID, CheckInDate, CheckOutDate, 
                         NumberOfGuests, TotalAmount, DepositAmount, DepositPaid, Status)
                        VALUES (@RefNumber, @GuestID, @RoomID, @CheckIn, @CheckOut, 
                                @NumGuests, @Total, @Deposit, 0, 'Unconfirmed');
                        SELECT CAST(SCOPE_IDENTITY() as int)";

                            SqlCommand bookingCmd = new SqlCommand(insertBookingQuery, conn, transaction);
                            bookingCmd.Parameters.AddWithValue("@RefNumber", referenceNumber);
                            bookingCmd.Parameters.AddWithValue("@GuestID", guestID);
                            bookingCmd.Parameters.AddWithValue("@RoomID", roomID);
                            bookingCmd.Parameters.AddWithValue("@CheckIn", checkInDate);
                            bookingCmd.Parameters.AddWithValue("@CheckOut", checkOutDate);
                            bookingCmd.Parameters.AddWithValue("@NumGuests", numberOfGuests);
                            bookingCmd.Parameters.AddWithValue("@Total", totalAmount);
                            bookingCmd.Parameters.AddWithValue("@Deposit", depositAmount);

                            bookingID = (int)bookingCmd.ExecuteScalar();

                            // Commit transaction
                            transaction.Commit();
                            return bookingID;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            errorMessage = $"Transaction failed: {ex.Message}";
                            return 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Database error: {ex.Message}";
                return 0;
            }
        }
        private static string GenerateReferenceNumber(SqlConnection conn, SqlTransaction transaction, DateTime checkInDate)
        {
            string datePrefix = checkInDate.ToString("yyyyMMdd");

            string query = @"SELECT MAX(CAST(SUBSTRING(ReferenceNumber, 12, 3) AS INT)) 
                    FROM Bookings 
                    WHERE ReferenceNumber LIKE @Pattern";

            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@Pattern", $"REF{datePrefix}%");

            object result = cmd.ExecuteScalar();
            int nextNumber = (result == DBNull.Value || result == null) ? 1 : ((int)result) + 1;

            return $"REF{datePrefix}{nextNumber:D3}";
        }
    }
}