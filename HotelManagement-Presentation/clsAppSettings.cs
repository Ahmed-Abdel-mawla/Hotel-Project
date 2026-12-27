
using System;
using Microsoft.Win32;


namespace WindowsFormsApp1
{
    public class clsAppSettings
    {

        private const string KeyPath = @"Software\HotelManager";

        public static void SaveLastUsername(string username)
        {
            RegistryKey key = Registry.CurrentUser.CreateSubKey(KeyPath);

            try
            {
                key.SetValue("LastUsername", username, RegistryValueKind.String);
            }
            finally
            {
                key.Close();
            }
        }

        public static string GetLastUsername()
        {
            RegistryKey key = Registry.CurrentUser.OpenSubKey(KeyPath);

            if (key == null)
            {
                return "";
            }

            try
            {
                object value = key.GetValue("LastUsername", "");
                return value == null ? "" : value.ToString();
            }
            finally
            {
                key.Close();
            }
        }
    }
}
