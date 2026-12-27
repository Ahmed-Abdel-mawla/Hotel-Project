using HotelManagement_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HotelManagement_DataAccess.clsUser;

namespace HotelManagement_BusinessLayer
{
    public class clsUser
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int UserID { get; private set; }
        public string Username { get; set; }
        public string PasswordHash { get; private set; }
        public string PasswordSalt { get; private set; }
        public bool IsActive { get; set; }

        public string ErrorMessage { get; private set; }

        public clsUser()
        {
            this.UserID = -1;
            this.Username = "";
            this.PasswordHash = "";
            this.PasswordSalt = "";
            this.IsActive = true;
            this.ErrorMessage = "";
            this.Mode = enMode.AddNew;
        }

        private clsUser(int userID, string username, string passwordHash, string passwordSalt, bool isActive)
        {
            this.UserID = userID;
            this.Username = username;
            this.PasswordHash = passwordHash;
            this.PasswordSalt = passwordSalt;
            this.IsActive = isActive;
            this.ErrorMessage = "";
            this.Mode = enMode.Update;
        }

        public static clsUser Find(string username)
        {
            DataTable dt = clsUsersData.GetUserByUsername(username);

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];

            return new clsUser(
                Convert.ToInt32(row["UserID"]),
                row["Username"].ToString(),
                row["PasswordHash"].ToString(),
                row["PasswordSalt"].ToString(),
                Convert.ToBoolean(row["IsActive"]));
        }

        public bool SetPassword(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
            {
                ErrorMessage = "Password must be at least 6 characters.";
                return false;
            }

            this.PasswordSalt = clsPasswordHasher.GenerateSalt();
            this.PasswordHash = clsPasswordHasher.HashPassword(plainPassword, this.PasswordSalt);
            return true;
        }

        public bool CheckPassword(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                return false;
            }

            return clsPasswordHasher.VerifyPassword(plainPassword, this.PasswordHash, this.PasswordSalt);
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(this.Username))
            {
                ErrorMessage = "Username is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(this.PasswordHash) || string.IsNullOrWhiteSpace(this.PasswordSalt))
            {
                ErrorMessage = "Password is not set.";
                return false;
            }

            return true;
        }

        public bool Save()
        {
            if (!Validate())
            {
                return false;
            }

            switch (this.Mode)
            {
                case enMode.AddNew:
                    this.UserID = clsUsersData.AddNewUser(this.Username, this.PasswordHash, this.PasswordSalt, this.IsActive);

                    if (this.UserID == -1)
                    {
                        ErrorMessage = "Could not save the user.";
                        return false;
                    }

                    this.Mode = enMode.Update;
                    return true;

                default:
                    ErrorMessage = "Update is not supported yet.";
                    return false;
            }
        }

        public static int CountUsers()
        {
            return clsUsersData.CountUsers();

        }
    }
}