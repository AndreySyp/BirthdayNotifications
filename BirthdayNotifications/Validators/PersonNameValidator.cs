using FluentValidation;

namespace BirthdayNotifications.Validators;

public class PersonNameValidator : AbstractValidator<string>
{
    public PersonNameValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .WithMessage("Имя не может быть пустым.")
            .MaximumLength(50)
            .WithMessage("Имя слишком длинное (макс. 50 символов).");
    }
}
