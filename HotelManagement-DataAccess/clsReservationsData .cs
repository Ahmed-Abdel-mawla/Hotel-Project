using System;
using System.Windows;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement_DataAccess
{
    public class clsReservationsData
    {
        public static bool IsRoomAvailable(int roomID, DateTime checkIn, DateTime checkOut, int excludeReservationID = -1)
        {
            bool isAvailable = true;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT COUNT(*) FROM Reservation_tb
                     WHERE RoomID = @RoomID
                     AND ReservationID <> @ExcludeID
                     AND @CheckIn < CheckOutDateTime
                     AND @CheckOut > CheckInDateTime";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RoomID", roomID);
            command.Parameters.AddWithValue("@ExcludeID", excludeReservationID);
            command.Parameters.AddWithValue("@CheckIn", checkIn);
            command.Parameters.AddWithValue("@CheckOut", checkOut);

            try
            {
                connection.Open();
                int count = (int)command.ExecuteScalar();
                isAvailable = (count == 0);
            }
            catch (Exception ex)
            {

                isAvailable = false;
            }
            finally
            {
                connection.Close();
            }

            return isAvailable;
        }
        public static int AddNewReservation(int clientID, int roomID, DateTime checkIn, DateTime checkOut)
        {
            int reservationID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Reservation_tb (ClientID, RoomID, CheckInDateTime, CheckOutDateTime)
                     VALUES (@ClientID, @RoomID, @CheckIn, @CheckOut);
                     SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClientID", clientID);
            command.Parameters.AddWithValue("@RoomID", roomID);
            command.Parameters.AddWithValue("@CheckIn", checkIn);
            command.Parameters.AddWithValue("@CheckOut", checkOut);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    reservationID = insertedID;
                }
            }
            catch (Exception)
            {
                reservationID = -1;
            }
            finally
            {
                connection.Close();
            }

            return reservationID;
        }
        public static DataTable GetAllReservations()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT r.ReservationID,
                            c.ClientName,
                            rm.RoomNumber,
                            rm.RoomType,
                            r.CheckInDateTime,
                            r.CheckOutDateTime
                     FROM Reservation_tb r
                     INNER JOIN Client_tb c ON r.ClientID = c.ClientID
                     INNER JOIN Rooms_tb rm ON r.RoomID = rm.RoomID
                     ORDER BY r.CheckInDateTime DESC";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

               
                    dt.Load(reader);
                

                reader.Close();
            }
            catch (Exception )
            {
                
                // nothing: returns an empty table
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
        public static bool DeleteReservation(int reservationID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "DELETE FROM Reservation_tb WHERE ReservationID = @ReservationID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReservationID", reservationID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
              
                rowsAffected = 0;
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
    }
}
