using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement_DataAccess
{
    public class clsInvoicesData
    {
        public static DataTable GetReservationForInvoice(int reservationID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT r.ReservationID,
                c.ClientName,
                rm.RoomNumber,
                rm.RoomType,
                rm.PricePerNight,
                r.CheckInDateTime AS CheckIn,
                r.CheckOutDateTime AS CheckOut
         FROM Reservation_tb r
         INNER JOIN Client_tb c ON r.ClientID = c.ClientID
         INNER JOIN Rooms_tb rm ON r.RoomID = rm.RoomID
         WHERE r.ReservationID = @ReservationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReservationID", reservationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                dt.Load(reader);
                reader.Close();
            }
            catch (Exception)
            {
                // returns an empty table
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewInvoice(int reservationID, int nights, decimal pricePerNight, decimal totalAmount)
        {
            int invoiceID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Invoice_tb (ReservationID, Nights, PricePerNight, TotalAmount)
                     VALUES (@ReservationID, @Nights, @PricePerNight, @TotalAmount);
                     SELECT CAST(SCOPE_IDENTITY() AS int);";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReservationID", reservationID);
            command.Parameters.AddWithValue("@Nights", nights);
            command.Parameters.AddWithValue("@PricePerNight", pricePerNight);
            command.Parameters.AddWithValue("@TotalAmount", totalAmount);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    invoiceID = insertedID;
                }
            }
            catch (Exception)
            {
                invoiceID = -1;
            }
            finally
            {
                connection.Close();
            }

            return invoiceID;
        }

        public static DataTable GetInvoiceByReservation(int reservationID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"SELECT InvoiceID, Nights, PricePerNight, TotalAmount, IssueDate
                     FROM Invoice_tb WHERE ReservationID = @ReservationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReservationID", reservationID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                dt.Load(reader);
                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

    }
}
