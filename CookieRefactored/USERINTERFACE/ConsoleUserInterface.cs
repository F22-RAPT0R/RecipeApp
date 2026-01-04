namespace CookieRefactored.USERINTERFACE;

public class ConsoleUserInterface<T> : IUserInterface<T>
{
    public void display(string message)
        => Console.WriteLine(message);

    public void display(T item)
        => Console.WriteLine(item);

    public void displayAll(ICollection<T> items, bool showRowNumber=true)
    {
        int rowNumber = 1;
        
        foreach (var item in items)
        {
            if (showRowNumber)
                display($"{rowNumber++}. " + item);
            else
                display(item);
        }    
    }

    public string? fetch(string message)
    {
        display(message);
        return Console.ReadLine();
    }
}