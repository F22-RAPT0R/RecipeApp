namespace CookieRefactored.UserInterface;

using CookieRefactored.Ingredient;
using CookieRefactored.Recipe;
using static System.Console;

public class ConsoleInterface : IUserInterface
{
    public void displayMessage(string message)
    {
        WriteLine(message); 
    }

    public void displayRecipe(Recipe recipe)
    {
        WriteLine($"{recipe.name}'s recipe");

        int i = 1;
        foreach (var ingredient in recipe.ingredients)
        {
            WriteLine($"{i++}. {Ingredients.getByID(ingredient).name}");
        }

        WriteLine();
    }

    public void displayRecipes(List<Recipe> recipes)
    {
        if (recipes.Count != 0)
        {
            foreach (var recipe in recipes)
            {
                this.displayRecipe(recipe);
            }
        }
        else
        {
            WriteLine("no recipes found");
        }
    }

    public string getRecipeName()
    {
        WriteLine("enter recipe's name:");
        return ReadLine();
    }

    public List<int> getRecipeIngredients()
    {
        List<int> ids = new();

        Ingredients.display();

        do
        {
            WriteLine("enter ingredient id:(enter q to quit)");
            string input = ReadLine();
            if (input == "q")
                return ids;
            if (int.TryParse(input, out int id) && Ingredients.getIds().Contains(id))
                ids.Add(id);
            else
                WriteLine("invalid id, try again");
        }
        while (true);
    }
    
    public void displayIngredient(Ingredient ingredient)
    {
        WriteLine($"{ingredient.id}. {ingredient.name}: {ingredient.instruction}");
    }

    public void displayIngredients(List<Ingredient> ingredients)
    {
        if (ingredients.Count != 0)
        {
            foreach (var ingredient in ingredients)
            {
                this.displayIngredient(ingredient);
            }
        }
        else
        {
            WriteLine("no ingredients found");
        }
    }
}
