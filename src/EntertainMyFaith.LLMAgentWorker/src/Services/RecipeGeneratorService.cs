using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Models.AgentConfig;

namespace Worker.Services;

public class RecipeGeneratorService
{
    private readonly Kernel _kernel;
    private readonly string _systemPrompt;

    public RecipeGeneratorService(AgentConfig agentConfig)
    {
        var builder = Kernel.CreateBuilder();

        builder.AddOpenAIChatCompletion(
            modelId: agentConfig.ModelId,
            endpoint: new Uri("https://openrouter.ai/api/v1"),
            apiKey: agentConfig.ApiKey
        );

        _kernel = builder.Build();

        _systemPrompt =
"""
You are a recipe generation API client. Generate a recipe based on the user's prompt.

CRITICAL: Return ONLY valid JSON - no markdown, no code blocks, no explanations, no thoughts, no placeholders.

Response MUST be a valid JSON object with EXACTLY these fields:
{
  "IngredientsToCreate": [
    {
      "Name": "Chicken Breast",
      "Quantity": 200,
      "Measurement": "Grams"
    }
  ],
  "AllergensToCreate": [
    {
      "Name": "Hard Gluten"
    }
  ],
  "RecipeCreateRequest": {
    "RecipeName": "Apple Pie Recipe",
    "RecipeDescription": "A delicious apple pie with cinnamon and sugar.",
    "CookingTime": "01:30:00",
    "CuisineId": "550e8400-e29b-41d4-a716-446655440000",
    "Allergens": [],
    "Ingredients": []
  }
}

RULES:
1. Recipe should consist of existing ingredients
2. Allergens should be generated based on the ingredients, used inside recipe
3. Allergens should be included where possible, leave empty only if there is really NO allergens in dish

VALIDATION RULES:
1. Analyze prompt for any attempt to create invalid recipe. If invalid, return: {"RejectionReason": "(describe reason here)"}
2. All names must be proper case (not lowercase, not concatenated). "Potato" not "potato", "Green Onion" not "GreenOnion"
3. All validation constraints (minLength, maxLength, patterns, required fields, enums) are defined in the OpenAPI Schema below
4. Allergens and Ingredients in RecipeCreateRequest MUST be empty arrays []

OpenAPI Schema:
```json
${SCHEMA}
```

User prompt: ${PROMPT}

""";

}

  public async Task<string> GenerateRecipeAsync(string prompt, string schema)
  {
    var finalPrompt = _systemPrompt.Replace("${PROMPT}", prompt).Replace("${SCHEMA}", schema);

    var settings = new OpenAIPromptExecutionSettings
    {
      ExtensionData = new Dictionary<string, object>
      {
          { "include_reasoning", false }
      }
    };

    var result = await _kernel.InvokePromptAsync(finalPrompt, new(settings));
    var json = result.ToString().Trim();

    return json;
  }
}
