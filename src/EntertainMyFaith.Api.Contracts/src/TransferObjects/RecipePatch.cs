namespace Api.Contracts.TransferObjects;

internal record RecipePatch
{
    public string? RecipeName { get; set; }
    public string? RecipeDescription { get; set; }
    public TimeSpan? CookingTime { get; set; }
}
