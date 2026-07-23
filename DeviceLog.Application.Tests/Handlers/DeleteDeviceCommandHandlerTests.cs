using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Handlers.Device;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Domain.Models;
using Moq;

namespace DeviceLog.Application.Tests.Handlers
{
    /// <summary>
    /// Unit tests for <see cref="DeleteDeviceCommandHandler"/> (Admin).
    /// </summary>
    public class DeleteDeviceCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IDevicesRepository> _devicesRepositoryMock;
        private readonly DeleteDeviceCommandHandler _handler;

        public DeleteDeviceCommandHandlerTests()
        {
            _devicesRepositoryMock = new Mock<IDevicesRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.DevicesRepository)
                           .Returns(_devicesRepositoryMock.Object);

            _handler = new DeleteDeviceCommandHandler(_unitOfWorkMock.Object);
        }

        /// <summary>
        /// Admin should be able to delete any device.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldDeleteAnyDevice()
        {
            // Arrange
            var deviceId = Guid.NewGuid();
            var device = new DeviceModel
            {
                Id = deviceId,
                Name = "Test",
                Ip = "192.168.1.1",
                UserId = Guid.NewGuid()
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
            var result = await _handler.Handle(new DeleteDeviceCommand(deviceId), CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(deviceId, result.Id);
            _devicesRepositoryMock.Verify(r => r.DeleteAsync(deviceId, It.IsAny<CancellationToken>()), Times.Once);
        }

        /// <summary>
        /// Admin should fail when device not found.
        /// </summary>
        [Fact]
        public async Task Handle_ShouldFail_WhenDeviceNotFound()
        {
            // Arrange
            _devicesRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((DeviceModel?)null);

            // Act
            var result = await _handler.Handle(new DeleteDeviceCommand(Guid.NewGuid()), CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.True(result.ValidationErrors!.ContainsKey("Device"));
        }
    }
}