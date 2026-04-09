using Api.Contracts.Requests;
using Api.Validation.Patterns;
using FluentValidation;

namespace Api.Validation;

internal sealed class CreateCuisineRequestValidator : AbstractValidator<CreateCuisineRequest>
{
    public CreateCuisineRequestValidator()
    {
        RuleFor(x => x.Id)
        .Matches(Pattern.GuidPattern);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(4)
            .MaximumLength(32);
    }
}
