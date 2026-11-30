using Npgsql;
using NpgsqlTypes;
using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Entities.Vehicles;
using VehicleManagement.Core.Enums;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Interfaces;
using VehicleManagement.Data.Connection;

namespace VehicleManagement.Data.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly DbConnectionFactory _factory;

        public VehicleRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<Vehicle> AddAsync(Vehicle vehicle)
        {
            const string query = @"
                INSERT INTO vehicle (brand_id, model, year, license_plate, type, doors, engine_capacity, load_capacity)
                VALUES (@brand_id, @model, @year, @license_plate, @type, @doors, @engine_capacity, @load_capacity)
                RETURNING id, license_plate;";

            try
            {
                await using var connection = _factory.CreateConnection();
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand(query, connection);
                AddVehicleParameters(command, vehicle);

                await using var reader = await command.ExecuteReaderAsync();
                await reader.ReadAsync();

                vehicle.Id = reader.GetInt32(reader.GetOrdinal("id"));
                vehicle.LicensePlate = reader.GetString(reader.GetOrdinal("license_plate"));

                return vehicle;
            }
            catch (PostgresException exception)
            {
                throw MapPostgresExceptionToBusinessException(exception);
            }
        }

        public async Task<bool> UpdateAsync(Vehicle vehicle)
        {
            const string query = @"
                UPDATE vehicle
                SET brand_id = @brand_id,
                    model = @model,
                    year = @year,
                    license_plate = @license_plate,
                    type = @type,
                    doors = @doors,
                    engine_capacity = @engine_capacity,
                    load_capacity = @load_capacity
                WHERE id = @id;";

            try
            {
                await using var connection = _factory.CreateConnection();
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand(query, connection);
                AddVehicleParameters(command, vehicle);
                command.Parameters.AddWithValue("id", vehicle.Id);

                return await command.ExecuteNonQueryAsync() > 0;
            }
            catch (PostgresException exception)
            {
                throw MapPostgresExceptionToBusinessException(exception);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string query = "DELETE FROM vehicle WHERE id = @id;";

            await using var connection = _factory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }

        public async Task<Vehicle?> GetByIdAsync(int id)
        {
            const string query = @"
                SELECT v.id, v.brand_id, v.model, v.year, v.license_plate, v.type,
                    v.doors, v.engine_capacity, v.load_capacity,
                    b.name AS brand_name
                FROM vehicle v
                INNER JOIN brand b ON b.id = v.brand_id
                WHERE v.id = @id;";

            await using var connection = _factory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("id", id);

            await using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync() ? MapReaderToVehicle(reader) : null;
        }

        public async Task<IReadOnlyList<Vehicle>> GetAllAsync()
        {
            const string query = @"
                SELECT v.id, v.brand_id, v.model, v.year, v.license_plate, v.type,
                    v.doors, v.engine_capacity, v.load_capacity,
                    b.name AS brand_name
                FROM vehicle v
                INNER JOIN brand b ON b.id = v.brand_id
                ORDER BY v.id;";

            var vehicles = new List<Vehicle>();

            await using var connection = _factory.CreateConnection();
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(query, connection);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                vehicles.Add(MapReaderToVehicle(reader));
            }

            return vehicles;
        }

        private static void AddVehicleParameters(NpgsqlCommand command, Vehicle vehicle)
        {
            command.Parameters.AddWithValue("brand_id", vehicle.BrandId);
            command.Parameters.AddWithValue("model", vehicle.Model);
            command.Parameters.AddWithValue("year", vehicle.Year);
            command.Parameters.AddWithValue("license_plate", vehicle.LicensePlate);
            command.Parameters.AddWithValue("type", vehicle.Type.ToString().ToLowerInvariant());

            object doors = DBNull.Value;
            object engineCapacity = DBNull.Value;
            object loadCapacity = DBNull.Value;

            if (vehicle is Car car)
            {
                doors = car.Doors;
            }
            else if (vehicle is Motorcycle motorcycle)
            {
                engineCapacity = motorcycle.EngineCapacity;
            }
            else if (vehicle is Truck truck)
            {
                loadCapacity = truck.LoadCapacity;
            }

            var doorsParameter = new NpgsqlParameter("doors", NpgsqlDbType.Integer) { Value = doors };
            var engineCapacityParameter = new NpgsqlParameter("engine_capacity", NpgsqlDbType.Integer) { Value = engineCapacity };
            var loadCapacityParameter = new NpgsqlParameter("load_capacity", NpgsqlDbType.Numeric) { Value = loadCapacity };

            command.Parameters.Add(doorsParameter);
            command.Parameters.Add(engineCapacityParameter);
            command.Parameters.Add(loadCapacityParameter);
        }

        private static Vehicle MapReaderToVehicle(NpgsqlDataReader reader)
        {
            var type = Enum.Parse<VehicleType>(reader.GetString(reader.GetOrdinal("type")), ignoreCase: true);

            Vehicle vehicle = type switch
            {
                VehicleType.Car => new Car
                {
                    Doors = reader.GetInt32(reader.GetOrdinal("doors"))
                },
                VehicleType.Motorcycle => new Motorcycle
                {
                    EngineCapacity = reader.GetInt32(reader.GetOrdinal("engine_capacity"))
                },
                VehicleType.Truck => new Truck
                {
                    LoadCapacity = reader.GetDecimal(reader.GetOrdinal("load_capacity"))
                },
                _ => throw new InvalidOperationException($"Unsupported vehicle type: {type}.")
            };

            vehicle.Id = reader.GetInt32(reader.GetOrdinal("id"));
            vehicle.BrandId = reader.GetInt32(reader.GetOrdinal("brand_id"));
            vehicle.Model = reader.GetString(reader.GetOrdinal("model"));
            vehicle.Year = reader.GetInt32(reader.GetOrdinal("year"));
            vehicle.LicensePlate = reader.GetString(reader.GetOrdinal("license_plate"));
            vehicle.Brand = new Brand
            {
                Id = vehicle.BrandId,
                Name = reader.GetString(reader.GetOrdinal("brand_name"))
            };

            return vehicle;
        }

        private static BusinessException MapPostgresExceptionToBusinessException(PostgresException exception)
        {
            var (code, message) = exception.ConstraintName switch
            {
                "uq_vehicle_license_plate" => (BusinessErrorCode.VehicleLicensePlateDuplicate, "A vehicle with this license plate already exists."),
                "ck_vehicle_license_plate_format" => (BusinessErrorCode.VehicleLicensePlateInvalidFormat, "License plate must follow the format ABC1234 or ABC1D23."),
                "ck_vehicle_model_not_blank" => (BusinessErrorCode.VehicleModelRequired, "Model is required."),
                "ck_vehicle_type" => (BusinessErrorCode.VehicleTypeInvalid, "Invalid vehicle type."),
                "ck_vehicle_doors" => (BusinessErrorCode.VehicleDoorsInvalid, "Number of doors is required for cars and must be greater than zero."),
                "ck_vehicle_engine_capacity" => (BusinessErrorCode.VehicleEngineCapacityInvalid, "Engine capacity is required for motorcycles and must be greater than zero."),
                "ck_vehicle_load_capacity" => (BusinessErrorCode.VehicleLoadCapacityInvalid, "Load capacity is required for trucks and must be greater than zero."),
                "fk_vehicle_brand" => (BusinessErrorCode.VehicleBrandNotFound, "The selected brand does not exist."),
                _ => exception.SqlState switch
                {
                    PostgresErrorCodes.CheckViolation => (BusinessErrorCode.VehicleYearOutOfRange, "Year must be between 1950 and the current year."),
                    PostgresErrorCodes.NotNullViolation => (BusinessErrorCode.RequiredFieldMissing, "A required field is missing."),
                    PostgresErrorCodes.StringDataRightTruncation => (BusinessErrorCode.TextTooLong, "A text field is too long."),
                    _ => (BusinessErrorCode.Unknown, "A database error occurred. Please try again.")
                }
            };

            return new BusinessException(code, message, exception);
        }
    }
}
