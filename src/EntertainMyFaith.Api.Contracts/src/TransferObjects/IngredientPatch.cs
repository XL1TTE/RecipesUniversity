namespace Api.Contracts.TransferObjects;

internal record IngredientPatch
{
    public string IngredientName { get; set; } = String.Empty;
}
