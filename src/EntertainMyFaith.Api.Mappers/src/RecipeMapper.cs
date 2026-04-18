using Api.Contracts.Responses;
using Api.Contracts.TransferObjects;
using Domain.Models;
using Riok.Mapperly.Abstractions;

namespace Api.Mappers;

[Mapper]
[UseStaticMapper(typeof(AllergenMapper))]
[UseStaticMapper(typeof(AuthorMapper))]
[UseStaticMapper(typeof(RecipeMembersMapper))]
[UseStaticMapper(typeof(RecipeIngredientMapper))]
internal static partial class RecipeMapper
{
    [MapProperty(nameof(Recipe.Id), nameof(RecipeCreatedResponse.RecipeId))]
    [MapProperty(nameof(Recipe.Name), nameof(RecipeCreatedResponse.RecipeName))]
    [MapProperty(nameof(Recipe.Description), nameof(RecipeCreatedResponse.RecipeDescription))]
    internal static partial RecipeCreatedResponse ToCreatedResponse(this Recipe source);

    [MapProperty(nameof(Recipe.Id), nameof(RecipeExtended.Id))]
    [MapProperty(nameof(Recipe.Name), nameof(RecipeExtended.RecipeName))]
    [MapProperty(nameof(Recipe.Description), nameof(RecipeExtended.RecipeDescription))]
    internal static partial RecipeExtended ToExtendedRecipe(this Recipe source);
    internal static partial IQueryable<RecipeExtended> ToExtendedRecipeProjection(this IQueryable<Recipe> source);


    [MapProperty(nameof(Recipe.Name), nameof(RecipeLight.RecipeName))]
    [MapperIgnoreSource(nameof(Recipe.Ingredients))]
    [MapperIgnoreSource(nameof(Recipe.Allergens))]
    [MapperIgnoreSource(nameof(Recipe.Description))]
    [MapperIgnoreSource(nameof(Recipe.CookingTime))]
    [MapperIgnoreSource(nameof(Recipe.Author))]
    internal static partial RecipeLight ToLightRecipe(this Recipe source);

    internal static partial IQueryable<RecipeLight> ToLightRecipeProjection(this IQueryable<Recipe> source);

    internal static RecipesResponse ToRecipesResponse(this IEnumerable<Recipe> source)
        => new RecipesResponse(source.Select(x => x.ToLightRecipe()).ToArray());

    internal static IQueryable<object> ToSelectiveProjection(this IQueryable<Recipe> query, HashSet<string> include, HashSet<string> select)
        => query.Select(x => new
        {
            Id = select.Contains("id") ? x.Id.Value : null,
            Name = select.Contains("name") ? x.Name.Value : null,
            Allergens = include.Contains("allergens") ? x.Allergens.AsQueryable().Select(AllergenMapper.ToTransferObjectExpression).ToList() : null,
            Ingredients = include.Contains("ingredients") ? x.Ingredients.AsQueryable().Select(RecipeIngredientMapper.ToTransferObjectExpression).ToList() : null,
        });

}

internal static class RecipeMembersMapper
{

    internal static RecipeName MapName(string source) => new RecipeName(source);
    internal static string MapName(RecipeName source) => source.Value;
    internal static RecipeDescription MapDescription(string source) => new RecipeDescription(source);
    internal static string MapDescription(RecipeDescription source) => source.Value;
    internal static RecipeId MapId(string source) => new RecipeId(source);
    internal static string MapId(RecipeId source) => source.Value;
    internal static CreatorId MapCreatorId(string source) => new CreatorId(source);
    internal static string MapCreatorId(CreatorId source) => source.Value;
}
