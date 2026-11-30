using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Enums;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Interfaces;

namespace VehicleManagement.Core.Services
{
    public class BrandService
    {
        private const string NameRequiredMessage = "Brande name is required.";
        private const string BrandNotFoundMessage = "Brand not found.";
        
        private readonly IBrandRepository _repository;

        public BrandService(IBrandRepository repository)
        {
            _repository = repository;
        }

        public async Task<Brand> AddAsync(Brand brand)
        {
            NormalizeAndValidate(brand);

            return await _repository.AddAsync(brand);
        }

        public async Task UpdateAsync(Brand brand)
        {
            NormalizeAndValidate(brand);

            var updated = await _repository.UpdateAsync(brand);

            if (!updated)
            {
                throw new BusinessException(BusinessErrorCode.BrandNotFound, BrandNotFoundMessage);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
            {
                throw new BusinessException(BusinessErrorCode.BrandNotFound, BrandNotFoundMessage);
            }
        }

        public async Task<Brand?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IReadOnlyList<Brand>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        private static void NormalizeAndValidate(Brand brand)
        {
            ArgumentNullException.ThrowIfNull(brand);

            brand.Name = brand.Name?.Trim() ?? string.Empty;

            if (brand.Name.Length == 0)
            {
                throw new BusinessException(BusinessErrorCode.BrandNameRequired, NameRequiredMessage);
            }
        }
    }
}
