using System.Data;
using System.Data.SqlClient;

namespace Upskill.Api.Infrastructure.Data
{
    public class DapperContext
    {
        private readonly string _connectionString;

        public DapperContext(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")
                ?? throw new ArgumentNullException("Connection string 'Default' not found.");
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }
}
