using System;
using System.Data;
using HotelManagement_DataAccess;
using System.Data.SqlClient;

namespace HotelManagement_BusinessLayer
{
    public class clsClient
    {
        public int ClientID { get; private set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientCountry { get; set; }

        public clsClient()
        {
            ClientID = -1;
            ClientName = string.Empty;
            ClientPhone = string.Empty;
            ClientCountry = string.Empty;
        }

        public static DataTable GetAllClients()
        {
            return clsClientsData.GetAllClients();
        }
        public static bool DeleteClient(int ClientID)
        {
            return clsClientsData.DeleteClient(ClientID);
        }
        public void Save()
        {
            if (ClientID != -1)
                throw new InvalidOperationException(
                    "This client was already added. Updating is not implemented yet.");

            int newClientID = clsClientsData.AddNewClient(
                ClientName, ClientPhone, ClientCountry);

            // Assign only after the DAL returns the generated ID successfully.
            ClientID = newClientID;
        }
    }
}
