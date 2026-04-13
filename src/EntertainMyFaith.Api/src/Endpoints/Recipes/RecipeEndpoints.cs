using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Persistence;
using Api.Contracts.Responses;
using Api.Contracts.Requests;
using Api.Mappers;
using Microsoft.EntityFrameworkCore;
using Api.Contracts.TransferObjects;
using System.Diagnostics;
using Wolverine;

namespace Api.Endpoints.Recepies;

internal static class RecipeEndpoints
{
    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK, Description = "Response with created recipe object")]
    [ProducesResponseType<ValidationProblem>(StatusCodes.Status400BadRequest, Description = "When recipe you attempt to create is not valid")]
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

    [ProducesResponseType<RecipeExtended>(StatusCodes.Status200OK)]
    [ProducesResponseType<NotFound>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetById(
        [FromRoute] string id,
        [FromQuery] RecipeSelect[] select,
        [FromServices] AppDbContext db)
    {
        Console.WriteLine(select.Count());
        var recipe = db.Recipes.Where(x => Equals(x.Id, new RecipeId(id)))
            .Include(x => x.Ingredients)
            .ThenInclude(x => x.Ingredient)
            .Include(x => x.Allergens)
            .AsNoTracking()
            .AsSplitQuery();

        if (recipe.Any() == false) return TypedResults.NotFound();

        if (!select.Any()) return TypedResults.Ok(await recipe.ToExtendedRecipeProjection().FirstOrDefaultAsync());

        return TypedResults.Ok(await recipe.ToSelectiveProjection(select.ToHashSet()).FirstOrDefaultAsync());
    }

    [ProducesResponseType<ICollection<RecipeLight>>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetWithPagination(
    [FromServices] AppDbContext db,
    [FromQuery] RecipeSorting sort = RecipeSorting.id,
    [FromQuery] int skip = 0,
    [FromQuery] int take = 10)
    {
        var recipes = db.Recipes.AsNoTracking();

        recipes = sort switch
        {
            RecipeSorting.id => recipes.OrderBy(x => x.Id),
            RecipeSorting.id_desc => recipes.OrderByDescending(x => x.Id),
            RecipeSorting.name => recipes.OrderBy(x => x.Name.Value),
            RecipeSorting.name_desc => recipes.OrderByDescending(x => x.Name.Value),
            _ => throw new UnreachableException(),
        };
        recipes = recipes.Skip(skip).Take(take);

        return TypedResults.Ok(await recipes.ToLightRecipeProjection().ToListAsync());
    }
    [ProducesResponseType<ICollection<RecipeLight>>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetWithFilters(
    [FromServices] AppDbContext db,
    [FromQuery] string? Name,
    [FromQuery] QueryArray? Ingredients)
    {
        Ingredients ??= new QueryArray([]);

        var query = db.Recipes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Name))
        {
            var namePattern = $"%{Name.ToLower()}%";
            query = query.Where(x => EF.Functions.Like(x.Name.Value.ToLower(), namePattern));
        }

        if (Ingredients.Any())
        {
            query = query.Where(x => x.Ingredients.Any(i => Ingredients.Contains(i.Ingredient.Name.Value)));
        }

        var recipes = query.ToLightRecipeProjection();

        return TypedResults.Ok(await recipes.ToListAsync());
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

    [ProducesResponseType<Accepted>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GenerateRecipe(
        [FromBody] RequestRecipeGeneration request,
        [FromServices] IMessageBus bus,
        [FromServices] IHttpContextAccessor httpContextAccessor)
    {
        var httpContext = httpContextAccessor.HttpContext;
        var baseUrl = $"{httpContext?.Request.Scheme}://{httpContext?.Request.Host}";
        var schemaUrl = $"{baseUrl}/openapi/v1.json";

        await bus.SendAsync(new Contracts.Messages.RequestRecipeGeneration(request.Prompt, schemaUrl));
        return TypedResults.Accepted("none");
    }
}
