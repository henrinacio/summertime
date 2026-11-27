using System;
using System.Collections.Generic;
using System.Text;
using VehicleManagement.Core.Entities;

namespace VehicleManagement.Core.Interfaces
{
    public interface IBrandRepository
    {
        Task<Brand> AddAsync(Brand brand);
        Task<bool> UpdateAsync(Brand brand);
        Task<bool> DeleteAsync(int id);
        Task<Brand?> GetByIdAsync(int id);
        Task<IReadOnlyList<Brand>> GetAllAsync();        
    }
}
