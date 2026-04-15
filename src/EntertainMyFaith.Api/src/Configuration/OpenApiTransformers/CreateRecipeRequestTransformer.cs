
using System.Text.Json.Nodes;
using Api.Contracts.Requests;
using Api.Contracts.TransferObjects;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Api.Configuration;

/// <summary>
/// Enforces a fixed enum constraint on the <c>Measurement</c> field of
/// <see cref="AttachIngredientToRecipe"/> in the generated OpenAPI schema.
///
/// This keeps the schema correct even if the C# property type is later changed
/// from the <c>Measurement</c> enum to <c>string</c>: the transformer always
/// overwrites the property schema with an explicit string-typed enum whose
/// values are derived directly from the <see cref="Measurement"/> enum members.
/// </summary>
internal sealed class CreateRecipeRequestTransformer : IOpenApiSchemaTransformer
{
    // Enum values are read once at startup so the schema stays in sync with
    // the Measurement enum without any manual maintenance here.
    private static readonly IList<JsonNode> MeasurementEnumValues =
        Enum.GetNames<Measurement>()
            .Select(name => (JsonNode)JsonValue.Create(name))
            .ToList();

    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(AttachIngredientToRecipe))
            return Task.CompletedTask;

        if (schema.Properties is null || !schema.Properties.TryGetValue("measurement", out var measurementSchemaBase))
            return Task.CompletedTask;

        // The dictionary value is IOpenApiSchema; cast to the concrete type to mutate it.
        if (measurementSchemaBase is not OpenApiSchema measurementSchema)
            return Task.CompletedTask;

        measurementSchema.Enum = MeasurementEnumValues;

        return Task.CompletedTask;
    }
}
