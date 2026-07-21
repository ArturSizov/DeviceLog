using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Handlers.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Domain.Models;
using Moq;

namespace DeviceLog.Application.Tests.Handlers
{
    /// <summary>
    /// Unit tests for <see cref="CreateDeviceCommandHandler"/> (Admin).
    /// </summary>
    public class CreateDeviceCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IDevicesRepository> _devicesRepositoryMock;
        private readonly CreateDeviceCommandHandler _handler;

        public CreateDeviceCommandHandlerTests()
        {
            _devicesRepositoryMock = new Mock<IDevicesRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.DevicesRepository)
                           .Returns(_devicesRepositoryMock.Object);

            _handler = new CreateDeviceCommandHandler(_unitOfWorkMock.Object);
        }

        /// <summary>
        /// Admin should be able to create a device for any user.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldCreateDevice_ForAnyUser()
        {
            // Arrange
            var targetUserId = Guid.NewGuid();
            var newDeviceId = Guid.NewGuid();
            var command = new CreateDeviceCommand("Server 1", "192.168.1.1", targetUserId, "Rack A");

            _devicesRepositoryMock
                .Setup(r => r.GetDeviceByIpAsync("192.168.1.1", It.IsAny<CancellationToken>()))
                .ReturnsAsync((DeviceModel?)null);

            _devicesRepositoryMock
                .Setup(r => r.CreateAsync(command.Name, command.Ip, command.UserId, command.Location, true, It.IsAny<CancellationToken>()))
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
        /// Admin should fail when IP already exists.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldFail_WhenIpAlreadyExists()
        {
            // Arrange
            var existingDevice = new DeviceModel
            {
                Id = Guid.NewGuid(),
                Name = "Existing",
                Ip = "192.168.1.1",
                UserId = Guid.NewGuid()
            };

            var command = new CreateDeviceCommand("Server 1", "192.168.1.1", Guid.NewGuid(), null);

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