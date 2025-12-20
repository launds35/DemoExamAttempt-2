using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExamAttempt_2
{
    internal class Db
    {
        private static readonly string _connectionString = 
            "server=localhost\\SQLEXPRESS;Database=at2;Trusted_connection=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
