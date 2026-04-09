using Api.Contracts.Responses;
using Api.Contracts.TransferObjects;
using Domain.Models;
using Riok.Mapperly.Abstractions;

namespace Api.Mappers;

[Mapper]
[UseStaticMapper(typeof(AllergenMapper))]
[UseStaticMapper(typeof(RecipeMembersMapper))]
[UseStaticMapper(typeof(RecipeIngredientMapper))]
internal static partial class RecipeMapper
{
    [MapProperty(nameof(Recipe.Id), nameof(RecipeCreatedResponse.RecipeId))]
    [MapProperty(nameof(Recipe.Name), nameof(RecipeCreatedResponse.RecipeName))]
    internal static partial RecipeCreatedResponse ToCreatedResponse(this Recipe source);

    [MapProperty(nameof(Recipe.Id), nameof(RecipeExtended.Id))]
    [MapProperty(nameof(Recipe.Name), nameof(RecipeExtended.RecipeName))]
    internal static partial RecipeExtended ToExtendedRecipe(this Recipe source);

    [MapProperty(nameof(Recipe.Id), nameof(RecipeExtended.Id))]
    [MapProperty(nameof(Recipe.Name), nameof(RecipeExtended.RecipeName))]
    [MapperIgnoreSource(nameof(Recipe.Ingredients))]
    [MapperIgnoreSource(nameof(Recipe.Allergens))]
    internal static partial RecipeLight ToLightRecipe(this Recipe source);

    internal static RecipesResponse ToRecipesResponse(this IEnumerable<Recipe> source)
        => new RecipesResponse(source.Select(x => x.ToLightRecipe()).ToArray());
}

internal static class RecipeMembersMapper
{

    internal static RecipeName MapName(string source) => new RecipeName(source);
    internal static string MapName(RecipeName source) => source.Value;
    internal static RecipeId MapId(string source) => new RecipeId(source);
    internal static string MapId(RecipeId source) => source.Uuid;
}
