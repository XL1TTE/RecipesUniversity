using System.Text.Json;
using Api.Contracts.Messages;
using Api.Contracts.Requests;
using Api.Mappers;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Wolverine.Attributes;

namespace Api.Handlers;

public interface RecipeGenerationLogger;

[WolverineHandler]
public static class RecipeGenerationCompletedHandler
{
    public static async Task Handle(
        RecipeGenerationCompleted message,
        AppDbContext db,
        ILogger<RecipeGenerationLogger> logger)
    {
        logger.LogInformation("Processing recipe generation");

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        var data = JsonSerializer.Deserialize<RecipeGenerationData>(message.Json, options);
        if(data is null)
        {
            logger.LogError($"Agent response was incorrect, and we unable to deserialize it to {nameof(RecipeGenerationData)}.\n\tResponse was: {message.Json}");
            return;
        }

        var creatorId = new CreatorId(message.creatorId);
        var recipe = Recipe.CreateNew(
            name: new RecipeName(data.RecipeCreateRequest.RecipeName),
            description: new RecipeDescription(data.RecipeCreateRequest.RecipeDescription),
            cookingTime: data.RecipeCreateRequest.CookingTime,
            creatorId: creatorId
        );
        db.Recipes.Add(recipe);

        // Step 1: Create/find allergens and attach to recipe
        var allergenNames = data.AllergensToCreate.Select(x => x.Name).ToList();
        var existingAllergens = await db.Allergens.Where(x => allergenNames.Contains(x.Name.Value)).ToDictionaryAsync(x => x.Name.Value);

        foreach (var allergenData in data.AllergensToCreate)
        {
            if (existingAllergens.TryGetValue(allergenData.Name, out var existing))
            {
                recipe.Allergens.Add(existing);
                continue;
            }

            var allergen = Allergen.CreateNew(new AllergenName(allergenData.Name), creatorId);
            db.Allergens.Add(allergen);
            recipe.Allergens.Add(allergen);

            logger.LogInformation("Created allergen: {Name}", allergenData.Name);
        }

        // Step 2: Create/find ingredients
        var ingredientNames = data.IngredientsToCreate.Select(x => x.Name).ToList();
        var existingIngredients = await db.Ingredients.Where(x => ingredientNames.Contains(x.Name.Value)).ToDictionaryAsync(x => x.Name.Value);

        foreach (var ingredientData in data.IngredientsToCreate)
        {
            IngredientId ingredientId;

            if (existingIngredients.TryGetValue(ingredientData.Name, out var existing))
            {
                ingredientId = existing.Id;
            }
            else
            {
                var ingredient = Ingredient.CreateNew(new IngredientName(ingredientData.Name), creatorId);
                var created = db.Ingredients.Add(ingredient);
                ingredientId = created.Entity.Id;
            }
            var attachment = new AttachIngredientToRecipe(
              IngredientId: ingredientId.Value,
              Quantity: ingredientData.Quantity,
              Measurement: ingredientData.Measurement
            );
            
            db.RecipeIngredients.Add(attachment.AttachToRecipe(recipe.Id));

            logger.LogInformation("Created ingredient: {Name}", ingredientData.Name);
        }

        await db.SaveChangesAsync();

        logger.LogInformation("Recipe created successfully: {RecipeId}", recipe.Id.Value);
    }
}
