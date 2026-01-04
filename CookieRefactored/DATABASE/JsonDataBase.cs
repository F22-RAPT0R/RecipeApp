using System.Text.Json;

namespace CookieRefactored.DATABASE;

public class JsonDataBase<T> : IDataBase<T>
{
    private string _path;

    public JsonDataBase(string path)
    {
        _path = path;
        if (!File.Exists(_path))
            File.Create(_path).Close();
    }

    public ICollection<T> loadAll()
    {
        string jsonString=File.ReadAllText(_path);
        if(string.IsNullOrWhiteSpace(jsonString))
            return new List<T>();
        ICollection<T> items = JsonSerializer.Deserialize<List<T>>(jsonString);
        return items;
    }

    public bool save(T item)
    {
        try
        {
            ICollection<T> items = loadAll();
            items.Add(item);
            
            var jsonOptions=new JsonSerializerOptions(){WriteIndented=true};
            string jsonString=JsonSerializer.Serialize(items, jsonOptions);
            File.WriteAllText(_path, jsonString);
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
}