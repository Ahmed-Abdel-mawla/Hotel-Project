using System;
using System.Data;
using HotelManagement_DataAccess;

namespace HotelManagement_BusinessLayer
{
    public class clsRoom
    {
        private enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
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
        private clsRoom(int roomID, int roomNumber, string roomType, decimal price, bool isAvailable)
        {
            RoomID = roomID;
            RoomNumber = roomNumber;
            RoomType = roomType;
            PricePerNight = price;
            IsAvailable = isAvailable;
            _Mode = enMode.Update;
        }
        public static DataTable GetAllRooms()
        {
            return clsRoomsData.GetAllRooms();
        }
        public static bool DeleteRoom(int RoomID)
        {
            return clsRoomsData.DeleteRoom(RoomID);
        }
        public static clsRoom Find(int RoomID)
        {
            int number = 0;
            string type = "";
            decimal price = 0;
            bool available = true;
            if (clsRoomsData.GetRoomByID(RoomID, ref number, ref type, ref price, ref available))
                return new clsRoom(RoomID, number, type, price, available);
            return null;
        }
        private void Validate()
        {
            if (RoomNumber <= 0)
                throw new ArgumentException("Room number must be greater than zero.");
            if (string.IsNullOrWhiteSpace(RoomType) || RoomType.Length > 50)
                throw new ArgumentException("Room type is required (max 50 characters).");
            if (PricePerNight <= 0)
                throw new ArgumentException("Price per night must be greater than zero.");
        }
        public void Save()
        {
            Validate();
            if (_Mode == enMode.AddNew)
            {
                RoomID = clsRoomsData.AddNewRoom(RoomNumber, RoomType, PricePerNight, IsAvailable);
                _Mode = enMode.Update;
            }
            else
            {
                if (!clsRoomsData.UpdateRoom(RoomID, RoomNumber, RoomType, PricePerNight, IsAvailable))
                    throw new InvalidOperationException("The room was not updated. It may have been deleted.");
            }
        }
    }
}
