using CookieRefactored.RECIPE;
using CookieRefactored.USERINTERFACE;
using CookieRefactored.COOKIEAPP;
using CookieRefactored.DATABASE;
using CookieRefactored.INGREDIENT;

public class Program
{
    public static void Main(string[] args)
    {
        // IDataBase<Recipe> recipeDb = new RamDataBase<Recipe>();
        IDataBase<Recipe> recipeDb = new JsonDataBase<Recipe>($"/mnt/Z/C#/project/006_COOKIE/CookieRefactored/myDb.json");
        IDataBase<Ingredient> ingredientDb = new RamDataBase<Ingredient>();
        IngredientHelper.populateDb(ingredientDb);
        RecipesRepo recipesRepo = new(recipeDb);
        IngredientsRepo ingredientsRepo = new(ingredientDb);
        IRecipeUserInterface recipeUi = new RecipeConsoleUserInterface();
        IIngredientUserInterface ingredientUi=new IngredientConsoleUserInterface();
        RecipeCommands recipeCommands=new RecipeCommands();

        App app = new(recipesRepo, ingredientsRepo, recipeUi, ingredientUi, recipeCommands);
        app.run();
    }
}