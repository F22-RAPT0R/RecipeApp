// namespace CookieRefactored.DATABASE;
//
// using System.Text.Json;
//
// public class SQLDataBase : IDataBase
// {
//     string recipesPath, ingredientsPath;
//     JsonSerializerOptions jsonOptions;
//
//     public SQLDataBase(string recipesPath = @"Z:\C#\project\006_Cookie\006_Cookie\resources\recipes.json", 
//         string ingredientsPath = @"Z:\C#\project\006_Cookie\006_Cookie\resources\ingredients.json", 
//         JsonSerializerOptions jsonOptions = null)
//     {
//         this.recipesPath=recipesPath;
//         this.ingredientsPath=ingredientsPath;
//         this.jsonOptions = jsonOptions is null ? new JsonSerializerOptions() { IncludeFields = true, WriteIndented = true } : jsonOptions;
//     }
//
//     public void saveIngredients(List<Ingredient.Ingredient> ingredients)
//     {
//         var jsonString = JsonSerializer.Serialize(ingredients, jsonOptions);
//         File.WriteAllText(ingredientsPath, jsonString);
//     }
//
//     public List<Ingredient.Ingredient> loadIngredients()
//     {
//         string jsonString = File.ReadAllText(ingredientsPath);
//         try
//         {
//             return JsonSerializer.Deserialize<List<Ingredient.Ingredient>>(jsonString, jsonOptions);
//         }
//         catch (Exception e)
//         {
//             return new List<Ingredient.Ingredient>();
//         }
//     }
//
//     public void saveRecipe(Recipe.Recipe recipe)
//     {
//         var recipes = loadRecipes();
//         recipes.Add(recipe);
//         saveRecipes(recipes);
//     }
//
//     public void saveRecipes(List<Recipe.Recipe> recipes)
//     {
//         var jsonString = JsonSerializer.Serialize(recipes, jsonOptions);
//         File.WriteAllText(recipesPath, jsonString);
//     }
//
//     public List<Recipe.Recipe> loadRecipes()
//     {
//         string jsonString = File.ReadAllText(recipesPath);
//         try
//         {
//             return JsonSerializer.Deserialize<List<Recipe.Recipe>>(jsonString, jsonOptions);
//         }
//         catch (Exception ex)
//         {
//             return new List<Recipe.Recipe>();
//         }
//     }
// }
//
