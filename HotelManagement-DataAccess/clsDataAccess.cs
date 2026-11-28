using System;

namespace HotelManagement_DataAccess
{
    static class clsDataAccessSettings
    {
        public static string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["HotelDb"].ConnectionString;
    }
}
