
namespace Api.Contracts.Requests;

/// <summary>
/// Contains prompt from witch agent will attempt to generate recipe
/// </summary>
/// <param name="Prompt">Promt from which recipe will be generated</param>
public readonly record struct RequestRecipeGeneration(string Prompt); 
