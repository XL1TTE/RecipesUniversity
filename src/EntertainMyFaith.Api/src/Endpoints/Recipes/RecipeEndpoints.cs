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
using Microsoft.AspNetCore.Authorization;
using Api.Auth;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

namespace Api.Endpoints.Recipes;

internal static class RecipeEndpoints
{
    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK, Description = "Response with created recipe object")]
    [ProducesResponseType<ValidationProblem>(StatusCodes.Status400BadRequest, Description = "When recipe you attempt to create is not valid")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> CreateRecipe(
        [FromBody] CreateRecipeRequest request,
        [FromServices] IValidator<CreateRecipeRequest> validator,
        [FromServices] AppDbContext db,
        [FromServices] IUserIdentityContext identity)
    {
        var validation = await validator.ValidateAsync(request);
        if (validation.IsValid is false)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var allergenIds = request.Allergens.Select(x => new AllergenId(x)).ToHashSet();
        var allergens = db.Allergens.Where(x => allergenIds.Contains(x.Id));

        var recipe = Recipe.CreateNew(
            name: new RecipeName(request.RecipeName),
            description: new RecipeDescription(request.RecipeDescription),
            cookingTime: request.CookingTime,
            creatorId: identity.UserId
        );

        foreach (var allergen in allergens)
        {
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
        [FromServices] AppDbContext db)
    {
        var recipe = db.Recipes.Where(x => Equals(x.Id, new RecipeId(id)))
            .Include(x => x.Ingredients)
            .ThenInclude(x => x.Ingredient)
            .Include(x => x.Allergens)
            .AsNoTracking()
            .AsSplitQuery();

        if (recipe.Any() == false) return TypedResults.NotFound();

        return TypedResults.Ok(await recipe.ToExtendedRecipeProjection().FirstOrDefaultAsync());
    }

    [ProducesResponseType<ICollection<RecipeLight>>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetWithPagination(
    [FromServices] AppDbContext db,
    [FromQuery] RecipeFilter? filter = null,
    [FromQuery] RecipeSorting sort = RecipeSorting.id,
    [FromQuery] int skip = 0,
    [FromQuery] int take = 10)
    {
        var query = db.Recipes.AsNoTracking();

        if (filter is not null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var namePattern = $"%{filter.Name.ToLower()}%";
                query = query.Where(x => EF.Functions.Like(x.Name.Value.ToLower(), namePattern));
            }

            if (filter.Ingredients is not null && filter.Ingredients.Any())
            {
                query = query.Where(x => x.Ingredients.Any(i => filter.Ingredients.Contains(i.Ingredient.Name.Value)));
            }
        }

        query = sort switch
        {
            RecipeSorting.id => query.OrderBy(x => x.Id),
            RecipeSorting.id_desc => query.OrderByDescending(x => x.Id),
            RecipeSorting.name => query.OrderBy(x => x.Name.Value),
            RecipeSorting.name_desc => query.OrderByDescending(x => x.Name.Value),
            _ => throw new UnreachableException(),
        };

        var recipes = await query.Skip(skip).Take(take)
            .ToLightRecipeProjection()
            .ToListAsync();

        return TypedResults.Ok(recipes);
    }

    [Authorize]
    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ForbidHttpResult>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<NotFound>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> Delete(
        [FromRoute] string id,
        [FromServices] AppDbContext db,
        [FromServices] IUserIdentityContext identity)
    {
        var recipe = await db.Recipes.FirstOrDefaultAsync(x => Equals(x.Id, new RecipeId(id)));
        if (recipe is null) return TypedResults.NotFound();

        if (recipe.CreatorId != identity.UserId)
            return TypedResults.Forbid();

        db.Recipes.Remove(recipe);
        await db.SaveChangesAsync();

        return TypedResults.Ok();
    }

    [Authorize]
    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ForbidHttpResult>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<NotFound>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> Patch(
        [FromRoute] string id,
        [FromBody] JsonPatchDocument<RecipePatch> patch,
        [FromServices] AppDbContext db,
        [FromServices] IUserIdentityContext identity)
    {
        var recipe = await db.Recipes.FirstOrDefaultAsync(x => Equals(x.Id, new RecipeId(id)));
        if (recipe is null) return TypedResults.NotFound();

        if (recipe.CreatorId != identity.UserId)
            return TypedResults.Forbid();

        var patchDto = new RecipePatch
        {
            RecipeName = recipe.Name.Value,
            RecipeDescription = recipe.Description.Value,
            CookingTime = recipe.CookingTime
        };

        patch.ApplyTo(patchDto);

        recipe.Name = new RecipeName(patchDto.RecipeName!);
        recipe.Description = new RecipeDescription(patchDto.RecipeDescription!);
        recipe.CookingTime = patchDto.CookingTime!.Value;

        await db.SaveChangesAsync();

        return TypedResults.Ok(recipe.ToCreatedResponse());
    }

    [Authorize]
    [ProducesResponseType<Accepted>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GenerateRecipe(
        [FromBody] RequestRecipeGeneration request,
        [FromServices] IMessageBus bus,
        [FromServices] IHttpContextAccessor httpContextAccessor,
        [FromServices] IUserIdentityContext identity)
    {
        var httpContext = httpContextAccessor.HttpContext;
        var baseUrl = $"{httpContext?.Request.Scheme}://{httpContext?.Request.Host}";
        var schemaUrl = $"{baseUrl}/openapi/v1.json";

        await bus.SendAsync(new Contracts.Messages.RequestRecipeGeneration(identity.UserId.Value, request.Prompt, schemaUrl));
        return TypedResults.Accepted("none");
    }
}
