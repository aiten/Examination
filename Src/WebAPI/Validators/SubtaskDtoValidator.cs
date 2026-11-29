namespace WebAPI.Validators;

using FluentValidation;

using WebAPI.Endpoints;

public class SubtaskDtoValidator : AbstractValidator<SubtaskDto>
{
    public SubtaskDtoValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(256)
            .WithMessage("Description must not be empty and at most 256 characters.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(10)
            .WithMessage("Name must not be empty and at most 10 characters.");

        RuleFor(x => x.ExpectedResult)
            .MaximumLength(2000)
            .WithMessage("ExpectedResult must be at most 2000 characters.");

        RuleFor(x => x.Points)
            .GreaterThan(0)
            .Unless(x => x.Bonus == true)
            .WithMessage("Points must be greater than 0.");
    }
}