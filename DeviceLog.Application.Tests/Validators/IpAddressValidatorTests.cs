using DeviceLog.Application.Validations.Device;
using DeviceLog.Contracts.Errors;
using FluentValidation.TestHelper;

namespace DeviceLog.Application.Tests.Validators
{
    /// <summary>
    /// Unit tests for <see cref="IpAddressValidator"/>.
    /// </summary>
    public class IpAddressValidatorTests
    {
        private readonly IpAddressValidator _validator;

        public IpAddressValidatorTests()
        {
            _validator = new IpAddressValidator();
        }

        /// <summary>
        /// Valid IPv4 address should pass.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldPass_ForValidIpv4()
        {
            var result = await _validator.TestValidateAsync("192.168.1.1");
            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>
        /// Valid IPv6 address should pass.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldPass_ForValidIpv6()
        {
            var result = await _validator.TestValidateAsync("2001:0db8:85a3:0000:0000:8a2e:0370:7334");
            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>
        /// Empty string should fail with IpAddressRequired.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldFail_WhenIpIsEmpty()
        {
            var result = await _validator.TestValidateAsync("");
            result.ShouldHaveValidationErrorFor(x => x)
                  .WithErrorCode(ErrorCodes.IpAddressRequired);
        }

        /// <summary>
        /// Invalid format should fail with InvalidIpAddress.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldFail_WhenIpIsInvalid()
        {
            var result = await _validator.TestValidateAsync("not-an-ip");
            result.ShouldHaveValidationErrorFor(x => x)
                  .WithErrorCode(ErrorCodes.InvalidIpAddress);
        }

        /// <summary>
        /// Single number without dots should fail.
        /// </summary>
        [Fact]
        public async Task Validate_ShouldFail_WhenIpIsSingleNumber()
        {
            var result = await _validator.TestValidateAsync("192");
            result.ShouldHaveValidationErrorFor(x => x)
                  .WithErrorCode(ErrorCodes.InvalidIpAddress);
        }
    }
}