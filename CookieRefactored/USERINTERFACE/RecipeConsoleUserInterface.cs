using CookieRefactored.RECIPE;

namespace CookieRefactored.USERINTERFACE;

public class RecipeConsoleUserInterface : ConsoleUserInterface<Recipe>, IRecipeUserInterface
{
    public string getName()
    {
        while (true)
        {
            string? name=fetch("Recipe Name: ");
            if (!string.IsNullOrWhiteSpace(name))
                return name;
            display("invalid recipe name, try again!");
        }
    }
}