using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Validations.User;
using DeviceLog.Contracts.Errors;
using FluentValidation.TestHelper;

namespace DeviceLog.Application.Tests.Validators
{
    /// <summary>
    /// Unit tests for <see cref="LoginUserCommandValidator"/>.
    /// </summary>
    public class LoginUserCommandValidatorTests
    {
        private readonly LoginUserCommandValidator _validator;

        public LoginUserCommandValidatorTests()
        {
            _validator = new LoginUserCommandValidator();
        }

        /// <summary>
        /// Valid command should pass all validation rules.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldPass_WhenCommandIsValid()
        {
            // Arrange
            var command = new LoginUserCommand("user@mail.com", "password123");

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>
        /// Empty email should fail with EmailRequired error code.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldFail_WhenEmailIsEmpty()
        {
            // Arrange
            var command = new LoginUserCommand("", "password123");

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorCode(ErrorCodes.EmailRequired);
        }

        /// <summary>
        /// Invalid email format should fail with InvalidEmail error code.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldFail_WhenEmailIsInvalid()
        {
            // Arrange
            var command = new LoginUserCommand("not-an-email", "password123");

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorCode(ErrorCodes.InvalidEmail);
        }

        /// <summary>
        /// Empty password should fail with PasswordTooShort error code.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldFail_WhenPasswordIsEmpty()
        {
            // Arrange
            var command = new LoginUserCommand("user@mail.com", "");

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Password)
                  .WithErrorCode(ErrorCodes.PasswordTooShort);
        }
    }
}
