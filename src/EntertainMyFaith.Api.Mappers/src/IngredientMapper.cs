using Api.Contracts.Responses;
using Domain.Models;
using Riok.Mapperly.Abstractions;

namespace Api.Mappers;

[Mapper]
[UseStaticMapper(typeof(IngredientMembersMapper))]
internal static partial class IngredientMapper
{
    internal static Ingredient ToDomain(this Contracts.TransferObjects.Ingredient source)
        => Ingredient.Restore(new IngredientId(source.Id), new IngredientName(source.IngredientName), new CreatorId(source.CreatorId));

    [MapProperty(nameof(Ingredient.Name), nameof(Contracts.TransferObjects.Ingredient.IngredientName))]
    internal static partial Contracts.TransferObjects.Ingredient ToTransferObject(this Ingredient source);
    internal static partial IQueryable<Contracts.TransferObjects.Ingredient> ToTransferObjectProjection(this IQueryable<Ingredient> source);


    [MapperIgnoreSource(nameof(Ingredient.Id))]
    [MapperIgnoreSource(nameof(Ingredient.CreatorId))]
    [MapProperty(nameof(Ingredient.Name), nameof(Contracts.TransferObjects.IngredientPatch.IngredientName))]
    internal static partial Contracts.TransferObjects.IngredientPatch ToPatchObject(this Ingredient source);
    internal static partial IQueryable<Contracts.TransferObjects.IngredientPatch> ToPatchObject(this IQueryable<Ingredient> source);

    [MapProperty(nameof(Contracts.TransferObjects.IngredientPatch.IngredientName), nameof(Ingredient.Name))]
    internal static partial void ApplyPatch(this Contracts.TransferObjects.IngredientPatch patch, Ingredient target);


    [MapProperty(nameof(Ingredient.Name), nameof(IngredientCreatedResponse.IngredientName))]
    [MapProperty(nameof(Ingredient.Id), nameof(IngredientCreatedResponse.IngredientId))]
    internal static partial IngredientCreatedResponse ToCreatedResponse(this Ingredient source);

    [MapProperty(nameof(Ingredient.Name), nameof(IngredientCreatedResponse.IngredientName))]
    [MapProperty(nameof(Ingredient.Id), nameof(IngredientCreatedResponse.IngredientId))]
    internal static partial IngredientUpdatedResponse ToUpdatedResponse(this Ingredient source);

    internal static IngredientsResponse ToIngredientsResponse(this IEnumerable<Ingredient> source) 
        => new IngredientsResponse(source.Select(x => x.ToTransferObject()).ToArray());
}

internal static class IngredientMembersMapper
{
    
    internal static IngredientName MapName(string source) => new IngredientName(source);
    internal static string MapName(IngredientName source) => source.Value;
    internal static IngredientId MapId(string source) => new IngredientId(source);
    internal static string MapId(IngredientId source) => source.Value;
}
