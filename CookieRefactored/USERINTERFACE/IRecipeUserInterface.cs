using CookieRefactored.INGREDIENT;
using CookieRefactored.RECIPE;

namespace CookieRefactored.USERINTERFACE;

public interface IRecipeUserInterface : IUserInterface<Recipe>
{
    public string getName();
}