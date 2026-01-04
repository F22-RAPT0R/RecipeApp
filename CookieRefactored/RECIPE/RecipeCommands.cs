using CookieRefactored.INGREDIENT;

namespace CookieRefactored.RECIPE;

public class RecipeCommands
{
    public Recipe createRecipe(string name, ICollection<Ingredient> ingredients)
    {
        return new() { Name = name, Ingredients = ingredients };
    }
}