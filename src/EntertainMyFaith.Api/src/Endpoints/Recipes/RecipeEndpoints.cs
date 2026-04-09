using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Persistence;
using Api.Contracts.Responses;
using Api.Contracts.Requests;
using Api.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints.Recepies;

internal static class RecipeEndpoints
{
    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> CreateRecipe(
        [FromBody] CreateRecipeRequest request,
        [FromServices] IValidator<CreateRecipeRequest> validator,
        [FromServices] AppDbContext db)
    {

        var validation = await validator.ValidateAsync(request);
        if (validation.IsValid is false)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var allergenIds = request.Allergens.Select(x => new AllergenId(x)).ToHashSet();
        var allergens = db.Allergens.Where(x => allergenIds.Contains(x.Id));

        var recipe = Recipe.CreateNew(new RecipeName(request.RecipeName));

        foreach(var allergen in allergens){
            recipe.Allergens.Add(allergen);
        }

        var ingredients = request.Ingredients.Select(x => x.AttachToRecipe(recipe.Id)).ToHashSet();
        db.RecipeIngredients.AddRange(ingredients);

        var created = db.Recipes.Add(recipe);
        await db.SaveChangesAsync();

        return TypedResults.Ok(created.Entity.ToCreatedResponse());
    }

    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<NotFound>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetById(
        [FromRoute] string id,
        [FromServices] AppDbContext db)
    {
        var recipe = await db.Recipes
            .Include(x => x.Ingredients)
            .ThenInclude(x => x.Ingredient)
            .Include(x => x.Allergens)
            .AsNoTracking()
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => Equals(x.Id, new RecipeId(id)));

        if (recipe is null) return TypedResults.NotFound();

        return TypedResults.Ok(recipe.ToExtendedRecipe());
    }

    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetWithPagination(
    [FromServices] AppDbContext db,
    [FromQuery] int skip = 0,
    [FromQuery] int take = 10)
    {
        var recipes = db.Recipes.Skip(skip).Take(take).AsNoTracking();

        return TypedResults.Ok(recipes.ToRecipesResponse());
    }

    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> Delete(
        [FromRoute] string id,
        [FromServices] AppDbContext db)
    {
        var recipe = await db.Recipes.FirstOrDefaultAsync(x => Equals(x.Id, new RecipeId(id)));
        if(recipe is not null) db.Recipes.Remove(recipe);

        await db.SaveChangesAsync();

        return TypedResults.Ok();
    }
}
