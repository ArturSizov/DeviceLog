using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Handlers.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Errors;
using DeviceLog.Domain.Models;
using Moq;

namespace DeviceLog.Application.Tests.Handlers
{
    /// <summary>
    /// Unit tests for <see cref="CreateMyDeviceCommandHandler"/>.
    /// </summary>
    public class CreateMyDeviceCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IDevicesRepository> _devicesRepositoryMock;
        private readonly CreateDeviceCommandHandler _handler;

        public CreateMyDeviceCommandHandlerTests()
        {
            _devicesRepositoryMock = new Mock<IDevicesRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.DevicesRepository)
                           .Returns(_devicesRepositoryMock.Object);

            _handler = new CreateDeviceCommandHandler(_unitOfWorkMock.Object);
        }

        /// <summary>
        /// Should create device when IP is unique.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldCreateDevice_WhenIpIsUnique()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var newDeviceId = Guid.NewGuid();
            var command = new CreateDeviceCommand("Server 1", "192.168.1.1", userId, "Rack A", true);

            _devicesRepositoryMock
                .Setup(r => r.GetDeviceByIpAsync("192.168.1.1", It.IsAny<CancellationToken>()))
                .ReturnsAsync((DeviceModel?)null);

            _devicesRepositoryMock
                .Setup(r => r.CreateAsync(command.Name, command.Ip, command.UserId, command.Location, command.IsMonitoringEnabled, It.IsAny<CancellationToken>()))
                .ReturnsAsync(newDeviceId);

            _unitOfWorkMock
                .Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(newDeviceId, result.Id);
        }

        /// <summary>
        /// Should fail when device with the same IP already exists.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldFail_WhenIpAlreadyExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var existingDevice = new DeviceModel
            {
                Id = Guid.NewGuid(),
                Name = "Existing",
                Ip = "192.168.1.1",
                UserId = Guid.NewGuid()
            };

            var command = new CreateDeviceCommand("Server 1", "192.168.1.1", userId, null, true);

            _devicesRepositoryMock
                .Setup(r => r.GetDeviceByIpAsync("192.168.1.1", It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingDevice);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.True(result.ValidationErrors!.ContainsKey("Ip"));
        }
    }
}