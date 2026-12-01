using System;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement_DataAccess
{
    public class clsRoomsData
    {
        public static DataTable GetAllRooms()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Rooms_tb";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Could not load the rooms. SQL error number: " + ex.Number, ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static int AddNewRoom(int RoomNumber, string RoomType, decimal PricePerNight, bool IsAvailable)
        {
            int newRoomID = -1;
            string query = @"INSERT INTO Rooms_tb (RoomNumber, RoomType, PricePerNight, IsAvailable)
                             VALUES (@RoomNumber, @RoomType, @PricePerNight, @IsAvailable);
                             SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RoomNumber", RoomNumber);
            command.Parameters.AddWithValue("@RoomType", RoomType);
            command.Parameters.AddWithValue("@PricePerNight", PricePerNight);
            command.Parameters.AddWithValue("@IsAvailable", IsAvailable);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    newRoomID = insertedID;
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Could not save the room. SQL error number: " + ex.Number, ex);
            }
            finally
            {
                connection.Close();
            }
            return newRoomID;
        }

        public static bool DeleteRoom(int RoomID)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM Rooms_tb WHERE RoomID = @RoomID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RoomID", RoomID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    throw new ApplicationException("This room is linked to reservations and cannot be deleted.", ex);
                throw new ApplicationException("Could not delete the room. SQL error number: " + ex.Number, ex);
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }
        public static bool GetRoomByID(int RoomID, ref int RoomNumber, ref string RoomType, ref decimal PricePerNight, ref bool IsAvailable)
        {
            bool isFound = false;
            string query = "SELECT * FROM Rooms_tb WHERE RoomID = @RoomID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RoomID", RoomID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    RoomNumber = (int)reader["RoomNumber"];
                    RoomType = (string)reader["RoomType"];
                    PricePerNight = (decimal)reader["PricePerNight"];
                    IsAvailable = (bool)reader["IsAvailable"];
                }
                reader.Close();
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Could not load the room. SQL error number: " + ex.Number, ex);
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool UpdateRoom(int RoomID, int RoomNumber, string RoomType, decimal PricePerNight, bool IsAvailable)
        {
            int rowsAffected = 0;
            string query = @"UPDATE Rooms_tb
                     SET RoomNumber = @RoomNumber,
                         RoomType = @RoomType,
                         PricePerNight = @PricePerNight,
                         IsAvailable = @IsAvailable
                     WHERE RoomID = @RoomID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RoomID", RoomID);
            command.Parameters.AddWithValue("@RoomNumber", RoomNumber);
            command.Parameters.AddWithValue("@RoomType", RoomType);
            command.Parameters.AddWithValue("@PricePerNight", PricePerNight);
            command.Parameters.AddWithValue("@IsAvailable", IsAvailable);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Could not update the room. SQL error number: " + ex.Number, ex);
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }

    }
}