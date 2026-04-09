using Api.Contracts.Responses;
using Domain.Models;
using Riok.Mapperly.Abstractions;

namespace Api.Mappers;

[Mapper]
[UseStaticMapper(typeof(IngredientMembersMapper))]
internal static partial class IngredientMapper
{
    internal static Ingredient ToDomain(this Contracts.TransferObjects.Ingredient source) 
        => Ingredient.Restore(new IngredientId(source.Id), new IngredientName(source.IngredientName));

    [MapProperty(nameof(Ingredient.Name), nameof(Contracts.TransferObjects.Ingredient.IngredientName))]
    internal static partial Contracts.TransferObjects.Ingredient ToTransferObject(this Ingredient source);

    [MapProperty(nameof(Ingredient.Name), nameof(IngredientCreatedResponse.IngredientName))]
    [MapProperty(nameof(Ingredient.Id), nameof(IngredientCreatedResponse.IngredientId))]
    internal static partial IngredientCreatedResponse ToCreatedResponse(this Ingredient source);
    
    internal static IngredientsResponse ToIngredientsResponse(this IEnumerable<Ingredient> source) 
        => new IngredientsResponse(source.Select(x => x.ToTransferObject()).ToArray());
}

internal static class IngredientMembersMapper
{
    
    internal static IngredientName MapName(string source) => new IngredientName(source);
    internal static string MapName(IngredientName source) => source.Value;
    internal static IngredientId MapId(string source) => new IngredientId(source);
    internal static string MapId(IngredientId source) => source.Uuid;
}
