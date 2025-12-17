namespace CookieRefactored.Ingredient;

public class Ingredients
{
    DataBase.IDataBase dataBase;
    UserInterface.IUserInterface userInterface;

    public Ingredients(DataBase.IDataBase dataBase, UserInterface.IUserInterface userInterface)
    {
        this.dataBase = dataBase;
        this.userInterface = userInterface;
    }

    public Ingredient getByID(int id)
    {
        foreach (var ingredient in dataBase.loadIngredients())
        {
            if (ingredient.id == id)
                return ingredient;
        }

        return null;
    }

    public void add()
    {
        string ids = "1\r\n2\r\n3\r\n4\r\n5\r\n6\r\n7\r\n8";
        string names = "Wheat flour\r\nCoconut flour\r\nButter\r\nChocolate\r\nSugar\r\nCardamom\r\nCinnamon\r\nCocoa powder\r\n\r\n";
        string instructions = "Sieve. Add to other ingredients.\r\nSieve. Add to other ingredients.\r\nMelt on low heat. Add to other ingredients.\r\nMelt in a water bath. Add to other ingredients.\r\nAdd to other ingredients.\r\nTake half a teaspoon. Add to other ingredients.\r\nTake half a teaspoon. Add to other ingredients.\r\nAdd to other ingredients.\r\n\r\n";

        string[] splittedIds = ids.Split("\r\n");
        string[] splittedNames = names.Split("\r\n");
        string[] splittedInstructions = instructions.Split("\r\n");

        List<Ingredient> ingredients = new();

        for (int i = 0; i < splittedIds.Length; i++)
        {
            var ingredient = new Ingredient(int.Parse(splittedIds[i]), splittedNames[i], splittedInstructions[i]);
            userInterface.displayIngredient(ingredient);
            ingredients.Add(ingredient);
        }

        dataBase.saveIngredients(ingredients);
    }

    public List<int> getIds()
    {
        List<int> ids = new();

        foreach (var ingredient in dataBase.loadIngredients())
        {
            ids.Add(ingredient.id);
        }

        return ids;
    }
}