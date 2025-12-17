namespace CookieRefactored.DataBase;

using CookieRefactored.Ingredient;
using CookieRefactored.Recipe;

public interface IDataBase
{
    void saveIngredients(List<Ingredient> ingredients);
    List<Ingredient> loadIngredients();
    void saveRecipe(Recipe recipe);
    void saveRecipes(List<Recipe> recipes);
    List<Recipe> loadRecipes();
}
