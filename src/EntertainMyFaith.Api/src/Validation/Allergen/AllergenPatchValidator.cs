using Api.Contracts.TransferObjects;
using FluentValidation;

namespace Api.Validation;

internal class AllergenPatchValidator : AbstractValidator<AllergenPatch>
{
    public AllergenPatchValidator()
    {
        RuleFor(x => x.AllergenName)
            .NotEmpty()
            .MinimumLength(4)
            .MaximumLength(32);
    }
}
