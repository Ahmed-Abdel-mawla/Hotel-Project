using HotelManagement_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement_BusinessLayer
{
    public class clsReservation
    {
        public int ReservationID { get; set; }
        public int ClientID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDateTime { get; set; }
        public DateTime CheckOutDateTime { get; set; }
        public string ErrorMessage { get; private set; }

        public clsReservation()
        {
            ReservationID = -1;
            ClientID = -1;
            RoomID = -1;
            CheckInDateTime = DateTime.Now;
            CheckOutDateTime = DateTime.Now.AddDays(1);
            ErrorMessage = "";
        }
        public static DataTable GetAllReservations()
        {
            return clsReservationsData.GetAllReservations();
        }

        public static bool DeleteReservation(int reservationID)
        {
            return clsReservationsData.DeleteReservation(reservationID);
        }
        private bool _Validate()
        {
            if (ClientID <= 0)
            {
                ErrorMessage = "Please select a client.";
                return false;
            }

            if (RoomID <= 0)
            {
                ErrorMessage = "Please select a room.";
                return false;
            }

            if (CheckOutDateTime <= CheckInDateTime)
            {
                ErrorMessage = "Check-out must be after check-in.";
                return false;
            }

            if (!clsReservationsData.IsRoomAvailable(RoomID, CheckInDateTime, CheckOutDateTime))
            {
                ErrorMessage = "This room is already reserved in the selected period.";
                return false;
            }

            return true;
        }
        public bool Save()
        {
            if (!_Validate())
                return false;

            ReservationID = clsReservationsData.AddNewReservation(ClientID, RoomID, CheckInDateTime, CheckOutDateTime);

            if (ReservationID == -1)
            {
                ErrorMessage = "Failed to save the reservation.";
                return false;
            }

            return true;
        }
    }
}
