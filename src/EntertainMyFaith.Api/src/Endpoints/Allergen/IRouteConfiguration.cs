using EntertainMyFaith.Api.src.Middlewares.Filters;

namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeAllergens(this IEndpointRouteBuilder builder)
    {
        var root = builder.MapGroup("/allergen");

        root.MapPost("", AllergenEndpoints.CreateAllergen)
            .WithSummary("Create allergen")
            .WithDescription(
                $"""
                Validates the request and creates a new allergen record.
                On success, this endpoint will return the created allergen object.
                """);

        root.MapPatch("{id}", AllergenEndpoints.Patch).AddEndpointFilter<JsonPatchValidationFilter>()
            .WithSummary("Update allergen")
            .WithDescription(
                $"""
                Applies a JSON Patch document to update an existing allergen record.
                On success, this endpoint will return the updated allergen object.
                """);

        root.MapGet("{id}", AllergenEndpoints.GetById)
            .WithSummary("Get allergen by id")
            .WithDescription(
                $"""
                Tries to find an allergen with the provided id. If not found, returns NotFound.
                On success, this endpoint will return the allergen object.
                """);

        root.MapGet("", AllergenEndpoints.GetWithPagination)
            .WithSummary("Get allergens with pagination")
            .WithDescription(
                $"""
                Returns allergens using pagination with default sorting.
                """);

        root.MapDelete("{id}", AllergenEndpoints.Delete)
            .WithSummary("Delete allergen")
            .WithDescription(
                $"""
                Searches for the record by id and removes it if found.
                """);
    }
}
