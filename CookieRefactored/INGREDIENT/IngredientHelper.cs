using CookieRefactored.DATABASE;
using CookieRefactored.INGREDIENT;

namespace CookieRefactored.INGREDIENT;

public class IngredientHelper
{
    public static void populateDb(IDataBase<Ingredient> ingredientsDb)
    {
        ICollection<Ingredient> ingredients = new List<Ingredient>()
        {
            new Ingredient(){Name="flour", Instruction="flour's instruction"},
            new Ingredient(){Name="egg", Instruction="egg's instruction"},
            new Ingredient(){Name="sumaq", Instruction="sumaq's instruction"},
            new Ingredient(){Name="salt", Instruction="salt's instruction"},
            new Ingredient(){Name="pepper", Instruction="pepper's instruction"},
            new Ingredient(){Name="onion", Instruction="onion's instruction"},
            new Ingredient(){Name="tomato", Instruction="tomato's instruction"},
            new Ingredient(){Name="potato", Instruction="potato's instruction"},
        };
        
        foreach (var ingredient in ingredients)
            ingredientsDb.save(ingredient);
    }
    
}