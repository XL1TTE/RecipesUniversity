using Api.Contracts.Requests;
using FluentValidation;

namespace Api.Validation;

internal class CreateIngedientRequestValidator : AbstractValidator<CreateIngredientRequest>
{
    public CreateIngedientRequestValidator()
    {     
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(4)
            .MaximumLength(32);
    }
}
