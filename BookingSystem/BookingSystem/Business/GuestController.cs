using System;
using System.Collections.Generic;

namespace PhumlaKamnandiHotel.Business
{
    public class GuestController
    {
        public List<Business.Guest> GetAllGuests()
        {
            return Data.GuestDB.GetAllGuests();
        }

        public Business.Guest GetGuestById(int guestId)
        {
            return Data.GuestDB.GetGuestById(guestId);
        }

        public List<Business.Guest> SearchGuests(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllGuests();
            }
            return Data.GuestDB.SearchGuests(searchTerm);
        }

        public string AddGuest(string firstName, string lastName, string address, string city,
                              string postalCode, string phone, string email, out int guestId)
        {
            guestId = 0;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(firstName))
                return "First name is required.";

            if (string.IsNullOrWhiteSpace(lastName))
                return "Last name is required.";

            if (string.IsNullOrWhiteSpace(address))
                return "Address is required.";

            if (string.IsNullOrWhiteSpace(city))
                return "City is required.";

            if (string.IsNullOrWhiteSpace(postalCode))
                return "Postal code is required.";

            try 
            {
                Business.Guest guest = new Business.Guest
                {
                    FirstName = firstName.Trim(),
                    LastName = lastName.Trim(),
                    Address = address.Trim(),
                    City = city.Trim(),
                    PostalCode = postalCode.Trim(),
                    Phone = phone?.Trim(),
                    Email = email?.Trim()
                };

                guestId = Data.GuestDB.AddGuest(guest);
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error adding guest: {ex.Message}";
            }
        }

        public string UpdateGuest(Business.Guest guest)
        {
            if (guest == null)
                return "Guest object is null.";

            // Validate required fields
            if (string.IsNullOrWhiteSpace(guest.FirstName))
                return "First name is required.";

            if (string.IsNullOrWhiteSpace(guest.LastName))
                return "Last name is required.";

            try
            {
                Data.GuestDB.UpdateGuest(guest);
                return null; // Success
            }
            catch (Exception ex)
            {
                return $"Error updating guest: {ex.Message}";
            }
        }
    }
}