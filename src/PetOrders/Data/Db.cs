using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PetOrders
{
    public static class Db
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["PetOrdersConnection"].ConnectionString;

        public static void TestConnection()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
            }
        }
    }
}
