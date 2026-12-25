using FluentValidation;

namespace Backend.Application.Features.Auth.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Password).NotEmpty();
        RuleFor(x => x.JobTitle).MaximumLength(120);
        RuleFor(x => x.Company).MaximumLength(150);
    }
}