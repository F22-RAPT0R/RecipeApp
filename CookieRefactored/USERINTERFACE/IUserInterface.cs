namespace CookieRefactored.USERINTERFACE;

public interface IUserInterface<T>
{
    public void display(string message);
    public void display(T item);
    public void displayAll(ICollection<T> items, bool showRowNumber=true);
    public string? fetch(string message);
}