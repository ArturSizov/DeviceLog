using DeviceLog.Application.Features.Handlers.Device;
using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Domain.Models;
using Moq;

namespace DeviceLog.Application.Tests.Handlers
{
    /// <summary>
    /// Unit tests for <see cref="GetDevicesQueryHandler"/>.
    /// </summary>
    public class GetDevicesQueryHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IDevicesRepository> _devicesRepositoryMock;
        private readonly GetDevicesQueryHandler _handler;

        public GetDevicesQueryHandlerTests()
        {
            _devicesRepositoryMock = new Mock<IDevicesRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.DevicesRepository)
                           .Returns(_devicesRepositoryMock.Object);

            _handler = new GetDevicesQueryHandler(_unitOfWorkMock.Object);
        }

        /// <summary>
        /// Should return devices when user has registered devices.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldReturnDevices_WhenUserHasDevices()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var devices = new List<DeviceModel>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Server 1",
                    Ip = "192.168.1.1",
                    Location = "Rack A",
                    IsOnline = true,
                    IsMonitoringEnabled = true,
                    UserId = userId
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Router X",
                    Ip = "192.168.1.2",
                    Location = null,
                    IsOnline = false,
                    IsMonitoringEnabled = false,
                    UserId = userId
                }
            };

            _devicesRepositoryMock
                .Setup(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(devices);

            // Act
            var result = await _handler.Handle(new GetDevicesQuery(userId), CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.Count());
            Assert.Contains(result.Data, d => d.Name == "Server 1");
            Assert.Contains(result.Data, d => d.Ip == "192.168.1.2");
        }

        /// <summary>
        /// Should return empty list when user has no devices.
        /// </summary>
        /// 
        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenUserHasNoDevices()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _devicesRepositoryMock
                .Setup(r => r.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);

            // Act
            var result = await _handler.Handle(new GetDevicesQuery(userId), CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
        }
    }
}
