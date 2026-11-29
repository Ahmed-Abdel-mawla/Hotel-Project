using System;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement_DataAccess
{
    public class clsClientsData
    {
        public static int AddNewClient(string ClientName, string ClientPhone,
                                       string ClientCountry)
        {
            if (string.IsNullOrWhiteSpace(ClientName) || ClientName.Length > 50)
                throw new ArgumentException("Name is required, maximum 50 characters.", "ClientName");
            if (string.IsNullOrWhiteSpace(ClientPhone) || ClientPhone.Length > 20)
                throw new ArgumentException("Phone is required, maximum 50 characters.", "ClientPhone");
            if (string.IsNullOrWhiteSpace(ClientCountry) || ClientCountry.Length > 50)
                throw new ArgumentException("Country is required, maximum 50 characters.", "ClientCountry");

            SqlConnection connection = new SqlConnection();
            SqlCommand command = new SqlCommand();

            try
            {

                connection.ConnectionString = clsDataAccessSettings.ConnectionString;

                string query = @"INSERT INTO dbo.Client_tb (ClientName, ClientPhone, ClientCountry)
		                       VALUES (@ClientName, @ClientPhone, @ClientCountry);
		                       SELECT CAST(SCOPE_IDENTITY() AS int);";

                command.Connection = connection;
                command.CommandText = query;
                command.Parameters.Add("@ClientName", SqlDbType.NVarChar, 50).Value = ClientName;
                command.Parameters.Add("@ClientPhone", SqlDbType.NVarChar, 50).Value = ClientPhone;
                command.Parameters.Add("@ClientCountry", SqlDbType.NVarChar, 50).Value = ClientCountry;

                connection.Open();
                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException(
                        "No ClientID was returned. Check the database before trying again.");

                return (int)result;
            }
            catch (SqlException ex)
            {
                // Do not display the connection string or raw database error details.
                throw new InvalidOperationException(
                    "Could not confirm the save. SQL error number: "
                    + ex.Number +
                    ". Check the database before trying again.");
            }
            finally
            {
                command.Dispose();
                connection.Dispose();
            }
        }

        public static DataTable GetAllClients()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Client_tb";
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
                throw new ApplicationException("Could not load the clients. SQL error number: " + ex.Number, ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static bool DeleteClient(int ClientID)
        {
            int rowsAffected = 0;
            string query = "DELETE FROM Client_tb WHERE ClientID = @ClientID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClientID", ClientID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Could not delete the client. SQL error number: " + ex.Number, ex);
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }
    }
}
