using CookieRefactored.UserInterface;

namespace CookieRefactored.Recipe;

public class Recipe
{
    public string name;
    public List<int> ingredients = new List<int>();    // IDs of ingredients
    IUserInterface userInterface;

    public Recipe(string name, List<int> ingredients, IUserInterface userInterface=null)
    {
        this.name = name;
        this.ingredients = ingredients;
        this.userInterface = userInterface is null ? new ConsoleInterface() : userInterface;
    }
}
