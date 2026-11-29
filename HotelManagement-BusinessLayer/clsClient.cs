using System;
using System.Data;
using HotelManagement_DataAccess;
using System.Data.SqlClient;

namespace HotelManagement_BusinessLayer
{
    public class clsClient
    {
        private enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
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
            _Mode = enMode.AddNew;
        }
        private clsClient(int clientID, string name, string phone, string country)
        {
            ClientID = clientID;
            ClientName = name;
            ClientPhone = phone;
            ClientCountry = country;
            _Mode = enMode.Update;
        }
        public static DataTable GetAllClients()
        {
            return clsClientsData.GetAllClients();
        }
        public static bool DeleteClient(int ClientID)
        {
            return clsClientsData.DeleteClient(ClientID);
        }
        public static clsClient Find(int ClientID)
        {
            string name = "", phone = "", country = "";
            if (clsClientsData.GetClientByID(ClientID, ref name, ref phone, ref country))
                return new clsClient(ClientID, name, phone, country);
            return null;
        }
        public void Save()
        {
            if (_Mode == enMode.AddNew)
            {
                ClientID = clsClientsData.AddNewClient(ClientName, ClientPhone, ClientCountry);
                _Mode = enMode.Update;
            }
            else
            {
                if (!clsClientsData.UpdateClient(ClientID, ClientName, ClientPhone, ClientCountry))
                    throw new InvalidOperationException("The client was not updated. It may have been deleted.");
            }
        }
    }
}
