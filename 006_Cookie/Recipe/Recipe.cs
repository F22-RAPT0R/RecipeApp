public class Recipe
{
    public string name = "";
    public List<int> ingredients = new List<int>();    // IDs of ingredients

    public Recipe(string name, List<int> ingredients)
    {
        this.name = name;
        this.ingredients = ingredients;
    }

    public void display()
    {
        WriteLine($"{this.name}'s recipe");

        int i = 1;
        foreach (var ingredient in ingredients)
        {
            WriteLine($"{i++}. {Ingredients.getByID(ingredient).name}");
        }

        WriteLine();
    }
}
