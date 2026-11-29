using Moq;
using VehicleManagement.Core.Entities;
using VehicleManagement.Core.Exceptions;
using VehicleManagement.Core.Interfaces;
using VehicleManagement.Core.Services;

namespace VehicleManagement.Tests.Services
{
    public class BrandServiceTests
    {
        [Fact]
        public async Task AddAsync_EmptyName_ThrowsAndDoesNotCallRepository()
        {
            var repository = new Mock<IBrandRepository>();
            var service = new BrandService(repository.Object);

            await Assert.ThrowsAsync<BusinessException>(
                () => service.AddAsync(new Brand { Name = " " })
            );

            repository.Verify(r => r.AddAsync(It.IsAny<Brand>()), Times.Never);
        }
    }
}
