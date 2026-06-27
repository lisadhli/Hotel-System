using PhumlaKamnandiHotel.Business;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PhumlaKamnandiHotel.Data
{
    public class PaymentDB
    {
        public static int AddPayment(Payment payment)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Payments (BookingID, Amount, PaymentMethod, CardNumber, 
                                CardHolderName, TransactionReference) 
                                VALUES (@BookingID, @Amount, @Method, @CardNumber, @CardHolder, @TxnRef);
                                SELECT CAST(SCOPE_IDENTITY() as int)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", payment.BookingID);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@Method", payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@CardNumber", (object)payment.CardNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CardHolder", (object)payment.CardHolderName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TxnRef", payment.TransactionReference);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static List<Payment> GetPaymentsByBookingId(int bookingId)
        {
            List<Payment> payments = new List<Payment>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT PaymentID, BookingID, PaymentDate, Amount, PaymentMethod, 
                                CardNumber, CardHolderName, TransactionReference 
                                FROM Payments WHERE BookingID = @BookingID 
                                ORDER BY PaymentDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookingID", bookingId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    payments.Add(new Payment
                    {
                        PaymentID = (int)reader["PaymentID"],
                        BookingID = (int)reader["BookingID"],
                        PaymentDate = (DateTime)reader["PaymentDate"],
                        Amount = (decimal)reader["Amount"],
                        PaymentMethod = reader["PaymentMethod"].ToString(),
                        CardNumber = reader["CardNumber"] != DBNull.Value ? reader["CardNumber"].ToString() : "",
                        CardHolderName = reader["CardHolderName"] != DBNull.Value ? reader["CardHolderName"].ToString() : "",
                        TransactionReference = reader["TransactionReference"].ToString()
                    });
                }
            }

            return payments;
        }
    }
}