
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Api.Configuration;

internal sealed class ApiDocumentIntroTransformer : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(
        OpenApiDocument document, 
        OpenApiDocumentTransformerContext context, 
        CancellationToken cancellationToken)
    {
        document.Info.Title = "Recipies Api Documentation";
        document.Info.Description = $"""
        A RESTful JSON API to create, retrieve, update, and manage recipes. 
        Focuses on clear, consistent resources, validation, and extensible metadata (tags, diet, cuisine, nutrition). 
        Authentication via bearer token; responses use standard HTTP status codes.
        """;
    }
}
