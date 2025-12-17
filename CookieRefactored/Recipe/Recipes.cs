
namespace CookieRefactored.Recipe;

using CookieRefactored.UserInterface;
using CookieRefactored.DataBase;
public class Recipes
{
    IUserInterface userInterface;
    IDataBase dataBase;

    public Recipes(IUserInterface userInterface, IDataBase dataBase)
    {
        this.userInterface = userInterface;
        this.dataBase = dataBase;
    }

    public Recipe? add()
    {
        string name = userInterface.getRecipeName();
        var ingredients = userInterface.getRecipeIngredients();

        if (ingredients.Count != 0)
        {
            var recipe = new Recipe(name, ingredients);
            DataBase.saveRecipe(recipe);
            userInterface.displayMessage("Recipe added");
            return recipe;
        }
        else
        {
            userInterface.displayMessage("No ingredients have been selected. Recipe will not be saved");
            return null;
        }
    }
    
    public List<Recipe> all()
    {
        return dataBase.loadRecipes();
    }

    public void display()
    {
        userInterface.displayRecipes(all());
    }
}