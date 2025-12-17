namespace CookieRefactored.CookieApp;

using CookieRefactored.Recipe;
using CookieRefactored.UserInterface;

public class App
{
    Recipes recipes;
    IUserInterface userInterface;

    public App(Recipes recipes, IUserInterface userInterface)
    {
        this.recipes = recipes;
        this.userInterface = userInterface;
    }

    public void run()
    {
        while (true)
        {
            userInterface.displayRecipes(recipes.);
            recipes.add();
        }
    }
}
