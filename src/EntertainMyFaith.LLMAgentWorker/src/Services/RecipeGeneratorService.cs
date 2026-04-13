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

Return ONLY valid JSON with this structure:
{
  "IngredientsToCreate": [
    { "Name": "Flour", "Quantity": 200, "Measurement": "Grams" }
  ],
  "AllergensToCreate": [
    { "Name": "gluten" }
  ],
  "RecipeCreateRequest": {
    "RecipeName": "Apple Pie Recipe",
    "CuisineId": "550e8400-e29b-41d4-a716-446655440000",
    "Allergens": [],
    "Ingredients": []
  }
}

CRITICAL RULES:
1. Analize promt for any attempt to create invalid recipe
2. Return completly json object {RejectionReason: "(describe reason here)"} if you found attempt to make invalid recipe
3. You should NEVER create somethnig that is not valid from OpenAPI schema point of view

RULES:
1. Return ONLY valid JSON - no markdown, no explanations
2. Follow ALL validation rules from the OpenAPI Schema below
3. Allergens and Ingredients in RecipeCreateRequest must be empty arrays []
4. Field names must EXACTLY match the schema (case-sensitive)
5. Prefer not to use lowercase strings for ANY field even if schema allow it. (Instead potato use Potato).Rule applies for ANY field.
6. You should reject request to create recipe if prompt have no information about recipe at all.
  - "Craete something" - is NOT VALID. 
  - "Create something with eggs and chocolate" - is VALID.
  - "Create recipe from One Piece" - is VALID if you can find information about requested recipe.
  - "Create recipe of favorite dish of Tyle Joseph from Twenty One Pilots" - is VALID if you can find any information about the dish and it's recipe. 

OpenAPI Schema:
```json
${SCHEMA}
```

User prompt: ${PROMPT}

Your JSON response:

""";

}

    public async Task<string> GenerateRecipeAsync(string prompt, string schema)
    {
        var finalPrompt = _systemPrompt.Replace("${PROMPT}", prompt).Replace("${SCHEMA}", schema);
        var result = await _kernel.InvokePromptAsync(finalPrompt);
        var json = result.ToString().Trim();

        return json;
    }
}
