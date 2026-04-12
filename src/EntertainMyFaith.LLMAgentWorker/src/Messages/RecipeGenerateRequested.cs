
namespace Worker.Tasks.Messages;

/// <summary>
/// Message signalising that recipe generation from prompt was requested
/// </summary>
/// <param name="Prompt">Recipe generation prompt</param>
public record RecipeGenerateRequested(
    string Prompt
);
