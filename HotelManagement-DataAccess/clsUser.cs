using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement_DataAccess
{
    public static class clsUser
    {

        public static class clsUsersData
        {
            public static DataTable GetUserByUsername(string username)
            {
                DataTable dt = new DataTable();

                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
                string query = @"SELECT UserID, Username, PasswordHash, PasswordSalt, IsActive
                             FROM Users_tb
                             WHERE Username = @Username;";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    try
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                    finally
                    {
                        reader.Close();
                    }
                }
                catch (SqlException ex)
                {
                    throw new InvalidOperationException("Database error " + ex.Number + " while reading the user.", ex);
                }
                finally
                {
                    connection.Close();
                }

                return dt;
            }

            public static int CountUsers()
            {
                int count = 0;

                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
                string query = "SELECT COUNT(*) FROM Users_tb;";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    count = Convert.ToInt32(command.ExecuteScalar());
                }
                catch (SqlException ex)
                {
                    throw new InvalidOperationException("Database error " + ex.Number + " while counting users.", ex);
                }
                finally
                {
                    connection.Close();
                }

                return count;
            }

            public static int AddNewUser(string username, string passwordHash, string passwordSalt, bool isActive)
            {
                int userID = -1;

                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
                string query = @"INSERT INTO Users_tb (Username, PasswordHash, PasswordSalt, IsActive, CreatedAt)
                             VALUES (@Username, @PasswordHash, @PasswordSalt, @IsActive, GETDATE());
                             SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                command.Parameters.AddWithValue("@PasswordSalt", passwordSalt);
                command.Parameters.AddWithValue("@IsActive", isActive);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        userID = Convert.ToInt32(result);
                    }
                }
                catch (SqlException ex)
                {
                    throw new InvalidOperationException("Database error " + ex.Number + " while adding the user.", ex);
                }
                finally
                {
                    connection.Close();
                }

                return userID;
            }

        }
    }
}
