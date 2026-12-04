using System;
using System.Data;
using HotelManagement_DataAccess;

namespace HotelManagement_BusinessLayer
{
    public class clsInvoice
    {
      
        public int InvoiceID { get; private set; }
        public int ReservationID { get; set; }
        public string ClientName { get; private set; }
        public int RoomNumber { get; private set; }
        public string RoomType { get; private set; }
        public decimal PricePerNight { get; private set; }
        public DateTime CheckIn { get; private set; }
        public DateTime CheckOut { get; private set; }
        public int Nights { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string ErrorMessage { get; private set; }

        public static clsInvoice PrepareFromReservation(int reservationID)
        {
            DataTable dt = clsInvoicesData.GetReservationForInvoice(reservationID);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            clsInvoice inv = new clsInvoice();
            inv.ReservationID = reservationID;
            inv.ClientName = row["ClientName"].ToString();
            inv.RoomNumber = Convert.ToInt32(row["RoomNumber"]);
            inv.RoomType = row["RoomType"].ToString();
            inv.PricePerNight = Convert.ToDecimal(row["PricePerNight"]);
            inv.CheckIn = Convert.ToDateTime(row["CheckIn"]);
            inv.CheckOut = Convert.ToDateTime(row["CheckOut"]);

            inv.Nights = (inv.CheckOut.Date - inv.CheckIn.Date).Days;
            if (inv.Nights < 1) inv.Nights = 1;
            inv.TotalAmount = inv.Nights * inv.PricePerNight;
            return inv;
        }
        public static clsInvoice FindByReservation(int reservationID)
        {
            clsInvoice inv = PrepareFromReservation(reservationID);
            if (inv == null) return null;

            DataTable dt = clsInvoicesData.GetInvoiceByReservation(reservationID);
            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            inv.InvoiceID = Convert.ToInt32(row["InvoiceID"]);
            inv.Nights = Convert.ToInt32(row["Nights"]);
            inv.PricePerNight = Convert.ToDecimal(row["PricePerNight"]);
            inv.TotalAmount = Convert.ToDecimal(row["TotalAmount"]);
            return inv;
        }
        public bool Save()
        {
            if (ReservationID <= 0)
            {
                ErrorMessage = "Invalid reservation.";
                return false;
            }

            int newID = clsInvoicesData.AddNewInvoice(ReservationID, Nights, PricePerNight, TotalAmount);
            if (newID == -1)
            {
                ErrorMessage = "Could not save the invoice. It may already exist for this reservation.";
                return false;
            }

            InvoiceID = newID;
            return true;
        }
    }
}
