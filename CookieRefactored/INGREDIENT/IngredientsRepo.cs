using CookieRefactored.DATABASE;

namespace CookieRefactored.INGREDIENT;

public class IngredientsRepo
{
    IDataBase<Ingredient> _dataBase;

    public IngredientsRepo(IDataBase<Ingredient> dataBase)
        => _dataBase = dataBase;

    public ICollection<Ingredient> readAll()
        => _dataBase.loadAll();
    
    public bool add(Ingredient  ingredient)
        => _dataBase.save(ingredient);
}