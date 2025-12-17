using System.Text.Json;

public static class DataBase
{
    const string recipes_path = @"Z:\C#\project\006_Cookie\006_Cookie\resources\recipes.json";
    const string ingredients_path = @"Z:\C#\project\006_Cookie\006_Cookie\resources\ingredients.json";
    static JsonSerializerOptions jsonOptions = new(){ IncludeFields = true, WriteIndented = true };

    public static void saveIngredients(List<Ingredient> ingredients)
    {
        var jsonString = JsonSerializer.Serialize(ingredients, jsonOptions);
        File.WriteAllText(ingredients_path, jsonString);
    }

    public static List<Ingredient> loadIngredients()
    {
        string jsonString = File.ReadAllText(ingredients_path);
        try
        {
            return JsonSerializer.Deserialize<List<Ingredient>>(jsonString, jsonOptions);
        }
        catch (Exception e)
        {
            return new List<Ingredient>();
        }
    }

    public static List<Recipe> loadRecipes()
    {
        string jsonString = File.ReadAllText(recipes_path);
        try
        {
            return JsonSerializer.Deserialize<List<Recipe>>(jsonString, jsonOptions);
        }
        catch (Exception ex)
        {
            return new List<Recipe>();
        }
    }

    public static void saveRecipes(List<Recipe> recipes)
    {
        var jsonString = JsonSerializer.Serialize(recipes, jsonOptions);
        File.WriteAllText(recipes_path, jsonString);
    }

    public static void saveRecipe(Recipe recipe)
    {
        var recipes = loadRecipes();
        recipes.Add(recipe);
        saveRecipes(recipes);
    }
}