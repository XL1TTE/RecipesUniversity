using Api.Contracts.Requests;
using FluentValidation;

namespace Api.Validation;

internal sealed class CreateAllergenRequestValidator : AbstractValidator<CreateAllergenRequest>
{
    public CreateAllergenRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(4)
            .MaximumLength(32);
    }
}
