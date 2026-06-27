using System;
using System.Collections.Generic;

namespace PhumlaKamnandiHotel.Business
{
    public class BookingController
    {
        public List<Business.Booking> GetAllBookings()
        {
            return Data.BookingDB.GetAllBookings();
        }

        public Business.Booking GetBookingById(int bookingId)
        {
            return Data.BookingDB.GetBookingById(bookingId);
        }

        public Business.Booking GetBookingByReference(string referenceNumber)
        {
            return Data.BookingDB.GetBookingByReference(referenceNumber);
        }

        public bool CheckRoomAvailability(DateTime checkIn, DateTime checkOut, out List<Business.Room> availableRooms)
        {
            availableRooms = Data.RoomDB.GetAvailableRooms(checkIn, checkOut);
            return availableRooms.Count > 0;
        }

        public decimal CalculateTotalAmount(DateTime checkIn, DateTime checkOut)
        {
            decimal total = 0;
            DateTime currentDate = checkIn;

            while (currentDate < checkOut)
            {
                decimal rate = Data.RoomDB.GetRateForDate(currentDate);
                total += rate;
                currentDate = currentDate.AddDays(1);
            }

            return total;
        }

        public decimal CalculateDepositAmount(decimal totalAmount)
        {
            return totalAmount * 0.10m; // 10% deposit
        }

        public bool ValidateBookingDates(DateTime checkIn, DateTime checkOut, out string errorMessage)
        {
            errorMessage = "";

            if (checkIn < DateTime.Today)
            {
                errorMessage = "Check-in date cannot be in the past.";
                return false;
            }

            if (checkOut <= checkIn)
            {
                errorMessage = "Check-out date must be after check-in date.";
                return false;
            }

            if (checkIn.Year > 2025 || checkOut.Year > 2025)
            {
                errorMessage = "Bookings are only available up to December 2025.";
                return false;
            }

            return true;
        }

        public string CreateBooking(int guestId, int roomId, DateTime checkIn, DateTime checkOut,
                                   int numberOfGuests, out Business.Booking createdBooking)
        {
            createdBooking = null;

            // Validate dates
            if (!ValidateBookingDates(checkIn, checkOut, out string errorMessage))
            {
                return errorMessage;
            }

            // Calculate amounts
            decimal totalAmount = CalculateTotalAmount(checkIn, checkOut);
            decimal depositAmount = CalculateDepositAmount(totalAmount);

            // Create booking object
            Business.Booking booking = new Business.Booking
            {
                GuestID = guestId,
                RoomID = roomId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                NumberOfGuests = numberOfGuests,
                TotalAmount = totalAmount,
                DepositAmount = depositAmount,
                Status = "Unconfirmed",
                DepositPaid = false,
                ReferenceNumber = GenerateReferenceNumber()
            };

            try
            {
                int bookingId = Data.BookingDB.AddBooking(booking);
                booking.BookingID = bookingId;
                createdBooking = Data.BookingDB.GetBookingById(bookingId);
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error creating booking: {ex.Message}";
            }
        }

        public string UpdateBooking(Business.Booking booking, int newRoomId, DateTime newCheckIn,
                                   DateTime newCheckOut, int newNumberOfGuests)
        {
            // Validate dates
            if (!ValidateBookingDates(newCheckIn, newCheckOut, out string errorMessage))
            {
                return errorMessage;
            }

            // Check if room is available for new dates (excluding current booking)
            List<Business.Room> availableRooms = Data.RoomDB.GetAvailableRooms(newCheckIn, newCheckOut);
            bool roomAvailable = false;

            foreach (var room in availableRooms)
            {
                if (room.RoomID == newRoomId)
                {
                    roomAvailable = true;
                    break;
                }
            }

            // If the room isn't in available list, check if it's the same room from the same booking
            if (!roomAvailable && newRoomId == booking.RoomID)
            {
                roomAvailable = true;
            }

            if (!roomAvailable)
            {
                return "Selected room is not available for the specified dates.";
            }

            // Recalculate amounts
            decimal totalAmount = CalculateTotalAmount(newCheckIn, newCheckOut);
            decimal depositAmount = CalculateDepositAmount(totalAmount);

            booking.RoomID = newRoomId;
            booking.CheckInDate = newCheckIn;
            booking.CheckOutDate = newCheckOut;
            booking.NumberOfGuests = newNumberOfGuests;
            booking.TotalAmount = totalAmount;
            booking.DepositAmount = depositAmount;

            try
            {
                Data.BookingDB.UpdateBooking(booking);
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error updating booking: {ex.Message}";
            }
        }

        public string CancelBooking(int bookingId)
        {
            try
            {
                Data.BookingDB.CancelBooking(bookingId);
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error cancelling booking: {ex.Message}";
            }
        }

        public string ProcessPayment(int bookingId, decimal amount, string cardNumber, string cardHolderName)
        {
            try
            {
                // Create payment record
                Business.Payment payment = new Business.Payment
                {
                    BookingID = bookingId,
                    Amount = amount,
                    CardNumber = cardNumber,
                    CardHolderName = cardHolderName
                };

                Data.PaymentDB.AddPayment(payment);

                // Update booking status
                Business.Booking booking = Data.BookingDB.GetBookingById(bookingId);
                booking.DepositPaid = true;
                booking.Status = "Confirmed";
                Data.BookingDB.UpdateBooking(booking);

                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error processing payment: {ex.Message}";
            }
        }

        private string GenerateReferenceNumber()
        {
            return $"REF{DateTime.Now:yyyyMMdd}{new Random().Next(100, 999)}";
        }

        public string GetSeasonForDate(DateTime date)
        {
            if (date.Month == 12)
            {
                if (date.Day <= 7) return "Low Season";
                if (date.Day <= 15) return "Mid Season";
                return "High Season";
            }
            return "Standard";
        }
    }
}