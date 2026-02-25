using EShop.Application.DTOs;
using FluentValidation;

namespace EShop.Application.Validators;

public class RegisterValidator<T> : AbstractValidator<T> where T : RegisterDto
{
    public RegisterValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6)
            .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter")
            .Matches("[0-9]").WithMessage("Password must contain a number");
    }
}
public class RegisterDtoValidator : RegisterValidator<RegisterDto>
{
    // No extra rules needed here, it just inherits the base ones
}