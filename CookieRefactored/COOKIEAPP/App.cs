using CookieRefactored.INGREDIENT;
using CookieRefactored.RECIPE;
using CookieRefactored.USERINTERFACE;

namespace CookieRefactored.COOKIEAPP;

public class App
{
    RecipesRepo _recipesRepo;
    IngredientsRepo _ingredientsRepo;
    IRecipeUserInterface _recipeUi;
    IIngredientUserInterface _ingredientUi;
    RecipeCommands _recipeCommands;


    public App(RecipesRepo recipesRepo, IngredientsRepo ingredientsRepo, IRecipeUserInterface recipeUi, IIngredientUserInterface ingredientUi, RecipeCommands recipeCommands)
    {
        _recipesRepo = recipesRepo;
        _ingredientsRepo = ingredientsRepo;
        _recipeUi = recipeUi;
        _ingredientUi = ingredientUi;
        _recipeCommands = recipeCommands;
    }

    public void run()
    {
        ICollection<Recipe> recipes=_recipesRepo.readAll();
        ICollection<Ingredient>  ingredients=_ingredientsRepo.readAll();
        _recipeUi.displayAll(recipes);
        
        while (true)
        {
            string recipeName = _recipeUi.getName();
            ICollection<Ingredient> selectedIngredients = _ingredientUi.selectIngredients(ingredients);
            Recipe newRecipe = _recipeCommands.createRecipe(recipeName, selectedIngredients);
            _recipesRepo.add(newRecipe);
            _recipeUi.display($"{newRecipe.Name} successfully added.");
        }
    }
}
