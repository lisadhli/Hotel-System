/*
 * Group Number: 13
 * S'nenhlanhla Marolen: MRLSNE001
 * Lisa Dhliwayo:  DHLLIS001
 * Bruno Mokgomole: MKGBRU001
 * Zekhethelo Dlamini:  DLMZEK001

*/


using PhumlaKamnandiHotel.Business;
using System;

namespace PhumlaKamnandiHotel.Business
{
    public class Booking
    {
        public int BookingID { get; set; }
        public string ReferenceNumber { get; set; }
        public int GuestID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DepositAmount { get; set; }
        public bool DepositPaid { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public Guest Guest { get; set; }
        public Room Room { get; set; }

        public int NumberOfNights => (CheckOutDate - CheckInDate).Days;
        public string StatusDisplay => DepositPaid ? "Confirmed" : "Unconfirmed";
        public decimal BalanceOutstanding => TotalAmount - DepositAmount;

        public Booking()
        {
            Status = "Unconfirmed";
            DepositPaid = false;
            CreatedDate = DateTime.Now;
            ReferenceNumber = GenerateReferenceNumber();
        }

        public Booking(int guestId, int roomId, DateTime checkIn, DateTime checkOut,
                       int numGuests, decimal total, decimal deposit)
        {
            GuestID = guestId;
            RoomID = roomId;
            CheckInDate = checkIn;
            CheckOutDate = checkOut;
            NumberOfGuests = numGuests;
            TotalAmount = total;
            DepositAmount = deposit;
            Status = "Unconfirmed";
            DepositPaid = false;
            CreatedDate = DateTime.Now;
            ReferenceNumber = GenerateReferenceNumber();
        }

        private string GenerateReferenceNumber()
        {
            return $"REF{DateTime.Now:yyyyMMdd}{new Random().Next(100, 999)}";
        }

        public override string ToString()
        {
            return $"{ReferenceNumber} - {CheckInDate:dd/MM/yyyy} to {CheckOutDate:dd/MM/yyyy}";
        }
    }
}
