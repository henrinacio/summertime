using Npgsql;

namespace VehicleManagement.Data.Connection
{
    public class DbConnectionFactory
    {
        private readonly NpgsqlDataSource _dataSource;

        public DbConnectionFactory(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            }

            _dataSource = NpgsqlDataSource.Create(connectionString);
        }

        public NpgsqlConnection CreateConnection()
        {
            return _dataSource.CreateConnection();
        }
    }
}
