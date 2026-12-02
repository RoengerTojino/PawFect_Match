using System.Data.SqlClient;

namespace PawFect_Match.Data
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            @"Data Source=.\\SQLEXPRESS;
              Initial Catalog=DB_PawfectMatch;
              Integrated Security=True;
              TrustServerCertificate=True;";

        private static readonly string masterConnectionString =
            @"Data Source=.\\SQLEXPRESS;
              Initial Catalog=master;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static SqlConnection GetMasterConnection()
        {
            return new SqlConnection(masterConnectionString);
        }
    }
}