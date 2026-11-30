using VehicleManagement.Core.Entities.Vehicles;
using VehicleManagement.Core.Enums;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Interfaces;

namespace VehicleManagement.Core.Services
{
    public class VehicleService
    {
        private const string BrandRequiredMessage = "Brand is required.";
        private const string ModelRequiredMessage = "Model is requried.";
        private const string LicensePlateRequiredMessage = "License plate is required.";
        private const string VehicleNotFoundMessage = "Vehicle not found.";

        private readonly IVehicleRepository _repository;

        public VehicleService(IVehicleRepository repository)
        {
            _repository = repository;
        }

        public async Task<Vehicle> AddAsync(Vehicle vehicle)
        {
            NormalizeAndValidate(vehicle);

            return await _repository.AddAsync(vehicle);
        }

        public async Task UpdateAsync(Vehicle vehicle)
        {
            NormalizeAndValidate(vehicle);

            var updated = await _repository.UpdateAsync(vehicle);

            if (!updated)
            {
                throw new BusinessException(BusinessErrorCode.VehicleNotFound, VehicleNotFoundMessage);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
            {
                throw new BusinessException(BusinessErrorCode.VehicleNotFound, VehicleNotFoundMessage);
            }
        }

        public async Task<Vehicle?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IReadOnlyList<Vehicle>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        private static void NormalizeAndValidate(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            vehicle.Model = vehicle.Model?.Trim() ?? string.Empty;
            vehicle.LicensePlate = vehicle.LicensePlate?.Trim() ?? string.Empty;

            if (vehicle.BrandId <= 0)
            {
                throw new BusinessException(BusinessErrorCode.VehicleBrandRequired, BrandRequiredMessage);
            }

            if (vehicle.Model.Length == 0)
            {
                throw new BusinessException(BusinessErrorCode.VehicleModelRequired, ModelRequiredMessage);
            }

            if (vehicle.LicensePlate.Length == 0)
            {
                throw new BusinessException(BusinessErrorCode.VehicleLicensePlateRequired, LicensePlateRequiredMessage);
            }
        }
    }
}
