using CookieRefactored.INGREDIENT;

namespace CookieRefactored.USERINTERFACE;

public interface IIngredientUserInterface : IUserInterface<Ingredient>
{
    ICollection<Ingredient> selectIngredients(ICollection<Ingredient> ingredients);
}