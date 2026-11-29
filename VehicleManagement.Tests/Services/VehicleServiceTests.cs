using Moq;
using VehicleManagement.Core.Entities.Vehicles;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Interfaces;
using VehicleManagement.Core.Services;

namespace VehicleManagement.Tests.Services
{
    public class VehicleServiceTests
    {
        [Fact]
        public async Task AddAsync_WithoutBrand_ThrowsAndDoesNotCallRepository()
        {
            var repository = new Mock<IVehicleRepository>();
            var service = new VehicleService(repository.Object);
            var vehicle = new Car
            {
                BrandId = 0,
                Model = "Civic",
                LicensePlate = "ABC1D23",
                Year = 2026,
                Doors = 4,
            };

            await Assert.ThrowsAsync<BusinessException>(() => service.AddAsync(vehicle));

            repository.Verify(r => r.AddAsync(It.IsAny<Vehicle>()), Times.Never);
        }
    }
}
