using Api.Contracts.Responses;
using Domain.Models;
using Riok.Mapperly.Abstractions;

namespace Api.Mappers;

[Mapper]
[UseStaticMapper(typeof(AllergenMembersMapper))]
internal static partial class AllergenMapper
{
    [MapProperty(nameof(Allergen.Id), nameof(AllergenCreatedResponse.AllergenId))]
    [MapProperty(nameof(Allergen.Name), nameof(AllergenCreatedResponse.AllergenName))]
    internal static partial AllergenCreatedResponse ToCreatedResponse(this Allergen source);

    [MapProperty(nameof(Allergen.Name), nameof(Contracts.TransferObjects.Allergen.AllergenName))]
    internal static partial Contracts.TransferObjects.Allergen ToTransferObject(this Allergen source);

    internal static AllergensResponse ToAllergensResponse(this IEnumerable<Allergen> source)
        => new AllergensResponse(source.Select(x => x.ToTransferObject()).ToArray());
}

internal static class AllergenMembersMapper
{
    internal static AllergenName MapName(string source) => new AllergenName(source);
    internal static string MapName(AllergenName source) => source.Value;
    internal static AllergenId MapId(string source) => new AllergenId(source);
    internal static string MapId(AllergenId source) => source.Uuid;
}
