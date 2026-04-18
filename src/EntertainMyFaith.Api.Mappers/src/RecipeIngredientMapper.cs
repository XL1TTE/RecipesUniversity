
using System.Diagnostics;
using System.Linq.Expressions;
using Api.Contracts.Requests;
using Domain.Models;
using Riok.Mapperly.Abstractions;

namespace Api.Mappers;

[Mapper]
[UseStaticMapper(typeof(IngredientMapper))]
internal static partial class RecipeIngredientMapper
{

    [MapperIgnoreSource(nameof(RecipeIngredient.Id))]
    [MapperIgnoreSource(nameof(RecipeIngredient.RecipeId))]
    [MapperIgnoreSource(nameof(RecipeIngredient.IngredientId))]
    internal static partial Contracts.TransferObjects.RecipeIngredient ToTransferObject(this RecipeIngredient source);

    internal static partial IQueryable<Contracts.TransferObjects.RecipeIngredient> ToTransferObjectProjection(this IQueryable<RecipeIngredient> source);

    internal static Expression<Func<RecipeIngredient, Contracts.TransferObjects.RecipeIngredient>> ToTransferObjectExpression { get; } = (source) => new Contracts.TransferObjects.RecipeIngredient
    {
        Quantity = source.Quantity,
        Measurement = (Contracts.TransferObjects.Measurement)source.Measurement,
        Ingredient = source.Ingredient.ToTransferObject()
    };

    internal static RecipeIngredient AttachToRecipe(this AttachIngredientToRecipe source, RecipeId recipeId) 
        => RecipeIngredient.CreateNew(
            recipe: recipeId, 
            ingredient: new IngredientId(source.IngredientId), 
            quantity: source.Quantity,
            measurement: Enum.Parse<Contracts.TransferObjects.Measurement>(source.Measurement).ToDomain());

    internal static Measurement ToDomain(this Contracts.TransferObjects.Measurement source) => source switch
    {
        Contracts.TransferObjects.Measurement.Grams => Measurement.Grams,
        Contracts.TransferObjects.Measurement.Milliliters => Measurement.Milliliters,
        Contracts.TransferObjects.Measurement.Pieces => Measurement.Pieces,
        _ => throw new UnreachableException(),
    };
}
