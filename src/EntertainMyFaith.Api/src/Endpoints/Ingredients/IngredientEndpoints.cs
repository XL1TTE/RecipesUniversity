using Api.Contracts.Requests;
using Api.Contracts.Responses;
using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Persistence;
using Api.Mappers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Api.Contracts.TransferObjects;
using SparseFields.EntityFrameworkCore.Postgres;
using Microsoft.AspNetCore.Authorization;
using Api.Auth;

namespace Api.Endpoints;

internal static class IngredientEndpoints
{
    [Authorize]
    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> CreateIngredient(
    [FromBody] CreateIngredientRequest request,
    [FromServices] IValidator<CreateIngredientRequest> validator,
    [FromServices] AppDbContext db,
    [FromServices] IUserIdentityContext identity)
    {
        var validation = await validator.ValidateAsync(request);
        if (validation.IsValid is false)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var ingredient = Domain.Models.Ingredient.CreateNew(
            name: new IngredientName(request.Name),
            creatorId: identity.UserId
        );
        
        var created = db.Ingredients.Add(ingredient);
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
        var ingredient = await db.Ingredients.FirstOrDefaultAsync(x => Equals(x.Id, new IngredientId(id)));

        if (ingredient is null) return TypedResults.NotFound();

        return TypedResults.Ok(ingredient.ToTransferObject());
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
        var ingredient = await db.Ingredients.FirstOrDefaultAsync(x => Equals(x.Id, new IngredientId(id)));
        if (ingredient is null) return TypedResults.NotFound();

        if (ingredient.CreatorId != identity.UserId) return TypedResults.Forbid();

        db.Ingredients.Remove(ingredient);

        await db.SaveChangesAsync();

        return TypedResults.Ok();
    }

    [Authorize]
    [ProducesResponseType<IngredientUpdatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ForbidHttpResult>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<NotFound>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> Patch(
    [FromRoute] string id,
    [FromBody] JsonPatchDocument<IngredientPatch> patch,
    [FromServices] IValidator<IngredientPatch> validator,
    [FromServices] AppDbContext db,
    [FromServices] IUserIdentityContext identity)
    {
        var ingredient = await db.Ingredients.FirstOrDefaultAsync(x => Equals(x.Id, new IngredientId(id)));

        if (ingredient is null) return TypedResults.NotFound();

        if (ingredient.CreatorId != identity.UserId) return TypedResults.Forbid();

        var patched = ingredient.ToPatchObject();
        patch.ApplyTo(patched);

        var validation = validator.Validate(patched);
        if (validation.IsValid == false) return TypedResults.ValidationProblem(validation.ToDictionary());

        patched.ApplyPatch(ingredient);

        await db.SaveChangesAsync();

        return TypedResults.Ok(ingredient.ToUpdatedResponse());
    }

    [ProducesResponseType<RecipeCreatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetWithPagination(
    [FromServices] AppDbContext db, 
    [FromQuery] int skip = 0,
    [FromQuery] int take = 10)
    {
        var ingredients = await db.Ingredients.Skip(skip).Take(take).AsNoTracking().ToListAsync();

        return TypedResults.Ok(ingredients.ToIngredientsResponse());
    }

    [ProducesResponseType<ICollection<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetRecipes(
        [FromRoute] string id,
        [FromQuery] QueryArray? include,
        [FromQuery] QueryArray? select,
        [FromServices] AppDbContext db)
    {
        select ??= new QueryArray(["name", "id", "ingredients.ingredient.name", "ingredients.measurement", "ingredients.quantity"]);

        var ids = db.RecipeIngredients
            .Where(x => Equals(x.IngredientId, new IngredientId(id)))
            .AsNoTracking()
            .Select(x => x.RecipeId);

        var recipes = db.Recipes
            .Where(x => ids.Contains(x.Id))
            .Project(select, splitQuery: true);

        // .ToSelectiveProjection(
        //     include: include?.Select(x => x.ToLowerInvariant()).ToHashSet() ?? [],
        //     select: select?.Select(x => x.ToLowerInvariant()).ToHashSet() ?? []
        // );

        return TypedResults.Ok(await recipes.ToListAsync());
    }
}
