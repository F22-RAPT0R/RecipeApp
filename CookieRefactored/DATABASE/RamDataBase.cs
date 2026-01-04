using CookieRefactored.INTERFACES;

namespace CookieRefactored.DATABASE;

public class RamDataBase<T> : IDataBase<T> //where T:IIdentifiable
{
    ICollection<T> _items=new List<T>();

    public ICollection<T> loadAll()
    {
        return _items;
    }

    public bool save(T item)
    {
        try
        {
            _items.Add(item);
            return true;
        }
        catch
        {
            return false;
        }
    }
}