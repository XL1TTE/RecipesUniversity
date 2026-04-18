using Domain.Models;
using SparseFields.Core;

namespace Persistence.Maps;

public sealed class RecipeMap : FieldMap<Recipe>
{
    public RecipeMap()
    {
        Map("id", x => x.Id.Value);
        Map("name", x => x.Name.Value);
        Map("description", x => x.Description.Value);
        Map("cookingTime", x => x.CookingTime);
        Map("ingredients", x => x.Ingredients);
        Map("allergens", x => x.Allergens);
    }
}

public sealed class RecipeIngredientMap : FieldMap<RecipeIngredient>
{
    public RecipeIngredientMap()
    {
        Map("id", x => x.Id);
        Map("recipeId", x => x.RecipeId.Value);
        Map("ingredientId", x => x.IngredientId.Value);
        Map("quantity", x => x.Quantity);
        Map("measurement", x => x.Measurement);
        Map("ingredient", x => x.Ingredient);
    }
}

public sealed class IngredientMap : FieldMap<Ingredient>
{
    public IngredientMap()
    {
        Map("id", x => x.Id.Value);
        Map("name", x => x.Name.Value);
    }
}

public sealed class AllergenMap : FieldMap<Allergen>
{
    public AllergenMap()
    {
        Map("id", x => x.Id.Value);
        Map("name", x => x.Name.Value);
    }
}
