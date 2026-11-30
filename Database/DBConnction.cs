using System.Configuration;
using System.Data.SqlClient;

namespace Empower_Her_1.Database
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings[
                    "EmpowerHerConnection"
                ].ConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}