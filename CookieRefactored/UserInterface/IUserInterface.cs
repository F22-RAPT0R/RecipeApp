namespace CookieRefactored.UserInterface;

using CookieRefactored.Recipe;
using CookieRefactored.Ingredient;

public interface IUserInterface
{
    void displayMessage(string message);
    void displayRecipe(Recipe recipe);
    void displayRecipes(List<Recipe> recipes);
    string getRecipeName();
    List<int> getRecipeIngredients();
    void displayIngredient(Ingredient ingredient);
    void displayIngredients(List<Ingredient> ingredients);
}