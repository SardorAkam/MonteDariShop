using FluentValidation;
using MonteDariShop.Application.Dtos.UserDtos;
using System.Text.RegularExpressions;

namespace MonteDariShop.Application.Validators;

public class UserCreateDtoValidator : AbstractValidator<UserCreateDto>
{
    public UserCreateDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("FirstName must not be empty")
            .MaximumLength(50)
            .WithMessage("FirstName length must be less than 50");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("LastName must not be empty")
            .MaximumLength(50)
            .WithMessage("LastName length must be less than 50");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email must not be empty")
            .Must(EmailCheck)
            .WithMessage("Email is invalid");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password must not be empty")
            .Must(PasswordCheck)
            .WithMessage("Password must contain at least 8 characters, upper, lower, digit and special symbol");

        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("UserName must not be empty")
            .Must(UserNameCheck)
            .WithMessage("UserName is invalid");
    }

    private bool EmailCheck(string email)
    {
        var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }

    private bool PasswordCheck(string password)
    {
        // Minimum 8 chars, 1 upper, 1 lower, 1 digit, 1 special
        var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@#$%^&+=!]).{8,}$";
        return Regex.IsMatch(password, pattern);
    }

    private bool UserNameCheck(string userName)
    {
        // 3–20 chars, letters, numbers, underscore
        var pattern = @"^[a-zA-Z0-9_]{3,20}$";
        return Regex.IsMatch(userName, pattern);
    }
}
