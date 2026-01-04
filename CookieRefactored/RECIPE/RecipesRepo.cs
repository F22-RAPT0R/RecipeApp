using CookieRefactored.DATABASE;

namespace CookieRefactored.RECIPE;

public class RecipesRepo
{
    public IDataBase<Recipe> _dataBase { get; set; }

    public RecipesRepo(IDataBase<Recipe> dataBase)
        => _dataBase = dataBase;

    public ICollection<Recipe> readAll()
        => _dataBase.loadAll();
    
    public bool add(Recipe  recipe)
        => _dataBase.save(recipe);
}