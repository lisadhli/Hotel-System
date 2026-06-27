using System;

namespace PhumlaKamnandiHotel.Business
{
    public class SeasonRate
    {
        public int RateID { get; set; }
        public string Season { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal RatePerNight { get; set; }
        public int Year { get; set; }

        public SeasonRate()
        {
        }

        public SeasonRate(string season, DateTime start, DateTime end, decimal rate, int year)
        {
            Season = season;
            StartDate = start;
            EndDate = end;
            RatePerNight = rate;
            Year = year;
        }

        public bool IsDateInSeason(DateTime date)
        {
            return date >= StartDate && date <= EndDate;
        }

        public override string ToString()
        {
            return $"{Season} (R{RatePerNight:N2}/night)";
        }
    }
}