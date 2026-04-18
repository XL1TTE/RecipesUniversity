namespace Domain.Models;

public record struct CreatorId(string Value)
{
    public override string ToString() => Value;
};
