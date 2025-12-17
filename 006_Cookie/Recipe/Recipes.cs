public class Recipes
{
    public void display()
    {
        var recipes = DataBase.loadRecipes();

        if (recipes.Count != 0)
        {
            foreach (var recipe in recipes)
            {
                recipe.display();
            }
        }
        else
        {
            WriteLine("no recipes found");
        }
    }

    public Recipe? add()
    {
        string name = getName();
        var ingredients = getIngredients();

        if (ingredients.Count != 0)
        {
            var recipe = new Recipe(name, ingredients);
            DataBase.saveRecipe(recipe);
            WriteLine("Recipe added");
            return recipe;
        }
        else
        {
            WriteLine("No ingredients have been selected. Recipe will not be saved");
            return null;
        }
    }

    public string getName()
    {
        WriteLine("enter recipe's name:");
        return ReadLine();
    }

    public List<int> getIngredients()
    {
        List<int> ids = new();

        Ingredients.display();
        
        do
        {
            WriteLine("enter ingredient id:(enter q to quit)");
            string input=ReadLine();
            if (input == "q")
                return ids; 
            if (int.TryParse(input, out int id) && Ingredients.getIds().Contains(id))
                ids.Add(id);
            else
                WriteLine("invalid id, try again");
        }
        while (true);
    }
}
