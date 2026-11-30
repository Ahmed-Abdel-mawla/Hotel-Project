using System;
using System.Data;
using HotelManagement_DataAccess;

namespace HotelManagement_BusinessLayer
{
    public class clsRoom
    {
        public int RoomID { get; private set; }
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; }

        public clsRoom()
        {
            RoomID = -1;
            RoomNumber = 0;
            RoomType = string.Empty;
            PricePerNight = 0;
            IsAvailable = true;
        }

        public static DataTable GetAllRooms()
        {
            return clsRoomsData.GetAllRooms();
        }
        public static bool DeleteRoom(int RoomID)
        {
            return clsRoomsData.DeleteRoom(RoomID);
        }
        public void Save()
        {
            if (RoomID != -1)
                throw new InvalidOperationException("This room was already added. Updating is not implemented yet.");

            if (RoomNumber <= 0)
                throw new ArgumentException("Room number must be greater than zero.");

            if (string.IsNullOrWhiteSpace(RoomType) || RoomType.Length > 50)
                throw new ArgumentException("Room type is required (max 50 characters).");

            if (PricePerNight <= 0)
                throw new ArgumentException("Price per night must be greater than zero.");

            RoomID = clsRoomsData.AddNewRoom(RoomNumber, RoomType, PricePerNight, IsAvailable);
        }
    }
}
