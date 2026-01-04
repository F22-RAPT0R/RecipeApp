using CookieRefactored.INGREDIENT;

namespace CookieRefactored.USERINTERFACE;

public class IngredientConsoleUserInterface : ConsoleUserInterface<Ingredient>, IIngredientUserInterface
{
    const string HaltCommand = "halt";
    
    public ICollection<Ingredient> selectIngredients(ICollection<Ingredient> ingredients)
    {
        List<Ingredient> selectedIngredients=new();
        displayAll(ingredients);
        do
        {
            string? input = fetch("enter ingredient's row number(enter halt to quit):");
            if (input == HaltCommand)
                return selectedIngredients;
            if (int.TryParse(input, out int rowNumber) && 1 <= rowNumber && rowNumber <= ingredients.Count)
            {
                Ingredient selectedIngredient = ingredients.ElementAt(rowNumber-1);
                selectedIngredients.Add(selectedIngredient);
            }
            else
                display("invalid input, try again!");
            
        } while (true);
    }
}