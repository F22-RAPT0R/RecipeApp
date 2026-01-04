namespace CookieRefactored.DATABASE;
using INTERFACES;

public interface IDataBase<T> //where T : IIdentifiable
{
    // T loadById(int id);
    ICollection<T> loadAll();
    bool save(T item);
}
