using Api.Contracts.TransferObjects;
using Riok.Mapperly.Abstractions;

namespace Api.Mappers;

[Mapper]
internal static partial class AuthorMapper
{
    internal static partial Api.Contracts.TransferObjects.Author ToTransferObject(this Domain.Models.Author source);
}
