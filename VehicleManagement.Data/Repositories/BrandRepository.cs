using Npgsql;
using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Enums;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Interfaces;
using VehicleManagement.Data.Connection;

namespace VehicleManagement.Data.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly DbConnectionFactory _factory;

        public BrandRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<Brand> AddAsync(Brand brand)
        {
            const string query = "INSERT INTO brand (name) VALUES (@name) RETURNING id, name;";

            try
            {
                await using var connection = _factory.CreateConnection();
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("name", brand.Name);

                await using var reader = await command.ExecuteReaderAsync();
                await reader.ReadAsync();

                return MapReaderToBrand(reader);
            }
            catch (PostgresException exception)
            {
                throw MapPostgresExceptionToBusinessException(exception);
            }
        }

        public async Task<bool> UpdateAsync(Brand brand)
        {
            const string query = "UPDATE brand SET name = @name WHERE id = @id;";

            try
            {
                await using var connection = _factory.CreateConnection();
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("name", brand.Name);
                command.Parameters.AddWithValue("id", brand.Id);

                return await command.ExecuteNonQueryAsync() > 0;
            }
            catch (PostgresException exception)
            {
                throw MapPostgresExceptionToBusinessException(exception);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string query = "DELETE FROM brand WHERE id = @id;";

            try
            {
                await using var connection = _factory.CreateConnection();
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("id", id);

                return await command.ExecuteNonQueryAsync() > 0;
            }
            catch (PostgresException exception)
            {
                throw MapPostgresExceptionToBusinessException(exception);
            }
        }

        public async Task<Brand?> GetByIdAsync(int id)
        {
            const string query = "SELECT id, name FROM brand WHERE id = @id;";
            await using var connection = _factory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("id", id);

            await using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync() ? MapReaderToBrand(reader) : null;
        }

        public async Task<IReadOnlyList<Brand>> GetAllAsync()
        {
            const string query = "SELECT id, name FROM brand ORDER BY name;";
            var brands = new List<Brand>();

            await using var connection = _factory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(query, connection);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                brands.Add(MapReaderToBrand(reader));
            }

            return brands;
        }

        private static Brand MapReaderToBrand(NpgsqlDataReader reader)
        {
            return new Brand
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name"))
            };
        }

        private static BusinessException MapPostgresExceptionToBusinessException(PostgresException exception)
        {
            var (code, message) = exception.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => (BusinessErrorCode.BrandNameDuplicate, "A brand with this name already exists."),
                PostgresErrorCodes.NotNullViolation or PostgresErrorCodes.CheckViolation => (BusinessErrorCode.BrandNameRequired, "Brand name is required."),
                PostgresErrorCodes.ForeignKeyViolation => (BusinessErrorCode.BrandInUse, "This brand is linked to vehicles and cannot be deleted."),
                PostgresErrorCodes.StringDataRightTruncation => (BusinessErrorCode.BrandNameTooLong, "Brand name is too long (maximum 100 characters)."),
                _ => (BusinessErrorCode.Unknown, "A database error occurred. Please try again."),
            };

            return new BusinessException(code, message, exception);
        }
    }
}
