using System;
using System.Collections.Generic;
using System.Text;
using VehicleManagement.Core.Entities.Vehicles;

namespace VehicleManagement.Core.Interfaces
{
    public interface IVehicleRepository
    {
        Task<Vehicle> AddAsync(Vehicle vehicle);
        Task<bool> UpdateAsync(Vehicle vehicle);
        Task<bool> DeleteAsync(int id);
        Task<Vehicle?> GetByIdAsync(int id);
        Task<IReadOnlyList<Vehicle>> GetAllAsync();
    }
}
