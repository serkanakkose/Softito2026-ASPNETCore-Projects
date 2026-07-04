using Microsoft.Data.SqlClient;

namespace EczaneApi.Data
{
    public class DapperContext
    {
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Default connection string not found");
        }

        public SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public string ConnectionString => _connectionString;
    }
}
