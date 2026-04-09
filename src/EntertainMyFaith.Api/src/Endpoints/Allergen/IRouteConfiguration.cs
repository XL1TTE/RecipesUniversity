namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeAllergens(this IEndpointRouteBuilder builder)
    {
        var root = builder.MapGroup("/allergen");

        root.MapPost("", AllergenEndpoints.CreateAllergen);
        root.MapGet("{id}", AllergenEndpoints.GetById);
        root.MapGet("", AllergenEndpoints.GetWithPagination);
        root.MapDelete("{id}", AllergenEndpoints.Delete);
    }
}
