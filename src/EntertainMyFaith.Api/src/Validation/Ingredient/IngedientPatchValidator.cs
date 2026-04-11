using Api.Contracts.TransferObjects;
using FluentValidation;

namespace Api.Validation;

internal class IngedientPatchValidator : AbstractValidator<IngredientPatch>
{
    public IngedientPatchValidator()
    {
        RuleFor(x => x.IngredientName)
            .NotEmpty()
            .MinimumLength(4)
            .MaximumLength(32);
    }
}
