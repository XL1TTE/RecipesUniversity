
namespace Worker.Tasks.Messages;

/// <summary>
/// Message signalising that recipe generation from prompt was requested
/// </summary>
/// <param name="Prompt">Recipe generation prompt</param>
public record RecipeGenerateRequested(
    string CreatorId,
    string Prompt,
    string OpenApiSchemaUrl
);

/// <summary>
/// Message signalising that recipe generation is over
/// </summary>
/// <param name="Json">Json representation of generated data</param>
public record RecipeGenerationCompleted(
    string CreatorId,
    string Json
);
