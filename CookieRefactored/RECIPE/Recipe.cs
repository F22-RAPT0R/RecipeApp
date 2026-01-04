using CookieRefactored.INGREDIENT;
using CookieRefactored.INTERFACES;

namespace CookieRefactored.RECIPE;

public class Recipe : IStringifiable//, IIdentifiable
{
    // public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

    public override string ToString()
    {
        string output = $"Name: {Name}{Environment.NewLine}Ingredients:";
        foreach (var ingredient in Ingredients)
        {
            output = output + Environment.NewLine + ingredient.ToString();
        }
        return output;
    }
}
