using DeviceLog.Application.Properties;
using DeviceLog.Contracts.DTO.User;
using FluentValidation;

namespace DeviceLog.Application.Validations
{
    /// <summary>
    /// Validator responsible for enforcing business and format rules during user registration.
    /// Validates the incoming <see cref="RegisterUserDto"/> object before identity creation.
    /// </summary>
    public class UserValidator : AbstractValidator<RegisterUserDto>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserValidator"/> class.
        /// Configures validation rules for the user's email, password, and username.
        /// </summary>
        public UserValidator()
        {
            // Validates that the Email property matches a correct email format structure
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            // Validates the Password complexity constraints and links it to localized resource strings
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithName(Resource.Password)
                .MinimumLength(6)
                .MaximumLength(100);

            // Validates the Username length and links it to localized resource strings
            RuleFor(x => x.UserName)
                .NotEmpty()
                .WithName(Resource.Name)
                .MinimumLength(2)
                .MaximumLength(100);
        }
    }
}
