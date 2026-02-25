using EShop.Application.Validators;
using EShop.MVC.Models;
using FluentValidation;

namespace EShop.MVC.Validators
{
    public class RegisterViewModelValidator : RegisterValidator<RegisterViewModel>
    {
        public RegisterViewModelValidator()
        {
            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .Equal(x => x.Password).WithMessage("Passwords do not match.");
        }
    }
}
