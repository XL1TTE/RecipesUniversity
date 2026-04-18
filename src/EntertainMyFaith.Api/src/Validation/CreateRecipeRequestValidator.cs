
using Api.Contracts.Requests;
using Api.Validation.Patterns;
using Domain.Models;
using FluentValidation;
using JasperFx.Core;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Api.Validation;

internal sealed class CreateRecipeRequestValidator
    : AbstractValidator<CreateRecipeRequest>
{
    public CreateRecipeRequestValidator(AppDbContext db)
    {
        RuleFor(x => x.RecipeName)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(32);

        RuleFor(x => x.RecipeDescription)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(255);

        RuleFor(x => x.CookingTime)
            .LessThan(2.Days())
            .GreaterThan(1.Minutes());

        RuleForEach(x => x.Allergens)
            .Matches(Pattern.GuidPattern);
        
        RuleFor(x => x.CuisineId)
            .Matches(Pattern.GuidPattern);
            
        RuleForEach(x => x.Ingredients)
            .SetValidator(new RecipeIngredientValidator(db));
            
        RuleForEach(x => x.Allergens)
            .MustAsync(async (id, _) =>
            {
                return await db.Allergens.AnyAsync(x => new AllergenId(id) == x.Id);
            }).WithMessage("Entity with provided id not exist.");
    }
}

internal sealed class RecipeIngredientValidator
    : AbstractValidator<AttachIngredientToRecipe>
{
    public RecipeIngredientValidator(AppDbContext db)
    {
        RuleFor(x => x.IngredientId).Matches(Pattern.GuidPattern);

        RuleFor(x => x.Measurement).Must(value =>
        {
            return Enum.GetNames<Contracts.TransferObjects.Measurement>().Contains(value);
        }).WithMessage("Invalid measurement value.");

        RuleFor(x => x.Quantity).GreaterThan(0);

        RuleFor(x => x.IngredientId)
            .MustAsync(async (id, _) =>
            {
                return await db.Ingredients
                    .AnyAsync(x => new IngredientId(id) == x.Id);
            }).WithMessage("Entity with provided id not exist.");
    }
}
