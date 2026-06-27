using System;
using System.Collections.Generic;
using System.Data;

namespace PhumlaKamnandiHotel.Business
{
    public class ReportController
    {
        public DataTable GenerateOccupancyReport(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Date", typeof(DateTime));
            dt.Columns.Add("Day", typeof(string));
            dt.Columns.Add("Occupied Rooms", typeof(int));
            dt.Columns.Add("Available Rooms", typeof(int));
            dt.Columns.Add("Total Rooms", typeof(int));
            dt.Columns.Add("Occupancy %", typeof(decimal));
            dt.Columns.Add("Season", typeof(string));
            dt.Columns.Add("Rate", typeof(decimal));

            int totalRooms = Data.RoomDB.GetAllRooms().Count;
            DateTime currentDate = startDate;

            while (currentDate <= endDate)
            {
                int occupiedRooms = Data.BookingDB.GetOccupancyForDate(currentDate);
                int availableRooms = totalRooms - occupiedRooms;
                decimal occupancyPercent = totalRooms > 0 ? (decimal)occupiedRooms / totalRooms * 100 : 0;
                decimal rate = Data.RoomDB.GetRateForDate(currentDate);
                string season = GetSeasonForDate(currentDate);

                dt.Rows.Add(
                    currentDate,
                    currentDate.ToString("dddd"),
                    occupiedRooms,
                    availableRooms,
                    totalRooms,
                    Math.Round(occupancyPercent, 2),
                    season,
                    rate
                );

                currentDate = currentDate.AddDays(1);
            }

            return dt;
        }

        public DataTable GenerateGuestBookingsReport()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Guest Name", typeof(string));
            dt.Columns.Add("Phone", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("Reference", typeof(string));
            dt.Columns.Add("Check-In", typeof(DateTime));
            dt.Columns.Add("Check-Out", typeof(DateTime));
            dt.Columns.Add("Nights", typeof(int));
            dt.Columns.Add("Room", typeof(string));
            dt.Columns.Add("Total Amount", typeof(decimal));
            dt.Columns.Add("Status", typeof(string));

            List<Business.Booking> bookings = Data.BookingDB.GetAllBookings();

            foreach (var booking in bookings)
            {
                if (booking.Status != "Cancelled")
                {
                    dt.Rows.Add(
                        booking.Guest.FullName,
                        booking.Guest.Phone,
                        booking.Guest.Email,
                        booking.ReferenceNumber,
                        booking.CheckInDate,
                        booking.CheckOutDate,
                        booking.NumberOfNights,
                        booking.Room.RoomNumber,
                        booking.TotalAmount,
                        booking.StatusDisplay
                    );
                }
            }

            return dt;
        }

        public DataTable GenerateRevenueReport(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Month", typeof(string));
            dt.Columns.Add("Total Bookings", typeof(int));
            dt.Columns.Add("Confirmed Bookings", typeof(int));
            dt.Columns.Add("Total Revenue", typeof(decimal));
            dt.Columns.Add("Deposits Collected", typeof(decimal));
            dt.Columns.Add("Outstanding Balance", typeof(decimal));

            List<Business.Booking> bookings = Data.BookingDB.GetAllBookings();
            Dictionary<string, RevenueData> monthlyData = new Dictionary<string, RevenueData>();

            foreach (var booking in bookings)
            {
                if (booking.CheckInDate >= startDate && booking.CheckInDate <= endDate && booking.Status != "Cancelled")
                {
                    string monthKey = booking.CheckInDate.ToString("yyyy-MM");

                    if (!monthlyData.ContainsKey(monthKey))
                    {
                        monthlyData[monthKey] = new RevenueData();
                    }

                    monthlyData[monthKey].TotalBookings++;
                    if (booking.DepositPaid)
                    {
                        monthlyData[monthKey].ConfirmedBookings++;
                        monthlyData[monthKey].DepositsCollected += booking.DepositAmount;
                    }
                    monthlyData[monthKey].TotalRevenue += booking.TotalAmount;
                }
            }

            foreach (var kvp in monthlyData)
            {
                DateTime monthDate = DateTime.ParseExact(kvp.Key, "yyyy-MM", null);
                dt.Rows.Add(
                    monthDate.ToString("MMMM yyyy"),
                    kvp.Value.TotalBookings,
                    kvp.Value.ConfirmedBookings,
                    kvp.Value.TotalRevenue,
                    kvp.Value.DepositsCollected,
                    kvp.Value.TotalRevenue - kvp.Value.DepositsCollected
                );
            }

            return dt;
        }

        private string GetSeasonForDate(DateTime date)
        {
            if (date.Month == 12)
            {
                if (date.Day <= 7) return "Low Season";
                if (date.Day <= 15) return "Mid Season";
                return "High Season";
            }
            return "Standard";
        }

        private class RevenueData
        {
            public int TotalBookings { get; set; }
            public int ConfirmedBookings { get; set; }
            public decimal TotalRevenue { get; set; }
            public decimal DepositsCollected { get; set; }
        }
    }
}