using System;

namespace PhumlaKamnandiHotel.Business
{
    public class Guest
    {
        public int GuestID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public string FullAddress => $"{Address}, {City}, {PostalCode}";

        public Guest()
        {
            CreatedDate = DateTime.Now;
        }

        public Guest(int id, string firstName, string lastName, string address,
                     string city, string postalCode, string phone, string email)
        {
            GuestID = id;
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            City = city;
            PostalCode = postalCode;
            Phone = phone;
            Email = email;
            CreatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{FullName} - {Phone}";
        }
    }
}