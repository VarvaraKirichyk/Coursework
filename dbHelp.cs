using System.Data.SqlClient;

namespace Animal
{
    class dbHelp
    {
        private static string conn =
            @"Data Source=.;Initial Catalog=AnimalCatalog;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(conn);
        }
    }
}