using CookieRefactored.Recipe;
using CookieRefactored.UserInterface;

public class Program
{
    public static void Main(string[] args)
    {
        IUserInterface userInterface=new ConsoleInterface();
        Recipes recipes = new(userInterface);
        App app = new App(recipes);
        app.run();
    }
}