using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Handlers.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using DeviceLog.Domain.Models;
using Moq;

namespace DeviceLog.Application.Tests.Handlers
{
    /// <summary>
    /// Unit tests for <see cref="UpdateMyDeviceCommandHandler"/>.
    /// </summary>
    public class UpdateMyDeviceCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IDevicesRepository> _devicesRepositoryMock;
        private readonly UpdateMyDeviceCommandHandler _handler;

        public UpdateMyDeviceCommandHandlerTests()
        {
            _devicesRepositoryMock = new Mock<IDevicesRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.DevicesRepository)
                           .Returns(_devicesRepositoryMock.Object);

            _handler = new UpdateMyDeviceCommandHandler(_unitOfWorkMock.Object);
        }

        /// <summary>
        /// Should update device when user owns it and IP is unique.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldUpdateDevice_WhenUserOwnsIt()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var device = new DeviceModel
            {
                Id = deviceId,
                Name = "Old Name",
                Ip = "192.168.1.1",
                UserId = userId
            };

            var command = new UpdateMyDeviceCommand(deviceId, "New Name", "192.168.1.2", userId, "New Location", true);

            _devicesRepositoryMock
                .Setup(r => r.GetByIdAsync(deviceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(device);

            _devicesRepositoryMock
                .Setup(r => r.GetDeviceByIpAsync("192.168.1.2", It.IsAny<CancellationToken>()))
                .ReturnsAsync((DeviceModel?)null);

            _devicesRepositoryMock
                .Setup(r => r.UpdateFieldsAsync(deviceId, command.Name, command.Ip, userId, command.Location, command.IsMonitoringEnabled, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(deviceId, result.Id);
        }

        /// <summary>
        /// Should fail when device belongs to another user.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldFail_WhenUserDoesNotOwnDevice()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var ownerId = Guid.NewGuid();
            var otherUserId = Guid.NewGuid();
            var device = new DeviceModel
            {
                Id = deviceId,
                Name = "Test",
                Ip = "192.168.1.1",
                UserId = ownerId
            };

            var command = new UpdateMyDeviceCommand(deviceId, "New Name", "192.168.1.1", otherUserId, null, true);

            _devicesRepositoryMock
                .Setup(r => r.GetByIdAsync(deviceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(device);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.True(result.ValidationErrors!.ContainsKey("Device"));
        }

        /// <summary>
        /// Should fail when new IP belongs to another device.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldFail_WhenIpBelongsToAnotherDevice()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var device = new DeviceModel
            {
                Id = deviceId,
                Name = "Test",
                Ip = "192.168.1.1",
                UserId = userId
            };

            var anotherDevice = new DeviceModel
            {
                Id = Guid.NewGuid(),
                Name = "Another",
                Ip = "192.168.1.2",
                UserId = Guid.NewGuid()
            };

            var command = new UpdateMyDeviceCommand(deviceId, "New Name", "192.168.1.2", userId, null, true);

            _devicesRepositoryMock
                .Setup(r => r.GetByIdAsync(deviceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(device);

            _devicesRepositoryMock
                .Setup(r => r.GetDeviceByIpAsync("192.168.1.2", It.IsAny<CancellationToken>()))
                .ReturnsAsync(anotherDevice);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.True(result.ValidationErrors!.ContainsKey("Ip"));
        }
    }
}