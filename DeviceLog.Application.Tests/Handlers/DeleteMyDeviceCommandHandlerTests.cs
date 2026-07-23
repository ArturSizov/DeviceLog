using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Handlers.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Domain.Models;
using Moq;

namespace DeviceLog.Application.Tests.Handlers
{
    /// <summary>
    /// Unit tests for <see cref="DeleteMyDeviceCommandHandler"/>.
    /// </summary>
    public class DeleteMyDeviceCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IDevicesRepository> _devicesRepositoryMock;
        private readonly DeleteMyDeviceCommandHandler _handler;

        public DeleteMyDeviceCommandHandlerTests()
        {
            _devicesRepositoryMock = new Mock<IDevicesRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.DevicesRepository)
                           .Returns(_devicesRepositoryMock.Object);

            _handler = new DeleteMyDeviceCommandHandler(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldDeleteDevice_WhenUserOwnsDevice()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var device = new DeviceModel
            {
                Id = deviceId,
                Name = "Test Device",
                Ip = "192.168.1.1",
                UserId = userId
            };

            _devicesRepositoryMock
                .Setup(r => r.GetByIdAsync(deviceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(device);

            _devicesRepositoryMock
                .Setup(r => r.DeleteAsync(deviceId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(new DeleteMyDeviceCommand(deviceId, userId), CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(deviceId, result.Id);
            _devicesRepositoryMock.Verify(r => r.DeleteAsync(deviceId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldFail_WhenDeviceNotFound()
        {
            // Arrange
            _devicesRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((DeviceModel?)null);

            // Act
            var result = await _handler.Handle(new DeleteMyDeviceCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.NotNull(result.ValidationErrors);
            Assert.Contains(result.ValidationErrors, e => e.Key == "Device");
        }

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
                Name = "Test Device",
                Ip = "192.168.1.1",
                UserId = ownerId
            };

            _devicesRepositoryMock
                .Setup(r => r.GetByIdAsync(deviceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(device);

            // Act
            var result = await _handler.Handle(new DeleteMyDeviceCommand(deviceId, otherUserId), CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.NotNull(result.ValidationErrors);
            Assert.Contains(result.ValidationErrors, e => e.Key == "Device");

            // Delete 
            _devicesRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}