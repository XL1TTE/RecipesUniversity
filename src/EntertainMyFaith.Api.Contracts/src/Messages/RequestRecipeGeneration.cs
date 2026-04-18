
namespace Api.Contracts.Messages;

public readonly record struct RequestRecipeGeneration(
    string? CreatorId,
    string Prompt,
    string OpenApiSchemaUrl);

public readonly record struct LogRecipeGeneration(string Log);
