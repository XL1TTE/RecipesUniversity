
using Api.Contracts.Requests;
using Api.Contracts.TransferObjects;
using Api.Validation.Patterns;
using Domain.Models;
using FluentValidation;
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
            
        RuleForEach(x => x.Allergens)
            .Matches(Pattern.GuidPattern);
        
        RuleFor(x => x.CuisineId)
            .Matches(Pattern.GuidPattern);
            
        RuleForEach(x => x.Ingredients)
            .SetValidator(new RecipeIngredientValidator(db));
            
        RuleForEach(x => x.Allergens)
            .MustAsync(async (id, _) =>
            {
                return await db.Allergens.FirstOrDefaultAsync(x => new AllergenId(id) == x.Id) != null;
            }).WithMessage("Entity with provided id not exist.");
    }
}

internal sealed class RecipeIngredientValidator
    : AbstractValidator<AttachIngredientToRecipe>
{
    public RecipeIngredientValidator(AppDbContext db)
    {
        RuleFor(x => x.IngredientId).Matches(Pattern.GuidPattern);
    
        RuleFor(x => x.Measurement).IsInEnum();
        RuleFor(x => x.Quantity).GreaterThan(0);

        RuleFor(x => x.IngredientId)
            .MustAsync(async (id, _) =>
            {
                return await db.Ingredients
                    .FirstOrDefaultAsync(x => new IngredientId(id) == x.Id) != null;
            }).WithMessage("Entity with provided id not exist.");
    }
}
