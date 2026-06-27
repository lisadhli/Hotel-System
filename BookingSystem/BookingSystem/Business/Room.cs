using System;

namespace PhumlaKamnandiHotel.Business
{
    public class Room
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        public string Status { get; set; }

        public Room()
        {
            RoomType = "Standard";
            Status = "Available";
        }

        public Room(int id, string roomNumber, string roomType, string status)
        {
            RoomID = id;
            RoomNumber = roomNumber;
            RoomType = roomType;
            Status = status;
        }

        public override string ToString()
        {
            return $"Room {RoomNumber} ({RoomType})";
        }
    }
}
