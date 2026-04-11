using Api.Contracts.Requests;
using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Persistence;
using Api.Mappers;
using Microsoft.EntityFrameworkCore;
using Api.Contracts.Responses;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

namespace Api.Endpoints;

internal static class AllergenEndpoints
{
    [ProducesResponseType<Allergen>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> CreateAllergen(
        [FromBody] CreateAllergenRequest request,
        [FromServices] IValidator<CreateAllergenRequest> validator,
        [FromServices] AppDbContext db)
    {
        var validation = await validator.ValidateAsync(request);
        if (validation.IsValid is false)
            return TypedResults.ValidationProblem(validation.ToDictionary());

        var allergen = Allergen.CreateNew(
            name: new AllergenName(request.Name)
        );

        var created = db.Allergens.Add(allergen);
        await db.SaveChangesAsync();

        return TypedResults.Ok(created.Entity.ToCreatedResponse());
    }

    [ProducesResponseType<AllergenUpdatedResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<NotFound>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> Patch(
    [FromRoute] string id,
    [FromBody] JsonPatchDocument<Contracts.TransferObjects.AllergenPatch> patch,
    [FromServices] IValidator<Contracts.TransferObjects.AllergenPatch> validator,
    [FromServices] AppDbContext db)
    {
        var allergen = await db.Allergens.FirstOrDefaultAsync(x => Equals(x.Id, new AllergenId(id)));

        if (allergen is null) return TypedResults.NotFound();

        var patched = allergen.ToPatchObject();
        patch.ApplyTo(patched);

        var validation = validator.Validate(patched);
        if (validation.IsValid == false) return TypedResults.ValidationProblem(validation.ToDictionary());

        patched.ApplyPatch(allergen);

        await db.SaveChangesAsync();

        return TypedResults.Ok(allergen.ToUpdatedResponse());
    }

    [ProducesResponseType<Allergen>(StatusCodes.Status200OK)]
    [ProducesResponseType<NotFound>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetById(
        [FromRoute] string id,
        [FromServices] AppDbContext db)
    {
        var allergen = await db.Allergens.FirstOrDefaultAsync(x => Equals(x.Id, new AllergenId(id)));

        if (allergen is null) return TypedResults.NotFound();

        return TypedResults.Ok(allergen.ToTransferObject());
    }

    [ProducesResponseType<Allergen>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> GetWithPagination(
    [FromServices] AppDbContext db, 
    [FromQuery] int skip = 0,
    [FromQuery] int take = 10)
    {
        var allergens = db.Allergens.Skip(skip).Take(take).AsNoTracking();

        return TypedResults.Ok(allergens.ToAllergensResponse());
    }

    [ProducesResponseType<Allergen>(StatusCodes.Status200OK)]
    [ProducesResponseType<InternalServerError>(StatusCodes.Status500InternalServerError)]
    internal static async Task<IResult> Delete(
        [FromRoute] string id,
        [FromServices] AppDbContext db)
    {
        var allergen = await db.Allergens.FirstOrDefaultAsync(x => Equals(x.Id, new AllergenId(id)));
        if(allergen is not null) db.Allergens.Remove(allergen);

        await db.SaveChangesAsync();

        return TypedResults.Ok();
    }
}
